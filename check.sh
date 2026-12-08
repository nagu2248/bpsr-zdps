#!/bin/bash
# check.sh — このリポジトリの検証入口（他リポジトリの `npm run check` に相当）。
# upstream のコードは既存の警告が多いので警告では落とさず、ビルドの成否だけを見る。
# 実行時の確認（描画・パケットの取得）はゲーム PC でしかできない。
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")"
dotnet build BPSR-ZDPS-Tool.sln -c Release --nologo -v quiet -clp:ErrorsOnly
