[h1]概要[/h1]
本家 CustomSpawnAPI は Steam Workshop での公開を終えました。[b]このMODは Workshop で Custom Spawns API 2.3.0 を提供します。[/b] [url=https://github.com/CustomSpawnsTeam/CustomSpawns]Custom Spawns API[/url] 2.3.0 のフォーク版で（村の略奪や侵攻など、2.3.0 の機能も含みます）、Fringes of Chaos などの Workshop のサブMODはこのMODに直接依存します。
CustomSpawnAPIの詳細は上記リンクの本家ページを参照してください。

[b]v2.3.0.1 での変更:[/b] これまでは本家 CustomSpawnAPI（2.1.0 ベース）と差し替えて使うMODでしたが、2.3.0 ベースになり、Workshop の Fringes of Chaos と Fringes of Chaos Lite はこのMODを必須とします。v2.1.x で進行中のセーブデータは、この版では試していません。v2.1.x は [url=NEXUS_URL]Nexus Mods[/url] で引き続き入手できます。

私が把握しているいくつかの不具合を修正したバージョンになります。主な修正内容は以下の通りです:
[list]
[*]イベントハンドラ内の未処理例外によるマップティック中のクラッシュを防止
[*]スポーン・ダイアログにおけるNullReferenceエラーの修正
[*]ダイアログ優先度の競合を修正（int.MaxValue → 200に低減）
[*]パーティスポーンファクトリのnullリーダーガード追加
[*]Diplomacy.xml で同じ勢力が 2 回指定されると（2 つのサブMODが指定した場合も含む）、ファイルの残りが読まれなくなる問題を修正
[*]すべての勢力と敵対する設定のクランが、マップ上は敵対表示なのにプレイヤーを追わず、攻撃するとプレイヤーが宣戦したことになる問題を修正
[*]非致命的な問題（報酬スキーマ未設定等）でモーダルポップアップが出る問題を修正
[/list]

全ての重要なコードパスに例外安全ラッパーを適用しており、エラーが発生してもクラッシュせずゲーム内メッセージとして表示されます。

[h1]最終版について[/h1]
[b]v2.3.0.1 がこのフォークの最後の更新です。[/b]今後の Custom Spawns API の更新には追従しません。
本家 CustomSpawnAPI は Steam Workshop での公開を終えたため、Fringes of Chaos などのサブMODを Workshop で使う人のために、このフォークを残しておきます。
Nexus Mods を使える場合は、本家 [b]Custom Spawns API 2.3.0[/b] と [b]Custom Spawns API - Stable Patch[/b] の組み合わせをおすすめします。同じ修正を本家の上にかけるパッチで、本家の更新にも追従します。

[h1]注意点[/h1]
[list]
[*]既存のCustomSpawnAPI対応サブMODとの互換性があります（Fringes of Chaos、Calradia at Warなど）。XMLフォーマットは変更していません。
[*][b]本家CustomSpawnAPIとは併用出来ません！[/b] 同じ名前空間を共有しているため、クラッシュの原因となります。
[*]Custom Spawns API - Stable Patch とも併用しないでください。パッチは本家 CustomSpawnAPI 用です。
[*]対応ゲームバージョン: [b]v1.5.7[/b]
[*]このフォークの v2.1.x 以前で作ったセーブデータは、この版では試していません。
[/list]

[h1]使い方[/h1]
[b]Fringes of Chaos v1.2.0 以降と Fringes of Chaos Lite v1.1.4 以降は、そのままこのフォークで動きます。[/b] SubModule.xml を書き換える必要はありません。
[olist]
[*]本MODとサブMODをインストール。
[*]ランチャーで、本家CustomSpawnAPIが [b]無効[/b]、本MODとサブMODが [b]有効[/b] になっていることを確認して起動。
[*]ロード順: Harmony → Native → SandBoxCore → Sandbox → [b]CustomSpawnsStable[/b] → サブMOD（例: FringesofChaos）
[/olist]

それ以外の CustomSpawnAPI を前提とするMODは本家CustomSpawnAPIを要求するようになっているので、下記のように修正する必要があります。
[olist]
[*]サブMODのインストールフォルダを開く。
[*]サブMODの [b]SubModule.xml[/b] をテキストエディタで開く。
[*][b]DependedModules[/b] と [b]DependedModuleMetadatas[/b] の両方の欄にある [b]CustomSpawns[/b] を [b]CustomSpawnsStable[/b] に置換する。
[/olist]

[h1]その他[/h1]
本MODが原因でクラッシュする場合や不具合が発生する場合、下記にコメントをくれるか、スレッドを立ててください。

本家CustomSpawnAPIに準じて [b]GPL-3.0ライセンス[/b] で公開します。
ソースコード: [url=https://github.com/Imperarist/-Fork-CustomSpawnAPI]GitHub[/url]
