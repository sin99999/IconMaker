<div id="top"></div>

<h1>
  <img src="Assets/App.png" alt="IconMaker" width="40" height="40" style="vertical-align: middle; margin-right: 10px;">
  IconMaker
</h1>

<p align="center"><strong>Windows 向けの、アイコン特化の画像編集ソフトです。キャンバスに描くか、持っている絵を開いて、PNG・ICO・ストア用画像をフォルダに出します。</strong></p>

<p align="center">
  <a href="https://github.com/sin99999/IconMaker/actions/workflows/ci.yml"><img src="https://github.com/sin99999/IconMaker/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue.svg" alt="License"></a>
  <a href="https://github.com/sin99999/IconMaker/releases"><img src="https://img.shields.io/github/v/release/sin99999/IconMaker?label=release" alt="Release"></a>
</p>

<p align="center">
  <a href="https://github.com/sin99999/IconMaker/releases">ダウンロード（Releases）</a> ·
  <a href="docs/Troubleshooting.md">トラブルシューティング</a> ·
  <a href="CONTRIBUTING.md">Contributing</a>
</p>

## 使用技術一覧

<p>
  <img src="https://img.shields.io/badge/-C%23-239120.svg?logo=csharp&style=for-the-badge&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/-.NET_10-512BD4.svg?logo=dotnet&style=for-the-badge" alt=".NET 10">
  <img src="https://img.shields.io/badge/-WPF-0078D4.svg?logo=windows&style=for-the-badge" alt="WPF">
</p>

## 目次

1. [IconMaker とは](#iconmaker-とは)
2. [動作条件](#動作条件)
3. [フォルダ構成（配布 ZIP）](#フォルダ構成配布-zip)
4. [起動と終了](#起動と終了)
5. [機能](#機能)
6. [データの保存場所](#データの保存場所)
7. [制限事項](#制限事項)
8. [困ったとき](#困ったとき)
9. [免責](#免責)
10. [ライセンス](#ライセンス)
11. [ソースから動かす](#ソースから動かす)
12. [English](#english)

## IconMaker とは

趣味の Windows 向け **アイコン特化の画像編集**です。特定のアプリ専用ではありません。キャンバスに塗るか、持っている画像を開いて、**PNG・ICO・ストア提出用の 7 種画像**をフォルダへ出します。

他のアプリの実行ファイルへ、アイコンを自動では付けません。付け方は、各自の環境で行ってください。

ソースの改変・fork は [LICENSE](LICENSE)（MIT）の範囲で自由です。著作権は IconMaker Project に帰属します。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 動作条件

| 項目 | 要件 |
|------|------|
| OS | Windows 10 以降（x64） |
| ランタイム | [.NET 10 Desktop Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/10.0)（未導入の場合は 1 回インストール） |
| ネットワーク | 不要です。絵や設定をネットに送りません |

<p align="right">(<a href="#top">トップへ</a>)</p>

## フォルダ構成（配布 ZIP）

GitHub Releases の Assets から **`IconMaker-{バージョン}.zip`**（例: `IconMaker-0.1.0.zip`）をダウンロードして展開します。

| パス | 内容 |
|------|------|
| `IconMaker.exe` | アプリ本体。これをダブルクリックして起動します |
| `はじめにお読みください.txt` | 短い案内 |
| `LICENSE` | MIT ライセンス |
| `THIRD-PARTY-NOTICES.txt` | 利用している第三者ソフトウェア |
| `困ったとき.md` | 起動や保存で困ったとき |

起動は `IconMaker.exe` です。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 起動と終了

1. ZIP を任意のフォルダに展開します。
2. `IconMaker.exe` をダブルクリックします。
3. 新規キャンバスの既定は 256×256 の透過です。画像のドラッグ＆ドロップでも開けます。
4. 設定タブで画面の言語を変えられます。選んだ言語は次回も使われます。
5. ×、メニューの終了、タスクバーの「ウィンドウを閉じる」では、決まったあとに窓が先に消えます。未保存があるときは、消す前に確認します。

配布 ZIP に個人の設定は入っていません。言語は使い始めてから `%AppData%\IconMaker\` に保存されます。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 機能

- 鉛筆・消しゴム・スポイト・塗りつぶし。ブラシ太さは 1〜16（既定 1）です
- 左に 16 / 32 / 48 / 256 の実寸プレビューがあります
- スペース＋ドラッグで移動、ホイールでカーソル位置を中心に拡大します。マスが大きいときだけグリッドを出します
- PNG、ICO（16・32・48・256。小さいサイズは透過つき）、ストア用 7 種フォルダを書き出せます
- サイズ変更（マスのまま／なめらか）、45 度回転（キャンバスを広げます。斜めは滑らか）、90 度回転
- 元に戻す／やり直す（最大 20）、切り取り／コピー／貼り付け
- 日本語、English、Español、Русский、简体中文、한국어。足りない文言は日本語に戻します
- JPEG は透過が無いため、白い背景で開き、警告を出します
- 同時に 2 つは起動しません

<p align="right">(<a href="#top">トップへ</a>)</p>

## データの保存場所

| 内容 | 場所 |
|------|------|
| 言語 | `%AppData%\IconMaker\settings.json` |

エクスプローラーのアドレス欄に `%AppData%\IconMaker` と入れると開けます。ZIP の中には入れません。絵のファイルは、保存ダイアログで選んだ場所です。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 制限事項

- レイヤー、選択範囲、直線・矩形・楕円、フィルターはありません
- ストアへの提出や証明書の取得はしません
- 他のアプリの exe やプロジェクトへ、アイコンを自動では付けません
- 同時に 2 つは起動できません（2 回目は案内して終了します）
- コード署名はしていません。exe を配ると SmartScreen の警告が出ることがあります

<p align="right">(<a href="#top">トップへ</a>)</p>

## 困ったとき

[docs/Troubleshooting.md](docs/Troubleshooting.md) を見てください。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 免責

IconMaker は趣味のツールです。保証はありません。ご自身の責任で使ってください。

Microsoft その他の商標は各権利者に帰属します。本ツールは Microsoft の公式製品ではなく、提携・承認もありません。

<p align="right">(<a href="#top">トップへ</a>)</p>

## ライセンス

[MIT License](LICENSE) です。著作権は IconMaker Project に帰属します。利用している第三者ソフトウェアは [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) を見てください。

開発への参加は [CONTRIBUTING.md](CONTRIBUTING.md) を見てください。変更履歴は [CHANGELOG.md](CHANGELOG.md) です。

<p align="right">(<a href="#top">トップへ</a>)</p>

## ソースから動かす

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) が必要です。こちらは開発者向けです。利用者は Releases の ZIP から `IconMaker.exe` を起動してください。

```powershell
dotnet run --project IconMaker.csproj -c Debug
```

テスト:

```powershell
dotnet test IconMaker.Tests\IconMaker.Tests.csproj -c Debug
```

配布 ZIP を出すとき:

```powershell
.\scripts\publish.ps1
```

出力は `dist\IconMaker\` と `dist\IconMaker-{バージョン}.zip` です。

<p align="right">(<a href="#top">トップへ</a>)</p>

---

## English

IconMaker is a Windows image editor for icons. Paint on the canvas or open an image, then export PNG, ICO, and a Store-style image pack to a folder. It does not patch other apps' executables.

### Quick start (release ZIP)

1. Download `IconMaker-{version}.zip` from [Releases](https://github.com/sin99999/IconMaker/releases).
2. Extract it, then double-click `IconMaker.exe`.
3. [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) is required.

Language is stored later under `%AppData%\IconMaker\`. See [docs/Troubleshooting.md](docs/Troubleshooting.md) if the window does not open.
