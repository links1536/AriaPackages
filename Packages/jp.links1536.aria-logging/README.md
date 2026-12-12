# Aria Logging

ZLogger を使ったロギング。

## 使い方

```csharp
using Aria.Logging;
using ZLogger;
using ILogger = Microsoft.Extensions.Logging.ILogger;

public class Player
{
    static readonly ILogger m_Logger = AriaLogger<Player>.Get();

    public void Damage(int value)
    {
        m_Logger.ZLogInformation($"Damage: {value}");
    }
}
```

初期化は不要です。

## 出力

| 項目 | 内容 |
| --- | --- |
| 出力先 | Unity コンソール、ファイル |
| ファイル名 | `Logs/yyyy-MM-dd_連番.txt` |
| 保存先（エディタ） | プロジェクトフォルダ |
| 保存先（実機） | `Application.persistentDataPath` |
| ログレベル | `DEBUG` 定義時は Trace 以上、それ以外は Information 以上 |

## クラス

| クラス | 用途 |
| --- | --- |
| `AriaLogger<T>` | 型ごとの `ILogger` を取得 |
| `LoggerHandler` | `ILoggerFactory` の構成、任意のカテゴリ名での `ILogger` 作成 |
| `JstTimeProvider` | JST の `TimeProvider` |

## 依存パッケージ

NuGet は [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) などで導入すること。

※バージョンは参考値。Unity のバージョンによって実質固定されていることもあります。

| 種類 | パッケージ |
| --- | --- |
| Unity | 6000.4 以上 |
| UPM | `com.cysharp.zlogger` 2.6.2 |
| NuGet | `ZLogger`（2.6.2）, `Microsoft.Extensions.Logging`（8.0.0） |
