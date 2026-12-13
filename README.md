<div id="top"></div>

<h1>
  <img src="Assets/App.png" alt="IconMaker" width="40" height="40" style="vertical-align: middle; margin-right: 10px;">
  IconMaker
</h1>

<p align="center"><strong>Windows 向けのアイコン作成用画像編集ソフトウェアです。キャンバスに描画するか既存の画像を開き、PNG・ICO・Microsoft Store 提出用画像をフォルダへ書き出します。</strong></p>

<p align="center">
  <a href="https://github.com/sin99999/IconMaker/actions/workflows/ci.yml"><img src="https://github.com/sin99999/IconMaker/actions/workflows/ci.yml/badge.svg" alt="Build and test"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue.svg" alt="License"></a>
  <a href="https://github.com/sin99999/IconMaker/releases"><img src="https://img.shields.io/github/v/release/sin99999/IconMaker?label=release" alt="Release"></a>
</p>

<p align="center">
  <a href="https://github.com/sin99999/IconMaker/releases">ダウンロード（Releases）</a> ·
  <a href="docs/Troubleshooting.md">トラブルシューティング</a> ·
  <a href="CONTRIBUTING.md">開発への参加</a>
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
11. [ソースから実行する](#ソースから実行する)
12. [English](#english)

## IconMaker とは

IconMaker は、Windows 向けのアイコン作成に特化した画像編集ソフトウェアです。特定のアプリケーション専用ではありません。キャンバスに描画するか、お手元の画像を開き、**PNG、ICO、Microsoft Store 提出用の 7 種類の画像**をフォルダへ書き出します。

他のアプリケーションの実行ファイルへ、アイコンを自動では設定しません。設定のしかたは、使う環境に合わせて決めてください。

ソースコードの改変およびフォークは、[LICENSE](LICENSE)（MIT License）の範囲で自由に行えます。著作権は IconMaker Project に帰属します。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 動作条件

| 項目 | 要件 |
|------|------|
| オペレーティングシステム | Windows 10 以降（x64） |
| ランタイム | [.NET 10 Desktop Runtime（x64）](https://dotnet.microsoft.com/download/dotnet/10.0)（未導入の場合は、初回のみインストールが必要です） |
| ネットワーク | 不要です。画像および設定をインターネットへ送信しません |

<p align="right">(<a href="#top">トップへ</a>)</p>

## フォルダ構成（配布 ZIP）

GitHub Releases の Assets から **`IconMaker-{バージョン}.zip`**（例: `IconMaker-0.1.0.zip`）をダウンロードし、展開してください。

| パス | 内容 |
|------|------|
| `IconMaker.exe` | アプリケーション本体です。ダブルクリックして起動します |
| `はじめにお読みください.txt` | 短いご案内です |
| `LICENSE` | MIT License です |
| `THIRD-PARTY-NOTICES.txt` | 利用している第三者ソフトウェアの通知です |
| `困ったとき.md` | 起動および保存でお困りのときの案内です |

起動は `IconMaker.exe` です。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 起動と終了

1. ZIP を任意のフォルダに展開します。
2. `IconMaker.exe` をダブルクリックします。
3. 新規キャンバスの既定は 256×256 ピクセルの透過画像です。画像のドラッグアンドドロップでも開けます。
4. メニューの「設定」→「言語」で表示言語を変更できます。選択した言語は、次回起動時も使用されます。
5. ファイルを保存せずに終了する場合は、確認のダイアログを表示します。

配布 ZIP に個人の設定は含まれません。言語設定は、利用開始後に `%AppData%\IconMaker\` へ保存されます。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 機能

- 鉛筆、消しゴム、スポイト、塗りつぶし、自動選択（同色のつながり。色の許容を変えられます）を利用できます。ブラシの太さは 1 から 16 までです（既定値は 1 です）。
- 選択範囲があるとき、塗りつぶしは選択をいまの色で塗り、消しゴム（または Delete）は選択を透明にします。Esc で選択を解除します。
- 左側に 16 / 32 / 48 / 256 ピクセルの実寸プレビューを表示します。48 の横に、黒背景と白背景での見え方も表示します。
- 自動選択に加え、矩形選択（ドラッグ）と投げ縄選択が利用できます。
- スペースキーを押しながらドラッグすると移動します。マウスホイールでは、カーソル位置を中心に拡大します。マスが大きいときだけ、グリッドを表示します。
- PNG、ICO（16・32・48・256。小さいサイズは透過付き）、Microsoft Store 提出用の 7 種類の画像を、1 つのフォルダへ書き出せます。ファイル名は、画像の種類と拡大率（100、125、150、200、400）です。
- サイズ変更（引き伸ばす／余白で合わせる／上下左右に透明を追加。補間はドットのまま／なめらか）、「透明を切り抜き」、「内容をキャンバスに合わせる」、45 度回転（キャンバスを広げます。斜めは滑らかです）、90 度回転が利用できます。
- 元に戻す／やり直す（最大 20 回）、切り取り／コピー／貼り付けが利用できます。
- 表示言語は日本語、English、Español、Português、Deutsch、Français、Русский、简体中文、繁體中文、한국어です。翻訳が足りない箇所は日本語で表示します。
- JPEG には透過がないため、白い背景で開き、警告を表示します。
- 同時に複数のプロセスは起動できません。

<p align="right">(<a href="#top">トップへ</a>)</p>

## データの保存場所

| 内容 | 場所 |
|------|------|
| 言語設定 | `%AppData%\IconMaker\settings.json` |

エクスプローラーのアドレス欄に `%AppData%\IconMaker` と入力すると開けます。配布 ZIP の中には保存しません。画像ファイルは、保存ダイアログで指定した場所へ書き出します。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 制限事項

- レイヤー、直線・楕円ツール、フィルターはありません。自動選択・矩形選択・投げ縄は利用できます。
- Microsoft Store への提出および証明書の取得は行いません。
- 他のアプリケーションの実行ファイルやプロジェクトへ、アイコンを自動では設定しません。
- 同時に複数のプロセスは起動できません（2 回目の起動時は案内を表示して終了します）。
- コード署名はしていません。実行ファイルを配布すると、SmartScreen の警告が表示されることがあります。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 困ったとき

[docs/Troubleshooting.md](docs/Troubleshooting.md) をご確認ください。

<p align="right">(<a href="#top">トップへ</a>)</p>

## 免責

本ソフトウェアは現状有姿で提供されます。明示または黙示を問わず、いかなる保証もいたしません。ご自身の責任においてご利用ください。

Microsoft その他の商標は、各権利者に帰属します。本ソフトウェアは Microsoft の公式製品ではなく、提携および承認もありません。

<p align="right">(<a href="#top">トップへ</a>)</p>

## ライセンス

[MIT License](LICENSE) です。著作権は IconMaker Project に帰属します。利用している第三者ソフトウェアについては、[THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) をご確認ください。

開発への参加は [CONTRIBUTING.md](CONTRIBUTING.md) をご確認ください。変更履歴は [CHANGELOG.md](CHANGELOG.md) です。

<p align="right">(<a href="#top">トップへ</a>)</p>

## ソースから実行する

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) が必要です。こちらは開発者向けです。ご利用者は Releases の ZIP から `IconMaker.exe` を起動してください。

```powershell
dotnet run --project IconMaker.csproj -c Debug
```

テスト:

```powershell
dotnet test IconMaker.Tests\IconMaker.Tests.csproj -c Debug
```

配布 ZIP を作成するとき:

```powershell
.\scripts\publish.ps1
```

出力先は `dist\IconMaker\` および `dist\IconMaker-{バージョン}.zip` です。

<p align="right">(<a href="#top">トップへ</a>)</p>

---

## English

IconMaker is a Windows image editor for creating icons. You can paint on the canvas or open an existing image, then export PNG, ICO, and seven Microsoft Store image types into one folder. Store file names combine the image type and a scale (100, 125, 150, 200, or 400). It does not write icons into other applications’ executables.

### Quick start (release ZIP)

1. Download `IconMaker-{version}.zip` from [Releases](https://github.com/sin99999/IconMaker/releases).
2. Extract the archive, then double-click `IconMaker.exe`.
3. [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) is required.

Display language is stored under `%AppData%\IconMaker\` after first use. See [docs/Troubleshooting.md](docs/Troubleshooting.md) if the window does not appear.
