# Aria Asset Management

AssetBundle のビルド・暗号化・ダウンロード・ロード。

## 使い方

### ビルド（Editor）

```csharp
var target = BuildTarget.StandaloneWindows64;
var buildPath = new BuildPath(target, buildOutputRoot, publishRoot);

// builds: AssetBundleBuild[]
bool success = AssetBundleBuilder.Build(target, builds, buildPath, true);
```

### ロード

シーンに `AssetBundleProvider` を配置しておきます。

```csharp
var storage = new AssetBundleStorage();
await storage.SetupAsync();

var provider = AssetBundleProvider.Instance;
if (!await provider.SetupAsync(storage, null))
    return;

// 未ダウンロードならダウンロードしてからロード
var bundle = await provider.LoadAsync("player", DownloadPriority.Normal);

await provider.UnloadAsync("player", true);
```

## クラス

| クラス | 用途 |
| --- | --- |
| `AssetBundleProvider` | サーバーから取得する AssetBundle のロード |
| `InAppResourceProvider` | StreamingAssets に同梱した AssetBundle のロード |
| `IAssetBundleProvider` | 上記2つの共通インターフェース |
| `AssetBundleStorage` | ダウンロードしたファイルのキャッシュ管理 |
| `AssetBundleDownloader` | ダウンロードとハッシュ検証 |
| `AssetBundleCatalog` | AssetBundle の一覧と依存関係 |
| `SeekableAesStream` | AES暗号化 |
| `AssetBundleBuilder` | ビルド・暗号化・カタログ生成（Editor） |

※ 復号をクライアントアプリができる以上、暗号化しても技術を持った相手には絶対に突破されます。<br>
事前に伏せておきたいリソースなどは、そもそも配信をしない、DL できないようにする、といった対応を心がけてください。

## 設定

| アセット | 用途 | Project Settings |
| --- | --- | --- |
| `Assets/Resources/AriaResourceSettings.asset` | ランタイム | Aria/AssetManagement Setting |
| `ProjectSettings/AriaResourceBuildSettings.asset` | ビルド | Aria/Publish Setting |

## 依存パッケージ

NuGet は [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) などで導入すること。

※バージョンは参考値。Unity のバージョンによって実質固定されていることもあります。

| 種類 | パッケージ |
| --- | --- |
| Unity | 6000.4 以上 |
| Aria | `jp.links1536.aria-common` 1.0.0, `jp.links1536.aria-logging` 1.0.0 |
| UPM | `com.unity.scriptablebuildpipeline` 2.6.1<br>`com.cysharp.unitask` 2.5.11<br>`com.cysharp.yetanotherhttphandler` 1.11.7<br>`com.cysharp.zlogger` 2.6.2 |
| NuGet | `ZLogger`（2.6.2）, `Microsoft.Extensions.Logging`（8.0.0） |
