CAPSULE DEPARTMENT　　第62版「十時に、いつもの席」
────────────────────────────
2026年8月31日。八花百貨店の、九つの夏の時間
どの階でも窓の向こうは同じ町です。片付けた後もその階の空と天気は変わりません。過去の年号は思い出の日付です。

屋上　13:00　入道雲
８階　15:00　夏の午後
７階　16:30　夕立
６階　18:00　雨上がりの虹
５階　19:30　夏祭りの夜
４階　21:00　街の灯り
３階　04:30　夜明け前の朝もや
２階　06:00　朝日と始発電車
１階　10:00　夏の朝

開封台の左にある回収機に殻を入れると、3段のレールを転がって受け皿を押し、左の大台で玉が動きます。
大量投入は一度に最大14組に分けて表示します。抽選する球数は投入した全個数分です。Escで台を離れても、歩いている間は続きます。
Unity HubでAssets、Packages、ProjectSettingsが並ぶこのフォルダーを選びます。
作成バージョンはUnity 6000.7.0f1、Windows 64-bit。Assets/Opening.unity を開いて再生します。
シーン上の「Capsule Shift」から開始し、実行時にC#で店内、カプセル、メニュー、音声を生成します。起動前はシーンに店内は表示されません。
操作は Play-JP.txt、見学版は View-JP.txtを参照。シーンの作り直しを含む開発用コマンドはUnityの -executeMethod MakeDemo.Build 。同梱のOpening.unityとプロジェクトの親のWin62フォルダーに上書きするので、編集する場合は専用コピーで使ってください。

起動方法
見学版が既定です。通常版は実行ファイルと同じ階層にPlay.txtを置くか、起動引数 -game を指定します。Unity EditorではAssetsの親にPlay.txtを作ると通常版になります。
主な変更箇所
Reunion.cs と Town.cs　西側の待合所、伝言板、商店街、バスと鳥
Roof.cs、RedSeat.cs、Exhibition.cs　写真展示とゴンドラの乗車
Postcards.cs と Chronicle.cs　写真、手紙、各階の回想、開業日の来客
Resources/Glaze.shader　屋内の経年表現、窓からの日差し、建物と写真の表面
Pile.cs　通路に出たカプセルも中央の山と同じ在庫を使用。Progress.cs の swept に取得状況を記録
Board.cs、Courses.cs、Progress.cs　途中マスの購入、各ページの全印特典と速度調整
OpeningBeat.cs、PeelStudio.cs　コインの音と開封の動き
Tour.cs、Checks.cs　実行ファイルに -proof を付けて検証。通常版は -game -proof。画像とテスト用ファイルを実行フォルダーの一つ上に作成
内蔵画像生成機能を使用した追加素材は Resources/Shoten.png と Family32.png。生成指示は同梱の Shoten32.txt と Family32.txt。
RedSeat.cs　開業当日の観覧車。赤いゴンドラの視点と途中下車を制御。

第36版　Resources/City2026.png は内蔵画像生成機能で作成した現代の街の遠景。生成指示は City2026.txt に収録。Town.cs と Chronicle.cs で8階の表示を切り替え、Glaze.shader で屋上・反射・8階の窓に描画します。

第39版　Resources/Country1965.png は内蔵画像生成機能で作成した開業日の地方の商店街と住宅地の遠景。生成指示は Town1965.txt に収録。

第39版　Bridge1970～Bridge2026は、Country1965と現代の資料City2026をもとに内蔵画像生成機能で制作。生成指示は Bridge39.txt。

第40版　Bridge1990、Bridge2000、Bridge2010を内蔵画像生成機能で新規に制作。生成指示は Bridge40.txt。

第41版　Bridge1990を河川敷の盆踊り広場に変更。内蔵画像生成機能で制作。生成指示は Festival41.txt。

第42版　背景の鉄橋・電車・花火・高架を画像生成機能で取り除いた。生成指示は Riverside42.txt。Riverside.cs の立体モデル、SummerStars.shader の花火、Glaze.shader の川の光を重ねている。見学版の起動時に -proof -riverFilm を付けると、テスト中に7階から5階までの連番画像を出力する。

第43版　WindowSounds.cs で列車・雨・太鼓・花火・河川敷・速い開封の音を合成。-proof -riverFilm と -movie の書き出しでは環境音と開封音を別々に確認できます。

第44版　Shopping.cs に携帯カゴと順番変更を追加。-game -movie -shopping で12秒のプレイ例を出力。

第56版　回収機は WhiteRush.cs、SmartBall.cs、PinField.cs、Bingo.cs、MedalHall.cs。通常版に -proof -game -cabinet を付けてテスト録画。保存先 summer62.json。

第50版　Collapse.cs で山の動きと拾う位置を同期。連番画像は Mountain58 に毎秒30枚。

第51版　Balance.cs に強化費用と開封速度の試験。-proof -game -ledger51 で実行。

第52版　横ドラッグから上への引き上げを連続で操作可能に変更。-game -movie の動画は入力処理を通して再現。

第53版　Integration53.cs で開封に合わせた表示、保存と階移動のテスト。
第54版　Throughput54.cs でまとめて回収した際の待ち時間と報酬を比較。
第55版　Trail55.cs で残りの位置とカゴへの移動を案内。
第56版　FirstTrip56.cs で最初のカゴ拡張までの案内と殻の自動返却時の表示を調整。Checks.cs で初回案内、Trail55.cs で最後のカプセルの位置を検証。
通常版は summer62.json に保存し、初回に第61版以前のファイルから読み込みます。テストを始める際には -proof を付けると個人用のセーブを読み書きしません。

第57版　Snap57.cs は１個開封時のふた・器・景品の動き。Fortune57.cs は手動投入、回転盤とその検証。

第58版　Gravity58.cs、Collapse.cs、Pile.cs で実際の残り方から落下と収集を処理。Rush.cs でカゴへ移るときの継ぎ目の向きを維持。-game -proof -steady で固定視点の収集テストを実行します。

第59版　BigBoard59.cs で同じ盤面を歩行時と接写時に切替。Dance59.cs と Yukata59.shader で5階の踊りを描画。-proof -game -show59 で大台と盆踊りを検証。-record59 追加で Scene59 に連番を出力。

第60版　Return60.csでレールと受け皿を描きます。発射前の移動時間と予約球数を保存。-proof -game -rail60 で途中再開と投入数を検証し、-video60 を追加すると Rail60 に毎秒30枚で記録します。

第61版　Chronicle.cs で現在の各階を表示。復元状態はセーブの開通階と最終手紙から判定します。見学版は窓辺でVを再度押すと、その階の古い景色に切り替わります。

第62版　Summer62.cs と August62.cginc で階別の天気、Showers62.shader で窓の雨粒を描画。見学版に -proof -summer62 で全階の天候と上下移動を検証。-film62 の追加で毎秒24枚の連番画像をReel62へ出力。
