# CLAUDE.md — bpsr-zdps

（言語・コーディング方針・データソースの優先順位はワークスペースルートの `/workspace/CLAUDE.md` が定義する）

## プロジェクトの概要

DPS メーター [BPSR-ZDPS](https://github.com/Blue-Protocol-Source/BPSR-ZDPS)（MIT・C# / .NET 10・Windows 専用。ImGui + D3D11）を
自分好みに改変して使うための GitHub の fork（`nagu2248/bpsr-zdps`。**public**）。判断の根拠は `/workspace/docs/decisions/zdps-fork.md`。

| ディレクトリ | 内容 |
|---|---|
| `BPSR-ZDPS/` | メーター本体（ウィンドウ・集計・設定。同梱のゲームデータ `Data/`） |
| `BPSR-ZDPSLib/` | パケットの取得とメッセージ分解 |
| `BPSR-ZDPSServ/` | upstream のサーバー（ログの報告先）。使わないが upstream に合わせて残す |

## upstream との付き合い方（変更しないこと）

- **`master` が自分の改変版**。upstream は remote `upstream`（push 先は `DISABLE` にしてある）の `upstream/master` で追う
- **追従は `git fetch upstream` → `upstream/master` を merge**。rebase しない（`origin` へ push 済みの履歴を書き換えることになる）。
  upstream は毎日のように更新される（シーズンごとの回避策・ゲームデータの更新）ので、追従の手間を小さく保つのが最優先
- **改変は新しいファイルへ寄せ、既存のファイルへの変更は呼び出しを足す程度に留める** — upstream の変更と競合する面を減らす。
  書き方は upstream の流儀（命名・ImGui の使い方）に合わせる
- upstream へ返せる変更（不具合の修正・.NET の更新など）は 1 コミットに閉じておく。PR を出すかどうかはユーザーに確認する（外部送信）
- **取り込んだコミットはそのまま公開される**（`merge` が fork へ自動で送る）。ワークスペースの記録・データ・個人情報をコミットに入れない。
  コミットのメールはこのリポジトリの設定で GitHub の noreply にしてある
- **ワークスペースの他のリポジトリとデータ 4 層は、このリポジトリにも同梱データにも依存しない**。`BPSR-ZDPS/Data/` は
  ZDPS 自身が使うだけで、ワークスペースの値の根拠にはしない（ルート `CLAUDE.md`「データソースの優先順位」）

## 検証ゲート（完了条件）

**`./check.sh` 通過が完了条件**。中身はソリューションの Release ビルドで、upstream 由来の警告が多いので警告では落とさない。
描画とパケットの取得はゲーム PC でしか確かめられない。ゲーム PC への配置はゲーム PC への書き込みなので、ユーザーの許可を取ってから行う。
配布は upstream と同じ `publish.bat` の形（framework-dependent）で、ゲーム PC に .NET 10 Runtime が要る。
