# Contributing

IconMaker に関心をお寄せいただき、ありがとうございます。

ソースコードの改変、フォーク、プルリクエストは、事前の許可なく行えます。GitHub の Issue およびプルリクエストとしてご提出ください。

ソースコードの著作権は IconMaker Project に帰属します（[LICENSE](LICENSE) / MIT License）。利用および改変の条件は LICENSE に従ってください。

## 報告

再現手順、オペレーティングシステム、キャンバスの幅と高さを記載していただけると、調査が円滑になります。起動しないときは [docs/Troubleshooting.md](docs/Troubleshooting.md) もご覧ください。

## 開発

```powershell
dotnet build IconMaker.csproj -c Debug
dotnet test IconMaker.Tests\IconMaker.Tests.csproj -c Debug
dotnet run --project IconMaker.csproj -c Debug
```

- 実行には Windows と [.NET 10 Desktop Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/10.0) が必要です。
- `bin/`、`obj/`、`dist/`、個人の設定ファイルはコミットしないでください。
- 利用者向けの画面文言および README は、ですます調で記載してください。

## プルリクエスト

小さな差分を歓迎します。事前の連絡は不要です。

## 配布について

- **git push** は、ソースコードを GitHub へ送ることです。実行ファイルは自動では更新されません。
- **GitHub Releases** に ZIP を置くと、利用者がダウンロードできます。
- 本ソフトウェアに、Web への公開（デプロイ）はありません。
- 利用者向けの ZIP を作成するときは `scripts\publish.ps1` を使います。ZIP からの起動は `IconMaker.exe` です。
