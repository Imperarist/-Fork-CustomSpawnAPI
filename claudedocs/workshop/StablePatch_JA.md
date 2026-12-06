[b]Custom Spawns API - Stable Patch[/b] は、[b]手を加えていない[/b] [url=https://github.com/CustomSpawnsTeam/CustomSpawns]Custom Spawns API[/url] のクラッシュを直す、Harmony を使った小さなパッチです。

本家の Custom Spawns API の上に読み込まれるので、Fringes of Chaos や Calradia at War などのサブMODは、Custom Spawns API に依存したまま使えます。書き換えは要りません。

[h1]必要なもの[/h1]
[list]
[*]Bannerlord v1.5.7
[*]Harmony
[*]Custom Spawns API 2.3.0（本家）
[/list]

[h1]修正内容[/h1]
[list]
[*]Custom Spawns のキャンペーンイベントで例外が起きてもクラッシュしません。エラーを報告して、キャンペーンはそのまま続きます。
[*]Custom Spawns の会話で例外が起きてもクラッシュしません。その選択肢は表示されないか、何もしません。
[*]Custom Spawns の会話の優先度を最大値から 200 に下げ、他の会話を押しのけないようにしました。
[*]会話の結果「Peace」が動くようにしました。
[*]会話の結果「Battle」と「Surrender」で、パーティがいないときにクラッシュしないようにしました。
[*]英雄のいないクランには、持ち主のいないパーティを作らずスポーンを見送ります。
[*]Diplomacy.xml で同じ勢力が 2 回指定されたとき（2 つのサブMODが指定した場合も含む）に、ファイルの残りが読まれなくなる問題を直しました。
[*]すべての勢力と戦うよう設定したクランが、プレイヤーとも本当に戦争状態になります。そのパーティはプレイヤーを追いかけ、攻撃してもプレイヤーが宣戦したことになりません。
[*]報酬のスキーマがないときにポップアップが開かないようにしました。
[*]そのほかの細かな修正（初回処理を個別に実行、キャンペーンごとにサブMODの一覧を読み直し、パーティ ID が空のときの例外）。
[/list]

エラーを捕まえたときは、その場所で初めてのものだけ Custom Spawns のエラーと同じように表示します（メッセージと Logs）。2 回目以降はゲームのログにだけ書きます。
Custom Spawns API が更新されて合わなくなった修正は、適用せずにメインメニューで知らせます。ほかの修正はそのまま適用されます。

[h1]導入方法[/h1]
[list]
[*]Harmony と Custom Spawns API 2.3.0 を入れます。
[*]Custom Spawns API - Stable Patch を有効にします。
[*]読み込み順: Harmony → Native → SandBoxCore → Sandbox → Custom Spawns API → [b]Custom Spawns API - Stable Patch[/b] → サブMOD
[/list]

Custom Spawns API (Stable Fork) を使っていた場合は無効にしてください。Stable Fork は Custom Spawns API をまるごと複製したものなので、本家と一緒に動かしてはいけません。

[h1]ソースとライセンス[/h1]
Custom Spawns API と同じ GNU General Public License v3.0 です。Custom Spawns API は Custom Spawns Team の作品で、このパッチは同チームの公式配布物ではありません。
