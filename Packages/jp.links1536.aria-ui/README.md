# Aria UI

画面遷移付きの UI フレームワーク。

## 使い方

### 画面を開く・閉じる

```csharp
// IUIElementProvider の実装
root.Provider = provider;

// UIElementContainer の GameObject 名
var container = root.GetContainer("Screen");
await container.PushAsync<HomeScreen>("Home");
await container.PopAsync();
```

### ダイアログの結果を受け取る

```csharp
public class ConfirmDialog : DialogElement<string, bool>
{
	protected override void OnSetup(string message)
	{
		/* 表示内容を設定 */
	}

	public void Ok()
		=> CloseAsync(true).Forget();
}
```

```csharp
bool ok = await container.ShowDialogAsync<ConfirmDialog, string, bool>("Confirm", "削除しますか？");
```

## ライフサイクル

```mermaid
flowchart TD
	Initialize["OnInitializeAsync（初回のみ）"] --> Setup["OnSetup（引数付きのみ）"]
	Setup --> Enter["OnEnterAsync"]
	Enter --> EnterTransition(["表示の遷移"])
	EnterTransition --> Entered["OnEntered"]
	Entered --> Open(["表示中"])
	Open -->|上に別の要素を開く| Pause["OnPause"]
	Pause -->|上の要素が閉じる| Resume["OnResume"]
	Resume --> Open
	Open -->|閉じる| Exit["OnExitAsync"]
	Exit --> ExitTransition(["非表示の遷移"])
	ExitTransition --> Exited["OnExited"]
	Exited -->|再び開く| Setup
	Exited -->|解放| Release["OnRelease"]
```

戻る操作では `OnBackRequested` が呼ばれ、`true` を返すと要素は閉じません。

## クラス

| 分類 | クラス | 用途 |
| --- | --- | --- |
| 要素 | `UIElement` / `UIElement<TArgs>` | 画面の基底クラス |
| | `DialogElement<TArgs, TResult>` | 結果を返すダイアログの基底クラス |
| 管理 | `UIElementRoot` | コンテナの管理、戻る操作 |
| | `UIElementContainer` | 要素のスタック管理 |
| | `IUIElementProvider` | 要素のロード・アンロード |
| 遷移 | `FadeTransition` / `ScaleTransition` | 要素の遷移 |
| | `ScreenTransitionController` | 画面全体を覆う遷移 |
| ボタン | `UIButton` / `UIToggle` | ボタン、トグル |
| | `UIRadioButton` / `UIRadioGroup` | ラジオボタン |
| | `ButtonGate` | ボタンの同時押し防止 |
| 配色 | `ColorStylePreset` | 状態別のカラー設定（Create > Aria/UI/Color Style Preset） |
| | `ColorStylePresetScope` | 子階層の配色を上書き |

## 設定

| アセット | 用途 |
| --- | --- |
| `Assets/Resources/AriaUISettings.asset` | ランタイム（デフォルトの `ColorStylePreset`） |
| `ProjectSettings/AriaUIColorStyleSettings.asset` | Editor（配色スタイル） |

## 依存パッケージ

NuGet は [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) などで導入すること。

※バージョンは参考値。Unity のバージョンによって実質固定されていることもあります。

| 種類 | パッケージ |
| --- | --- |
| Unity | 6000.4 以上 |
| Aria | `jp.links1536.aria-common` 1.0.0 |
| UPM | `com.cysharp.unitask` 2.5.11<br>`com.cysharp.r3` 1.3.1<br>`com.unity.ugui` 2.0.0<br>`com.unity.inputsystem` 1.19.0 |
| NuGet | `R3`（1.3.1） |
