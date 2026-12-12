# Aria Graphics

URP 向けのグラフィックス機能。

## 機能

### ポストプロセス（PostProcessing）

- Bloom Emission
- God Ray
- Volumetric Fog
- Distortion
- Tone Mapping
- Character Mask
- Anime Diffusion

セットアップ:

1. Create > Aria/PostProcessing/AriaPostProcessData でアセットを作成し、パッケージ内のシェーダと `GaussianBlur.compute` を割り当てる
2. Renderer に `PostProcessFeature` を追加し、作成したアセットを設定
3. Volume の Add Override > Aria から使う機能を追加

### 平面反射（PlanarReflection）

セットアップ:

| 追加先 | 追加するもの | 設定 |
| --- | --- | --- |
| カメラの Renderer | `MirrorRenderingFeature` | `BakeRendererIndex` に反射描画用の Renderer の番号 |
| 反射描画用の Renderer | `MirrorBakeFeature` | — |
| 反射させるオブジェクト | `MirrorObject` | マテリアルに `_ReflectionTexture` が必要 |

### シェーダ（Shaders）

シェーダ本体は含まれません。

| 名前 | 用途 |
| --- | --- |
| `ToonShaderEditor` / `MapShaderEditor` | マテリアルの Inspector |
| `SetRendererForwardWS` | Renderer の向きをマテリアルに渡す |

### シェーダライブラリ（ShaderLibrary）

共通 HLSL。

### 共通（Common）

| クラス | 用途 |
| --- | --- |
| `PreviewCamera` | エディタ用カメラ（Create/Preview Camera） |
| `URPPropertyAccessor` | Renderer / Renderer Feature の取得 |

## asmdef

| フォルダ | asmdef |
| --- | --- |
| `Common/Runtime` | `Aria.Graphics.Common.Runtime` |
| `PlanarReflection/Runtime` | `Aria.Graphics` |
| `PostProcessing/Runtime` | `Aria.Graphics.Runtime` |
| `ShaderLibrary` | `Aria.Graphics.ShaderLibrary` |
| `Shaders/Runtime` / `Shaders/Editor` | `Aria.Graphics.Shaders.Runtime` / `Aria.Graphics.Shaders.Editor` |

## 依存パッケージ

| 種類 | パッケージ |
| --- | --- |
| Unity | 6000.4 以上 |
| UPM | `com.unity.burst` 1.8.29<br>`com.unity.mathematics` 1.3.3<br>`com.unity.render-pipelines.core` 17.4.0<br>`com.unity.render-pipelines.universal` 17.4.0 |
