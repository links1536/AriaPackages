# Aria Common

共通ユーティリティ。

## クラス

| クラス | 用途 |
| --- | --- |
| `Singleton<T>` | MonoBehaviour のシングルトン |
| `NonMonoSingleton<T>` | MonoBehaviour 以外のシングルトン |
| `Immortal` | `DontDestroyOnLoad` |
| `FileUtils` | ファイル操作 |
| `DirectoryUtils` | ディレクトリ操作 |
| `StorageUtils` | ディスクの空き容量、バイト数の表記 |
| `TrafficUtils` | 通信量の bps 表記 |
| `StopwatchArea` | 処理時間の計測 |
| `GameObjectExtensions` | `GetOrAddComponent` |
| `UnityMathExtensions` | `IsZero` |

```csharp
using (new StopwatchArea(logger, "Load"))
{
    // 計測する処理
}
```

## 依存パッケージ

NuGet は [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) などで導入すること。

※バージョンは参考値。Unity のバージョンによって実質固定されていることもあります。

| 種類 | パッケージ |
| --- | --- |
| Unity | 6000.4 以上 |
| Aria | `jp.links1536.aria-logging` 1.0.0 |
| UPM | `com.cysharp.zlogger` 2.6.2 |
| NuGet | `ZLogger`（2.6.2）, `Microsoft.Extensions.Logging`（8.0.0） |
