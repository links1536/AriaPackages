#nullable enable
using System;
using Aria.UI.Colors;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Aria.UI.Buttons
{
	public abstract class UIButtonBase : Selectable, IPointerClickHandler, ISubmitHandler
	{
		[SerializeField] ColorStylePreset? m_ColorPreset;
		[SerializeField] OverrideColorStyle m_Style;
		[SerializeField] Graphic? m_Label;

		ColorStylePreset? m_AppliedPreset;
		IDisposable? m_PresetSubscription;
		bool m_PointerInside;
		bool m_Selected;

		protected virtual bool Checked
			=> false;

		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
				return;
			Press();
		}

		public void OnSubmit(BaseEventData eventData)
			=> Press();

		public override void OnPointerEnter(PointerEventData eventData)
		{
			m_PointerInside = true;
			base.OnPointerEnter(eventData);
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			m_PointerInside = false;
			base.OnPointerExit(eventData);
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
			base.OnPointerDown(eventData);

			var eventSystem = EventSystem.current;
			if (eventSystem == null || eventSystem.currentSelectedGameObject != gameObject)
				return;

			if (eventData.button == PointerEventData.InputButton.Left)
				eventSystem.SetSelectedGameObject(null);
		}

		public override void OnSelect(BaseEventData eventData)
		{
			m_Selected = true;
			base.OnSelect(eventData);
		}

		public override void OnDeselect(BaseEventData eventData)
		{
			m_Selected = false;
			base.OnDeselect(eventData);
		}

		protected abstract void OnPress();

		protected void RefreshColors()
			=> DoStateTransition(currentSelectionState, !Application.isPlaying);

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			if (m_AppliedPreset == null)
			{
				base.DoStateTransition(state, instant);
				return;
			}
			if (!gameObject.activeInHierarchy)
				return;

			var colors = m_AppliedPreset.GetColors(m_Style);
			var colorState = ToColorState(state);
			float duration = instant
				? 0.0f
				: m_AppliedPreset.FadeDuration;
			CrossFade(targetGraphic, colors.Image.Get(colorState), duration);
			CrossFade(m_Label, colors.Label.Get(colorState), duration);
			ApplyOutline(colors.Outline.Get(colorState));
		}

		protected override void InstantClearState()
		{
			m_PointerInside = false;
			m_Selected = false;
			base.InstantClearState();
		}

		protected override void OnEnable()
		{
			// 有効になったときの色から、ルールに従わせる
			BindPreset();
			base.OnEnable();
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			UnbindPreset();
		}

		protected override void OnTransformParentChanged()
		{
			// 親がプリセットを上書きすることができるため、プリセットを取得しなおす
			if (isActiveAndEnabled)
				BindPreset();
			base.OnTransformParentChanged();
		}

#if UNITY_EDITOR
		protected override void OnValidate()
		{
			// インスペクターでルールを差し替えたとき
			if (isActiveAndEnabled)
				BindPreset();
			base.OnValidate();
		}
#endif

		void Press()
		{
			if (!IsActive() || !IsInteractable() || !ButtonGate.IsOpen)
				return;
			ButtonGate.Hold();
			try
			{
				OnPress();
			}
			finally
			{
				ButtonGate.Release();
			}
		}

		void BindPreset()
		{
			UnbindPreset();
			m_AppliedPreset = FindPreset();
			if (m_AppliedPreset != null)
				m_PresetSubscription = m_AppliedPreset.Changed.Subscribe(_ => RefreshColors());
		}

		void UnbindPreset()
		{
			m_PresetSubscription?.Dispose();
			m_PresetSubscription = null;
			m_AppliedPreset = null;
		}

		ColorStylePreset? FindPreset()
		{
			if (m_ColorPreset != null)
				return m_ColorPreset;
			var scope = GetComponentInParent<ColorStylePresetScope>(true);
			if (scope != null && scope.Preset != null)
				return scope.Preset;
			return AriaUISettings.TryGetInstance(out var settings)
				? settings.DefaultColorStylePreset
				: null;
		}

		ColorState ToColorState(SelectionState state)
		{
			if (state == SelectionState.Disabled)
				return ColorState.Disabled;
			if (Checked)
				return ColorState.On;
			return state switch
			{
				SelectionState.Highlighted => ColorState.Highlighted,
				SelectionState.Pressed => ColorState.Pressed,
				// 選択は色を持たない。uGUIは選択をカーソルが乗っていることより優先するため、乗っていればハイライトにする
				SelectionState.Selected => m_PointerInside
					? ColorState.Highlighted
					: ColorState.Normal,
				_ => ColorState.Normal,
			};
		}

		void ApplyOutline(Color color)
		{
			if (!Application.isPlaying || m_Label is not TMP_Text text)
				return;
			text.outlineColor = color;
		}

		static void CrossFade(Graphic? graphic, Color color, float duration)
		{
			if (graphic == null)
				return;
			graphic.CrossFadeColor(color, duration, true, true);
		}
	}
}
