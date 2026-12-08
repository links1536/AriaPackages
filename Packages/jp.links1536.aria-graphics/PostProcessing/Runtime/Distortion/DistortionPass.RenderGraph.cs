using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Aria.Rendering.Universal.PostProcessing.Distortion
{
	partial class DistortionPass : ScriptableRenderPass
	{
		class DistortionMarkPassData
		{
			internal TextureHandle SourceDepth;
			internal RendererListHandle RendererListHandle;
			internal Material Material;
			internal MaterialPropertyBlock Properties;
		}

		class DistortionApplyPassData
		{
			internal float DistortionPower;
			internal Material Material;
			internal int TargetCount;
			internal readonly TextureHandle[] Sources = new TextureHandle[MaxTargetsPerPass];
		}

		struct DistortionTarget
		{
			internal TextureHandle Source;
			internal TextureHandle Destination;
			internal bool HasGlobalTexture;
			internal int GlobalTextureId;
		}

		readonly List<DistortionTarget> m_Targets = new List<DistortionTarget>();

		TextureHandle AddTarget(RenderGraph renderGraph, TextureHandle source, int globalTextureId)
		{
			if (!source.IsValid())
				return source;

			var desc = source.GetDescriptor(renderGraph);
			desc.name += " After Distortion";
			var destination = renderGraph.CreateTexture(desc);

			m_Targets.Add(new DistortionTarget
			{
				Source = source,
				Destination = destination,
				HasGlobalTexture = true,
				GlobalTextureId = globalTextureId,
			});
			return destination;
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			var distortionVolume = VolumeManager.instance.stack.GetComponent<DistortionVolume>();
			if (distortionVolume == null || !distortionVolume.active || !distortionVolume.IsActive())
				return;

			// 各リソースデータ取得
			var lightData = frameData.Get<UniversalLightData>();
			var cameraData = frameData.Get<UniversalCameraData>();
			var resourceData = frameData.Get<UniversalResourceData>();
			var renderingData = frameData.Get<UniversalRenderingData>();
			var ariaProcessResourceData = frameData.Get<AriaPostProcessResourceData>();

			if (ariaProcessResourceData == null || ariaProcessResourceData.BloomUtilMaterial == null)
				return;

			if (ariaProcessResourceData.DistortionMaterial == null)
				return;

			if (!AriaPostProcessUtils.IsPostProcessTarget(cameraData))
				return;

			ConfigureInput(ScriptableRenderPassInput.Color);

			if (!resourceData.activeDepthTexture.IsValid())
				return;
			if (!resourceData.cameraOpaqueTexture.IsValid())
				return;

			// 描画モードが変わる
			using (var builder = renderGraph.AddRasterRenderPass<DistortionMarkPassData>("Distortion Mark", out var passData))
			{
				// 描画パラメータ
				var filterSettings = new FilteringSettings(RenderQueueRange.all, cameraData.camera.cullingMask);
				var sortFlags = SortingCriteria.CommonTransparent;
				var drawSettings = RenderingUtils.CreateDrawingSettings(ShaderTag, renderingData, cameraData, lightData, sortFlags);
				var rendererListParameters = new RendererListParams(renderingData.cullResults, drawSettings, filterSettings);
				var rendererListHandle = renderGraph.CreateRendererList(rendererListParameters);
				if (!rendererListHandle.IsValid())
					return;

				// Color用設定
				var asset = UniversalRenderPipeline.asset;
				var colorDesc = RenderTargetUtils.CreateColorDescription(cameraData.isHdrEnabled, asset, cameraData.cameraTargetDescriptor);
				RenderTargetUtils.GetTextureDesc(colorDesc, out var rgColorDesc);
				rgColorDesc.name = DistortionNormalTextureName;
				rgColorDesc.clearBuffer = true;
				rgColorDesc.clearColor = new Color(0.5f, 0.5f, 1.0f);
				rgColorDesc.filterMode = FilterMode.Bilinear;
				rgColorDesc.wrapMode = TextureWrapMode.Clamp;

				// Depth用設定
				var depthDesc = RenderTargetUtils.CreateDepthStencilDescription(cameraData.cameraTargetDescriptor);
				RenderTargetUtils.GetTextureDesc(depthDesc, out var rgDepthDesc);
				rgDepthDesc.name = DistortionDepthTextureName;
				rgDepthDesc.clearBuffer = true;
				rgDepthDesc.clearColor = Color.clear;
				rgDepthDesc.filterMode = FilterMode.Point;
				rgDepthDesc.wrapMode = TextureWrapMode.Clamp;

				// Opaqueでは新しいテクスチャを Transparent では Opaque で描画したテクスチャに描く
				var distortionMarkColorTexture = renderGraph.CreateTexture(rgColorDesc);
				var distortionMarkDepthTexture = builder.CreateTransientTexture(rgDepthDesc);

				// PassData設定
				passData.SourceDepth = resourceData.activeDepthTexture;
				passData.RendererListHandle = rendererListHandle;
				passData.Material = ariaProcessResourceData.BloomUtilMaterial;
				passData.Properties = m_Properties;

				// RenderGraphへの設定
				builder.UseTexture(passData.SourceDepth, AccessFlags.Read);
				builder.UseRendererList(passData.RendererListHandle);
				builder.SetRenderAttachment(distortionMarkColorTexture, 0, AccessFlags.Write);
				builder.SetRenderAttachmentDepth(distortionMarkDepthTexture, AccessFlags.Write);
				builder.AllowPassCulling(false);
				builder.SetRenderFunc<DistortionMarkPassData>(static (passData, context) =>
				{
					// BlitDepthだとUnsafeでも出来なかったので、Depthのコピーを自前でやる
					passData.Properties.SetTexture("_SourceDepthTexture", passData.SourceDepth, RenderTextureSubElement.Depth);
					CoreUtils.DrawFullScreen(context.cmd, passData.Material, passData.Properties, 0);

					// 発光用の LightMode を描画
					context.cmd.DrawRendererList(passData.RendererListHandle);
				});
				builder.SetGlobalTextureAfterPass(distortionMarkColorTexture, DistortionNormalTextureId);
			}

			var extraInputsData = frameData.GetOrCreate<ExtraInputsResourceData>();

			// 歪ませるテクスチャの一覧を作る。先頭は常にシーン色
			m_Targets.Clear();
			m_Targets.Add(new DistortionTarget
			{
				Source = resourceData.cameraOpaqueTexture,
				Destination = resourceData.activeColorTexture,
			});

			// シーン色以外に歪ませるテクスチャを登録する（増やす場合はここに追加する）
			if (extraInputsData != null)
			{
				if (extraInputsData.CharacterMask.IsValid())
					extraInputsData.CharacterMask = AddTarget(renderGraph, extraInputsData.CharacterMask, CharacterMask.CharacterMaskPass.CharacterMaskTextureId);
			}

			// MRTの上限ごとに描画を分ける (1度に4枚までのため)
			int targetCount = m_Targets.Count;
			for (int start = 0; start < targetCount; start += MaxTargetsPerPass)
			{
				int count = Mathf.Min(MaxTargetsPerPass, targetCount - start);

				using (var builder = renderGraph.AddRasterRenderPass<DistortionApplyPassData>($"Distortion Apply {start / MaxTargetsPerPass}", out var passData))
				{
					passData.DistortionPower = distortionVolume.Intensity;
					passData.Material = ariaProcessResourceData.DistortionMaterial;
					passData.TargetCount = count;

					for (int i = 0; i < count; i++)
					{
						var target = m_Targets[start + i];
						passData.Sources[i] = target.Source;

						builder.UseTexture(target.Source, AccessFlags.Read);
						builder.SetRenderAttachment(target.Destination, i, AccessFlags.Write);
						if (target.HasGlobalTexture)
							builder.SetGlobalTextureAfterPass(target.Destination, target.GlobalTextureId);
					}

					builder.AllowPassCulling(false);
					builder.AllowGlobalStateModification(true);
					builder.SetRenderFunc<DistortionApplyPassData>(static (passData, context) =>
					{
						var cmd = context.cmd;
						cmd.SetGlobalFloat(DistortionPowerId, passData.DistortionPower);

						// 全ての入力をグローバルテクスチャで渡す
						for (int i = 0; i < passData.TargetCount; i++)
							cmd.SetGlobalTexture(TargetTextureIds[i], passData.Sources[i]);

						// 枚数に対応するPassで描画する
						CoreUtils.DrawFullScreen(cmd, passData.Material, null, passData.TargetCount - 1);
					});
				}
			}
		}
	}
}
