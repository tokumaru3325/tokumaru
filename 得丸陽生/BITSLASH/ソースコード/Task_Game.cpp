#include "MyPG.h"
#include "MyGameMain.h"

//Task_Effect00.cppの165行目のスクロール対応部分をコメントアウトしている。必要な場合元に戻す。

namespace bgm {
	void Init();//BGM機能全体の初期化。
	void Del();//BGM機能全体の終了。
	void EndCheck();//BGM機能全体の更新処理。
	void LoadFile(const std::string& resname, const std::string& filename);//ファイルを読み込むファイルの命名も可能。
	bool Play(const std::string& resname);//指定した名称の音源の再生。
	void Stop(const std::string& resname);//指定した名称の音源の停止。
	void AllStop();//読み込んだ音源全てを停止。
	void SetStartPos(const std::string& resname);//指定した音源の再生位置を先頭に。
	void VolumeControl(const std::string& resname, int volume);//指定した音源の音量調整。
}

namespace se {
	void Init(HWND);//se機能全体の初期化。
	void Del();//se機能全体の終了。
	void EndCheck();//se機能全体の更新処理。
	void LoadFile(const std::string& resname, const std::string& filename);//ファイルを読み込むファイルの命名も可能。
	void Play(const std::string& resname);//音源の再生。
	void SetVolume(const std::string& resname, int Vol);//指定した音源の音量調整。
}

//ゲーム本編
namespace Game
{
	//ゲーム情報
	const int mapdatemanyX = 60;//マップチップをx方向にいくつ詰めるか。
	const int mapdatemanyY = 18;//マップチップをy方向にいくつ詰めるか。
	const int cameraX = 2;//元の画面のxサイズは480。それを倍にして使用しているため、表示するカメラのサイズを420＊何倍にするか決めるために使用する。
	const int cameraY = 2;//元の画面のｙサイズは270	。それを倍にして使用しているため、表示するカメラのサイズを420＊何倍にするか決めるために使用する。
	int  flagCnt = 0;//キャラクターの行動やエフェクトの出現を特定のタイミングで一度だけ出現させたいときに使う。現状playerAnim内のattackAppearでしか使っていない。
	int  playerStock;
	int  stageNum;
	bool checkMode;
	int cleardrawPosY;//ゴールに触れた後stageclearテキストを画面外に表示させるためのもの。
	DG::Image::SP  imgMapChip, imgPlayerMotionDate, imgBG_0, imgBG_1, imgGoal, imgStart, imgEnemy, imgMotionDate2, imgHitBase, imgAttack, imgPlayer, imgBlack, imgClear;

	enum class State { Non, Normal };
	enum class Motion { Move, Dead, Happy, Idle, Attack };
	enum class Angle_LR { Left, Right, Non };

	struct  MapData {
		int			arr[mapdatemanyY][mapdatemanyX];
		int         arr2[mapdatemanyY][mapdatemanyX];
		ML::Box2D	chip[20];
		ML::Box2D   mapHitbase;//マップ全体のあたり判定のための矩形。カメラとの判定材料。
	};
	struct  Chara {
		float		x;
		float		y;
		bool		hitFlag;
		ML::Box2D	hitBase;
		ML::Box2D	footBase;
		ML::Box2D   headBase;
		float		fallSpeed;
		float		jumpPow;
		ML::Box2D   drawBase;
		ML::Box2D   src;
		State       state;    //キャラクタの状態
		Motion      motion;   //キャラクタの姿勢
		Angle_LR    angle;    //キャラクタの向き
		int         moveCnt;//行動処理時間計測カウンタ
		int         motionCnt;//行動処理計測カウンタ
		int         animCnt;  //アニメーション処理カウンタ
		bool        animationLimit;//アニメーションを終わらせて別の行動に移行するか判別するためのもの。
		int         animationLimitCnt;//ゲーム全体でループさせる必要がなく、特定の状況でのみ動作するモーションが動作する時間を図るもの。例：攻撃モーション。
		bool        attackFlag;//特定の状況でのみ動作するモーションを終了させるためのもの。
		int         timeCnt;//時間を計測する。用途としてはmoveCntと同じ。足りなかったので追加した。enemyの処理でしか使っていない。（現状）
		int         anglePix;//キャラクターの向きごとにどれほどピクセルをずらして表示するかを指定するもの。現状攻撃でしか使わない。
		ML::Box2D   rightBase;//キャラクターの右側の判定に使う。enemyの判定にしか使っていない。
		ML::Box2D   leftBase;//キャラクターの左側の判定に使う。enemyの判定にしか使っていない。
		string      name;//キャラクターの名前判別。
	};

	struct Slash {
		ML::Box2D   slashBase;//飛ばさない攻撃判定
		float		x;
		float		y;
		State       state;
		int         anglePix;//矩形をキャラクターからどれほど離してして出現させるか、
	};

	Slash slash;
	void Slash_Initialize(Slash& s_, int x_, int y_);
	void Slash_Appear(int x_, int y_);
	void Slash_UpData(Slash& s_);
	void Slash_Render(Slash& s_);

	MapData  mapData;
	void  Map_Initialize(MapData& md_);
	bool  Map_Load(MapData& md_, int n_);
	void  Map_UpData(MapData& md_);
	void  Map_Render(MapData& md_);
	void  Map_RenderBackGround(MapData& md_);
	bool  Map_CheckHit(MapData& md_, const ML::Box2D& h_, Chara& c_);
	void  Map_CreateSGE(MapData& md_);//Start Goal Enemy

	Chara player;
	void  Player_Initialize(Chara& c_, int  x_, int  y_);
	void  Player_UpDate(Chara& c_);
	void  Player_Render(Chara& c_);
	void  Player_Anim(Chara& c_);

	Chara goal;
	void Goal_Initialize(Chara& c_, int x_, int y_);
	void Goal_UpDate(Chara& c_);
	void Goal_Render(Chara& c_);

	Chara start;
	void  Start_Initialize(Chara& c_, int x_, int y_);
	void  Start_UpDate(Chara& c_);
	void  Start_Render(Chara& c_);

	Chara enemy[30 * 17];
	void Enemy_Initialize(Chara& c_, int x_, int y_);
	void Enemy_UpDate(Chara& c_);
	void Enemy_Render(Chara& c_);
	void Enemy_Anim(Chara& c_);


	Chara attack[2];
	void Attack_Initialize(Chara& c_, int x_, int y_, Angle_LR d_);
	void Attack_UpDate(Chara& c_);
	void Attack_Render(Chara& c_);
	void Attack_Appear(int x_, int y_, Angle_LR d_);
	void Attack_Anim(Chara& c_);

	//接触判定
	bool  Chara_CheckHead(Chara& c_);
	bool  Chara_CheckFoot(Chara& c_);
	bool  Chara_CheckFall(MapData& md_, const ML::Box2D& h_, Chara& c_);//キャラクターが落下したか判定するもの。
	void  Chara_CheckMove(Chara& c_, ML::Vec2& e_);
	void  Chara_CheckInCamera(ML::Box2D& r_, Chara& c_);//キャラクターがカメラの外に出たら消滅させるもの。attackでしか使っていない。

	TaskFlag Check_State();

	//キャラクターの左,右端がマップに接触した際、反対のangleを返すもの。playerはプレイヤーが動かしているため、必要ない。敵の動作は完全に敵の処理に任せているので、反転させるときにこれが必要。
	Angle_LR Chara_CheckLR(Chara& c_);

	//カメラを画面の外に出さないCamera_UpDateに組み込まれている。
	void Camera_CheckMove();
	//マップとカメラが重なっているところだけを描画するもの。
	void Map_RenderInCamera(MapData& md_);
	//カメラの中心をプレイヤーにするためのもの。(プレイヤーを中心にカメラが動く)
	void Camera_UpDate();

	//-----------------------------------------------------------------------------
	//初期化処理
	//機能概要：プログラム起動時に１回実行される（素材などの準備を行う）
	//-----------------------------------------------------------------------------
	void Initialize()
	{
		//シーン切り替えを分かりやすくするために入れた
		ge->dgi->EffectState().param.bgColor = ML::Color(1, 0, 1, 0);

		cleardrawPosY = -100;

		checkMode = false;

		imgMapChip = DG::Image::Create("./data/image/TileMap.png");
		imgBG_0 = DG::Image::Create("./data/image/Background_0.png");
		imgBG_1 = DG::Image::Create("./data/image/Background_1.png");
		imgGoal = DG::Image::Create("./data/image/Goal.png");
		imgStart = DG::Image::Create("./data/image/Start.png");
		imgEnemy = DG::Image::Create("./data/image/EnemyT.png");
		imgHitBase = DG::Image::Create("./data/image/hitBase.png");
		imgAttack = DG::Image::Create("./data/effect/attack.png");
		imgPlayer = DG::Image::Create("./data/image/chousei.png");
		imgBlack = DG::Image::Create("./data/image/BGBlack.png");
		imgClear = DG::Image::Create("./data/image/clear.png");


		//マップの初期化
		Map_Initialize(mapData);
		//マップの読み込み
		Map_Load(mapData, stageNum);

		for (int i = 0; i < _countof(enemy); i++) {
			enemy[i].state = State::Non;
		}

		Map_CreateSGE(mapData);

		//プレイヤの初期化
		Player_Initialize(player, int(start.x), int(start.y));

		for (int i = 0; i < _countof(attack); i++) {
			attack[i].state = State::Non;
		}

		//カメラは画面の大きさを基準に大きさを決めていたが、Y軸の大きさがマップチップの個数を基準とした大きさと差異があるため。Y軸のみマップチップに合わせている。
		ge->camera2D = ML::Box2D(0, 0, 480 * cameraX, 32 * (mapdatemanyY - 1));

		//BGM
		bgm::LoadFile("stage", "./data/sound/BGM/stage.mp3");
		bgm::VolumeControl("stage", 60);
		bgm::Play("stage");


		//SE
		se::LoadFile("damageE", "./data/sound/SE/damage.wav");
		se::SetVolume("damageE", 1);


		se::LoadFile("damageP", "./data/sound/SE/damagePlayer.wav");
		se::SetVolume("damageP", 1);

		se::LoadFile("fall", "./data/sound/SE/fall.wav");
		se::SetVolume("fall", 1);

		se::LoadFile("jump", "./data/sound/SE/jump.wav");
		se::SetVolume("jump", 1);

		se::LoadFile("goal", "./data/sound/SE/goal.wav");
		se::SetVolume("goal", 1);

		se::LoadFile("attack", "./data/sound/SE/attack.wav");
		se::SetVolume("attack", 1);

	}
	//-----------------------------------------------------------------------------
	//解放処理
	//機能概要：プログラム終了時に１回実行される（素材などの解放を行う）
	//-----------------------------------------------------------------------------
	void Finalize()
	{
		imgMapChip.reset();
		imgPlayerMotionDate.reset();
		imgBG_0.reset();
		imgBG_1.reset();
		imgGoal.reset();
		imgStart.reset();
		imgMotionDate2.reset();
		imgHitBase.reset();
		imgAttack.reset();
		imgPlayer.reset();

	}
	//-----------------------------------------------------------------------------
	//実行処理
	//機能概要：ゲームの１フレームに当たる処理
	//-----------------------------------------------------------------------------
	TaskFlag UpDate()
	{

		auto  inp = ge->in1->GetState();
		Map_UpData(mapData);

		//プレイヤの行動
		Player_UpDate(player);

		Goal_UpDate(goal);

		Start_UpDate(start);

		for (int i = 0; i < _countof(enemy); i++) {
			Enemy_UpDate(enemy[i]);
		}


		for (int i = 0; i < _countof(attack); i++) {
			Attack_UpDate(attack[i]);
		}

		Slash_UpData(slash);

		if (player.motion == Motion::Happy) {
			cleardrawPosY += 5;
			if (cleardrawPosY >= 150) {
				cleardrawPosY = 150;
			}
		}

		if (inp.B4.down) {
			if (checkMode == false) {
				checkMode = true;
			}
			else if (checkMode == true) {
				checkMode = false;
			}
		}

		TaskFlag rtv = Check_State();
		return rtv;
	}
	//-----------------------------------------------------------------------------
	//描画処理
	//機能概要：ゲームの１フレームに当たる表示処理
	//-----------------------------------------------------------------------------
	void Render()
	{
		Map_RenderBackGround(mapData);


		for (int i = 0; i < _countof(attack); i++) {
			Attack_Render(attack[i]);
		}


		Slash_Render(slash);

		//プレイヤの表示
		Player_Render(player);

		for (int i = 0; i < _countof(enemy); i++) {
			Enemy_Render(enemy[i]);
		}

		Goal_Render(goal);

		Start_Render(start);

		Map_Render(mapData);

		if (player.motion == Motion::Happy) {
			ML::Box2D drawB(0, 0, 960, 540);
			ML::Box2D srcB(0, 0, 960, 540);
			imgBlack->Draw(drawB, srcB, ML::Color(0.5f, 0, 0, 0));

			ML::Box2D drawClear(170, 0, 620, 100);
			drawClear.Offset(0, cleardrawPosY);
			ML::Box2D srcClear(0, 0, 620, 100);
			imgClear->Draw(drawClear, srcClear);
		}

	}
	//-------------------------------------------------------------------------
//ゲームの進行状態を調べる
	TaskFlag Check_State()
	{
		auto  inp = ge->in1->GetState();
		//リセット

		if (player.state != State::Non) {
			//死亡判定
			if (player.motion == Motion::Dead) {
				if (player.moveCnt == 81) { ge->CreateEffect(99, ML::Vec2(300, 300)); }
				if (player.moveCnt >= 120) {
					playerStock--;
					if (playerStock <= 0) {
						return TaskFlag::GameOver;
					}
					else {
						return TaskFlag::StageLogo;
					}
				}
			}

			//クリア判定
			if (player.motion == Motion::Happy) {
				if (player.moveCnt == 81) { ge->CreateEffect(99, ML::Vec2(300, 300)); }
				if (player.moveCnt >= 120) {
					stageNum++;
					playerStock = 3;
					if (stageNum > 4) {
						return TaskFlag::Ending;
					}
					else {
						return TaskFlag::StageLogo;
					}
				}
			}
		}
		//ステージを継続する
		return TaskFlag::Game;
	}
	//-----------------------------------------------------------------------------





	//map
	//-----------------------------------------------------------------------------
	void  Map_Initialize(MapData& md_)
	{
		//eneCnt = 0;
		//マップのゼロクリア
		for (int y = 0; y < mapdatemanyY; ++y) {
			for (int x = 0; x < mapdatemanyX; ++x) {
				md_.arr[y][x] = 0;
			}
		}

		for (int y = 0; y < mapdatemanyY; ++y) {
			for (int x = 0; x < mapdatemanyX; ++x) {
				md_.arr2[y][x] = 0;
			}
		}

		//マップチップ情報の初期化
		for (int i = 0; i < 20; i++) {
			md_.chip[i] = ML::Box2D(32 * i, 0, 32, 32);
		}

		md_.mapHitbase = ML::Box2D(0, 0, 32 * mapdatemanyX, 32 * (mapdatemanyY - 1));
	}
	//
	//
	bool  Map_Load(MapData& md_, int n_)
	{
		//ファイルパスを作る
		string  filePath = "./data/map/map.haikei.csv";
		//ファイルを開く（読み込み）
		ifstream   fin(filePath);
		if (!fin) { return  false; }//読み込み失敗

		//配列にデータを取り込む  //CSV対応
		for (int y = 0; y < mapdatemanyY; ++y) {
			string lineText;
			getline(fin, lineText);
			istringstream  ss_lt(lineText);
			for (int x = 0; x < mapdatemanyX; ++x) {
				string  tc;
				getline(ss_lt, tc, ',');
				stringstream ss;
				ss << tc;
				ss >> md_.arr[y][x];
			}
		}


		//ファイルパスを作る
		string  filePath2 = "./data/map/map.stage" + to_string(n_) + ".csv";
		//string  filePath2 = "./data/map/map.stageOriginalEx.csv";
		//ファイルを開く（読み込み）
		ifstream   fin2(filePath2);
		if (!fin2) { return  false; }//読み込み失敗

		//配列にデータを取り込む  //CSV対応
		for (int y = 0; y < mapdatemanyY; ++y) {
			string lineText2;
			getline(fin2, lineText2);
			istringstream  ss_lt2(lineText2);
			for (int x = 0; x < mapdatemanyX; ++x) {
				string  tc2;
				getline(ss_lt2, tc2, ',');
				stringstream ss2;
				ss2 << tc2;
				ss2 >> md_.arr2[y][x];
			}
		}

		//ファイルを閉じる
		fin.close();
		fin2.close();
		return true;
	}
	//
	//
	//スタート・ゴール・罠敵などを生成する
	void  Map_CreateSGE(MapData& md_)
	{
		int eneCnt = 0;
		for (int y = 0; y < mapdatemanyY; ++y) {
			for (int x = 0; x < mapdatemanyX; ++x) {
				if (md_.arr2[y][x] == 12) {
					Goal_Initialize(goal, x * 32 + 32, y * 32 + 32);
					md_.arr2[y][x] = -1;
				}
				if (md_.arr2[y][x] == 11) {
					Start_Initialize(start, x * 32 + 32, y * 32 + 32);
					md_.arr2[y][x] = -1;
				}
				if (md_.arr2[y][x] == 10) {
					Enemy_Initialize(enemy[eneCnt], x * 32 + 16, y * 32 + 16);
					md_.arr2[y][x] = -1;
					eneCnt++;
				}
			}
		}
	}
	//
	//
	void  Map_UpData(MapData& md_)
	{
	}
	//
	//
	void  Map_Render(MapData& md_)
	{

		Map_RenderInCamera(mapData);

	}
	//
	// 
	void Map_RenderBackGround(MapData& md_) {
		ML::Box2D  draw(0, 0, 1920, 540);
		draw.Offset(-ge->camera2D.x / 5, -ge->camera2D.y / 5);
		ML::Box2D  src(0, 0, 1920, 540);
		imgBG_0->Draw(draw, src);

		ML::Box2D  draw1(0, 0, 1920, 540);
		draw.Offset(-ge->camera2D.x / 4, -ge->camera2D.y / 4);
		ML::Box2D  src1(0, 0, 1920, 540);
		imgBG_1->Draw(draw, src);
	}
	//
	//
	bool  Map_CheckHit(MapData& md_, const ML::Box2D& h_, Chara& c_)
	{
		ML::Rect  r = { h_.x, h_.y, h_.x + h_.w, h_.y + h_.h };
		//矩形がマップ外に出ていたら障害物に当たったことにする
		ML::Rect  m = { 0,0,32 * mapdatemanyX,32 * mapdatemanyY };
		if (r.left < m.left) { r.left = m.left; }
		if (r.top < m.top) { r.top = m.top; }
		if (r.right > m.right) { r.right = m.right; }
		if (r.bottom > m.bottom) { r.bottom = m.bottom; }

		//ループ範囲調整
		int sx, sy, ex, ey;
		sx = r.left / 32;
		sy = r.top / 32;
		ex = (r.right - 1) / 32;
		ey = (r.bottom - 1) / 32;

		//範囲内の障害物を探す
		for (int y = sy; y <= ey; ++y) {
			for (int x = sx; x <= ex; ++x) {
				if (-1 < md_.arr2[y][x] && 10 > md_.arr2[y][x]) {
					return true;
				}
				if (c_.name == "enemy") {
					if (md_.arr2[y][x] == -3) {
						return true;
					}
				}

			}
		}
		return false;
	}
	//-------------------------------------------------------------------------


	//player
	//-------------------------------------------------------------------------
	void  Player_Initialize(Chara& c_, int  x_, int  y_)
	{
		c_.x = float(x_);
		c_.y = float(y_);
		c_.hitFlag = false;
		c_.hitBase = ML::Box2D(-12, -22, 24, 44);
		c_.footBase = ML::Box2D(c_.hitBase.x, c_.hitBase.h + c_.hitBase.y, c_.hitBase.w, 1);
		c_.headBase = ML::Box2D(c_.hitBase.x, c_.hitBase.y - 1, c_.hitBase.w, 1);
		c_.fallSpeed = 0.0f;
		c_.jumpPow = -7.2f;
		c_.drawBase = ML::Box2D(0, 0, 0, 0);
		c_.src = ML::Box2D(0, 0, 0, 0);
		c_.state = State::Normal;
		c_.motion = Motion::Idle;
		c_.angle = Angle_LR::Right;
		c_.moveCnt = 0;
		c_.animCnt = 0;
		c_.animationLimit = false;
		c_.animationLimitCnt = 0;
		c_.name = "player";
	}
	//
	//
	void  Player_UpDate(Chara& c_)
	{
		if (c_.state == State::Non) { return; }
		c_.hitFlag = Chara_CheckFoot(c_);

		auto  inp = ge->in1->GetState();
		ML::Vec2  est = { 0, 0 };
		switch (c_.motion) {
		case Motion::Idle:
			if (inp.LStick.BL.on || inp.LStick.BR.on) {
				c_.motion = Motion::Move;
			}
			if (inp.B1.down) {
				if (Chara_CheckFoot(c_) == true) {//着地中のみジャンプ開始できる
					c_.fallSpeed = c_.jumpPow;
					se::Play("jump");
				}
			}
			if (Chara_CheckFoot(c_) == false) {
				c_.motion = Motion::Move;
			}
			if (inp.B3.down) {
				c_.motion = Motion::Attack;
			}
			break;
		case Motion::Move:
			if (inp.LStick.BL.on) { est.x -= 3;  c_.angle = Angle_LR::Left; }
			if (inp.LStick.BR.on) { est.x += 3;  c_.angle = Angle_LR::Right; }
			if (inp.B1.down) {
				if (Chara_CheckFoot(c_)) {//着地中のみジャンプ開始できる
					c_.fallSpeed = c_.jumpPow;
					se::Play("jump");
				}
			}
			if (inp.LStick.BL.on == false && inp.LStick.BR.on == false) {
				if (Chara_CheckFoot(c_)) {
					c_.motion = Motion::Idle;
				}
			}
			if (inp.B3.down) {
				if (Chara_CheckFoot(c_)) {
					c_.motion = Motion::Attack;
				}

			}
			break;
		case Motion::Dead:
			if (c_.animationLimit != true) {
				c_.animationLimitCnt++;
			}
			break;
		case Motion::Happy:
			break;
		case Motion::Attack:
			if (c_.animationLimit == false) {
				c_.animationLimitCnt++;
			}
			else if (c_.animationLimit == true) {
				c_.motion = Motion::Idle;
				c_.animationLimit = false;
				c_.animationLimitCnt = 0;
			}
			break;
		}

		est.y += c_.fallSpeed;

		//プレイヤーが落下した時の処理
		ML::Box2D hit = c_.hitBase.OffsetCopy(c_.x, c_.y);
		if (Chara_CheckFall(mapData, hit, c_) == true) {
			bgm::Stop("stage");

			if (c_.motion != Motion::Dead) { se::Play("fall"); }

			c_.motion = Motion::Dead;
			c_.moveCnt = 0;
		}

		Chara_CheckMove(c_, est);
		//足元接触判定
		if (Chara_CheckFoot(c_)) {
			c_.fallSpeed = 0;//落下速度0
		}
		else {
			c_.fallSpeed += ML::Gravity(32) * 3;//重力加速
		}

		//頭上接触判定
		if (c_.fallSpeed < 0) {
			if (Chara_CheckHead(c_)) {
				c_.fallSpeed = 0;
			}
		}


		Camera_UpDate();

		c_.moveCnt++;
		c_.animCnt++;

	}
	//
	//
	void  Player_Render(Chara& c_)
	{
		if (c_.state == State::Non) { return; }

		Player_Anim(c_);


		ML::Box2D  draw = c_.drawBase.OffsetCopy(int(c_.x), int(c_.y));
		draw.Offset(-ge->camera2D.x, -ge->camera2D.y);
		imgPlayer->Draw(draw, c_.src);

		if (checkMode) {
			ML::Box2D drawH = c_.hitBase.OffsetCopy(int(c_.x), int(c_.y));
			ML::Box2D srcH = ML::Box2D(0, 0, 32, 48);
			drawH.Offset(-ge->camera2D.x, -ge->camera2D.y);
			imgHitBase->Draw(drawH, srcH);
		}

	}
	//
	//
	void Player_Anim(Chara& c_) {
		switch (c_.motion) {
		case Motion::Idle:
			//drawBaseのｘの値が違うのは足元の描画をそろえるため。あたり判定に影響なし。
			switch ((c_.animCnt / 10) % 4) {
			case 0:	c_.src = ML::Box2D(0, 84, 31, 45);
				c_.drawBase = ML::Box2D(-19, -23, 31, 45);
				break;
			case 1:	c_.src = ML::Box2D(31, 84, 31, 45);
				c_.drawBase = ML::Box2D(-16, -23, 31, 45);
				break;
			case 2:	c_.src = ML::Box2D(62, 84, 31, 45);
				c_.drawBase = ML::Box2D(-17, -23, 31, 45);
				break;
			case 3:	c_.src = ML::Box2D(93, 84, 31, 45);
				c_.drawBase = ML::Box2D(-20, -23, 31, 45);
				break;
			}
			break;

		case Motion::Move:
			c_.drawBase = ML::Box2D(-18, -21, 35, 43);
			if (Chara_CheckFoot(c_)) {
				switch ((c_.animCnt / 6) % 6) {
				case 0: c_.src = ML::Box2D(0, 40, 35, 43); break;
				case 1: c_.src = ML::Box2D(35, 40, 35, 43); break;
				case 2: c_.src = ML::Box2D(70, 40, 35, 43); break;
				case 3: c_.src = ML::Box2D(105, 40, 35, 43); break;
				case 4: c_.src = ML::Box2D(140, 40, 35, 43); break;
				case 5: c_.src = ML::Box2D(175, 40, 35, 43); break;
				}
			}
			else {
				c_.drawBase = ML::Box2D(-16, -24, 32, 46);
				if (c_.fallSpeed < -2) {
					c_.src = ML::Box2D(0, 135, 32, 46);
				}
				else if (c_.fallSpeed >= -2 && c_.fallSpeed <= 2) {
					c_.src = ML::Box2D(32, 135, 32, 46);
				}
				else {
					c_.src = ML::Box2D(64, 135, 32, 46);
				}
			}
			break;
		case Motion::Dead:
			c_.drawBase = ML::Box2D(-25, -17, 50, 39);
			switch ((c_.animationLimitCnt / 7) % 8) {
			case 0: c_.src = ML::Box2D(0, 185, 45, 39); break;
			case 1: c_.src = ML::Box2D(45, 185, 45, 39); break;
			case 2: c_.src = ML::Box2D(90, 185, 45, 39); break;
			case 3: c_.src = ML::Box2D(135, 185, 45, 39); break;
			case 4: c_.src = ML::Box2D(180, 185, 45, 39); break;
			case 5: c_.src = ML::Box2D(225, 185, 45, 39); break;
			case 6: c_.src = ML::Box2D(270, 185, 45, 39); break;
			case 7: c_.animationLimit = true;
			}
			break;
		case Motion::Happy:
			c_.drawBase = ML::Box2D(0, 0, 0, 0);
			break;
		case Motion::Attack:
			c_.drawBase = ML::Box2D(-18, -15, 43, 37);//hitBaseの着地点に合わせている
			switch ((c_.animationLimitCnt / 5) % 8) {
			case 0:
				c_.src = ML::Box2D(0, 0, 43, 37);
				break;
			case 1:
				c_.src = ML::Box2D(43, 0, 43, 37);
				break;
			case 2:
				c_.src = ML::Box2D(86, 0, 43, 37);
				break;
			case 3:
				c_.src = ML::Box2D(129, 0, 43, 37);
				flagCnt++;
				if (flagCnt == 1) {
					Attack_Appear(int(c_.x), int(c_.y), c_.angle);
					se::Play("attack");
				}

				Slash_Appear(int(c_.x), int(c_.y));
				break;
			case 4:
				slash.state = State::Non;//slashはcase3の時の未出現するため、ここでslashを消す。
				c_.src = ML::Box2D(172, 0, 43, 37);
				break;
			case 5:
				c_.src = ML::Box2D(215, 0, 43, 37);
				break;
			case 6:
				c_.src = ML::Box2D(258, 0, 43, 37);
				break;
			case 7:
				c_.animationLimit = true;
				flagCnt = 0;
				break;
			}
			break;

		}
		if (c_.angle == Angle_LR::Left && c_.drawBase.w >= 0) {
			c_.drawBase.x = -c_.drawBase.x;
			c_.drawBase.w = -c_.drawBase.w;
		}
	}
	//-------------------------------------------------------------------------



	//移動・当たり判定
	//-------------------------------------------------------------------------
	void  Chara_CheckMove(Chara& c_, ML::Vec2& e_)
	{
		c_.hitFlag = false;	//移動判定の機能とは関係ない

		//横軸に対する移動
		while (e_.x != 0) {
			float  preX = c_.x;
			if (e_.x >= 1) { c_.x += 1;		e_.x -= 1; }
			else if (e_.x <= -1) { c_.x -= 1;		e_.x += 1; }
			else { c_.x += e_.x;	e_.x = 0; }
			ML::Box2D  hit = c_.hitBase.OffsetCopy(c_.x, c_.y);
			if (true == Map_CheckHit(mapData, hit, c_)) {
				c_.x = preX;		//移動をキャンセル
				break;
			}
		}
		//縦軸に対する移動
		while (e_.y != 0) {
			float  preY = c_.y;
			if (e_.y >= 1) { c_.y += 1;		e_.y -= 1; }
			else if (e_.y <= -1) { c_.y -= 1;		e_.y += 1; }
			else { c_.y += e_.y;	e_.y = 0; }
			ML::Box2D  hit = c_.hitBase.OffsetCopy(c_.x, c_.y);
			if (true == Map_CheckHit(mapData, hit, c_)) {
				c_.y = preY;		//移動をキャンセル
				break;
			}
		}
	}
	//
	//
	bool  Chara_CheckFoot(Chara& c_)//足元の接触判定
	{
		ML::Box2D  hit = c_.footBase.OffsetCopy(c_.x, c_.y);
		return  Map_CheckHit(mapData, hit, c_);
	}
	//
	//
	//左右の判定を行い、接触した場合に現在のangleとは反対のangleを返す。
	//enemyの判定にしか使っていない。
	Angle_LR Chara_CheckLR(Chara& c_)
	{

		ML::Box2D  hitR = c_.rightBase.OffsetCopy(c_.x, c_.y);
		ML::Box2D  hitL = c_.leftBase.OffsetCopy(c_.x, c_.y);
		if (Map_CheckHit(mapData, hitR, c_)) {
			return Angle_LR::Left;
		}
		if (Map_CheckHit(mapData, hitL, c_)) {
			return Angle_LR::Right;
		}
		return c_.angle;
	}
	//
	//
	bool Chara_CheckHead(Chara& c_)//頭上の接触判定 
	{
		ML::Box2D hit = c_.headBase.OffsetCopy(c_.x, c_.y);
		return Map_CheckHit(mapData, hit, c_);
	}
	//
	//
	bool Chara_CheckFall(MapData& md_, const ML::Box2D& h_, Chara& c_)
	{
		ML::Rect  r = { h_.x, h_.y, h_.x + h_.w, h_.y + h_.h };
		//矩形がマップ外に出ていたら障害物に当たったことにする
		ML::Rect  m = { 0,0,32 * mapdatemanyX,32 * mapdatemanyY };
		if (r.left < m.left) { r.left = m.left; }
		if (r.top < m.top) { r.top = m.top; }
		if (r.right > m.right) { r.right = m.right; }
		if (r.bottom > m.bottom) { r.bottom = m.bottom; }

		//ループ範囲調整
		int sx, sy, ex, ey;
		sx = r.left / 32;
		sy = r.top / 32;
		ex = (r.right - 1) / 32;
		ey = (r.bottom - 1) / 32;

		//落下判定
		for (int y = sy; y <= ey; ++y) {
			for (int x = sx; x <= ex; ++x) {
				if (md_.arr2[y][x] == -2) {
					return true;
				}
			}
		}
		return false;
	}
	//
	// 
	void Chara_CheckInCamera(ML::Box2D& r_,Chara& c_) {
		ML::Rect  c = {
        	ge->camera2D.x,
        	ge->camera2D.y,
        	ge->camera2D.x + ge->camera2D.w,
	        ge->camera2D.y + ge->camera2D.h
		};

		ML::Rect  m = {
			r_.x,
			r_.y,
			r_.x + r_.w,
			r_.y + r_.h
		};

		//マップの外に出ていたら位置をマップ内に戻す。
		if (c.right < m.right) {c_.state = State::Non; }
		if (c.bottom < m.bottom) { c_.state = State::Non; }
		if (c.left > m.left) { c_.state = State::Non; }
		if (c.top > m.top) { c_.state = State::Non; }
	}
	//---------------------------------------------------------------------------

	//goal
	//---------------------------------------------------------------------------

	void Goal_Initialize(Chara& c_, int x_, int y_) {
		c_.x = float(x_);
		c_.y = float(y_);
		c_.hitFlag = false;
		c_.hitBase = ML::Box2D(0, -32,32, 64);
		c_.footBase = ML::Box2D(0, 0, 0, 0);
		c_.headBase = ML::Box2D(0, 0, 0, 0);
		c_.fallSpeed = 0.0f;
		c_.jumpPow = 0.0f;
		c_.drawBase = ML::Box2D(-32, -32, 64, 64);
		c_.src = ML::Box2D(0, 0, 64, 64);
		c_.state = State::Normal;
		c_.motion = Motion::Move;
		c_.angle = Angle_LR::Right;
		c_.moveCnt = 0;
		c_.animCnt = 0;
	}
	//
	//
	void Goal_UpDate(Chara& c_) {
		if (c_.state == State::Non) { return; }

		ML::Box2D me = c_.hitBase.OffsetCopy(int(c_.x), int(c_.y));
		if (player.state == State::Normal) {
			if (player.motion == Motion::Move) {
				ML::Box2D you = player.hitBase.OffsetCopy(int(player.x), int(player.y));
				if (you.Hit(me)) {
					bgm::Stop("stage");
					se::Play("goal");
					player.motion = Motion::Happy;
					player.moveCnt = 0;
					player.animCnt = 0;
				}
			}
		}
	}
	//
	//
	void Goal_Render(Chara& c_) {
		if (c_.state == State::Non) { return; }
		ML::Box2D draw = c_.drawBase.OffsetCopy(int(c_.x), int(c_.y));
		draw.Offset(-ge->camera2D.x, -ge->camera2D.y);
		imgGoal->Draw(draw, c_.src);

	}
	//------------------------------------------------------------------------------


	//start
	//------------------------------------------------------------------------------
	void Start_Initialize(Chara& c_, int x_, int y_) {
		c_.x = float(x_);
		c_.y = float(y_);
		c_.hitFlag = false;
		c_.hitBase = ML::Box2D(-16, -32, 64, 64);
		c_.footBase = ML::Box2D(0, 0, 0, 0);
		c_.headBase = ML::Box2D(0, 0, 0, 0);
		c_.fallSpeed = 0.0f;
		c_.jumpPow = 0.0f;
		c_.drawBase = ML::Box2D(-32, -32, 64, 64);
		c_.src = ML::Box2D(0, 0, 64, 64);
		c_.state = State::Normal;
		c_.motion = Motion::Move;
		c_.angle = Angle_LR::Right;
		c_.moveCnt = 0;
		c_.animCnt = 0;
	}
	//
	//
	void Start_UpDate(Chara& c_) {
		if (c_.state == State::Non) { return; }
	}
	//
	//
	void Start_Render(Chara& c_) {
		if (c_.state == State::Non) { return; }
		ML::Box2D draw = c_.drawBase.OffsetCopy(int(c_.x), int(c_.y));
		draw.Offset(-ge->camera2D.x, -ge->camera2D.y);
		imgStart->Draw(draw, c_.src);
	}
	//---------------------------------------------------------------------------------------------


	//enemy
	//---------------------------------------------------------------------------------------------
	void Enemy_Initialize(Chara& c_, int x_, int y_) {
		c_.hitBase = ML::Box2D(-12, -16, 24, 32);
		c_.footBase = ML::Box2D(c_.hitBase.x, c_.hitBase.y + c_.hitBase.h, c_.hitBase.w, 1);
		c_.headBase = ML::Box2D(c_.hitBase.x, c_.hitBase.y - 1, c_.hitBase.w, 1);
		c_.drawBase = ML::Box2D(-14, -16, 28, 32);
		c_.x = float(x_);
		c_.y = float(y_);
		c_.hitFlag = false;
		c_.fallSpeed = 0.0f;
		c_.jumpPow = -7.2f;
		c_.src = ML::Box2D(0, 0, 32, 32);
		c_.state = State::Normal;
		c_.motion = Motion::Move;
		c_.angle = Angle_LR::Left;
		c_.moveCnt = 0;
		c_.motionCnt = 0;
		c_.animCnt = 0;
		c_.timeCnt = 0;
		c_.rightBase = ML::Box2D(c_.hitBase.x + c_.hitBase.w, c_.hitBase.y, 1, c_.hitBase.h);
		c_.leftBase = ML::Box2D(c_.hitBase.x - 1, c_.hitBase.y, 1, c_.hitBase.h);
		c_.name = "enemy";
	}
	//
	//
	void Enemy_UpDate(Chara& c_) {

		ML::Vec2  est = { 0, 0 };

		c_.motionCnt = c_.timeCnt % 192;//enemyを動かす時間を計測するもの。動作を192フレームで終了するため192で割った余りを代入している


		if (c_.state == State::Non) { return; }

		ML::Box2D me = c_.hitBase.OffsetCopy(int(c_.x), int(c_.y));
		if (player.state == State::Normal) {
			if (c_.motion != Motion::Dead) {
				if (player.motion != Motion::Dead) {
					ML::Box2D you = player.hitBase.OffsetCopy(int(player.x), int(player.y));
					if (you.Hit(me)) {
						se::Play("damageP");
						bgm::Stop("stage");
						player.motion = Motion::Dead;
						player.moveCnt = 0;
					}
				}
			}
		}


		//angleに応じて一定方向に移動させる
		c_.angle = Chara_CheckLR(c_);
		if (c_.motion == Motion::Move || c_.motion == Motion::Idle) {
			if (c_.angle == Angle_LR::Right) {
				est.x += 1;
			}

			if (c_.angle == Angle_LR::Left) {
				est.x -= 1;
			}
		}


		if (c_.motion != Motion::Dead) {
			c_.timeCnt++;
		}

		est.y += c_.fallSpeed;
		Chara_CheckMove(c_, est);



		if (Chara_CheckFoot(c_)) {
			c_.fallSpeed = 0;//落下速度0
		}
		else {
			c_.fallSpeed += ML::Gravity(32) * 3;//重力加速
		}


		c_.animCnt++;
	}
	//
	//
	void Enemy_Anim(Chara& c_) {
		if (c_.state == State::Non) { return; }

		switch (c_.motion) {
		case Motion::Attack:
			c_.drawBase = ML::Box2D(-21, -15, 42, 31);
			switch ((c_.animCnt / 10) % 4) {
			case 0: c_.src = ML::Box2D(0, 65, 42, 31); break;
			case 1: c_.src = ML::Box2D(42, 65, 42, 31); break;
			case 2: c_.src = ML::Box2D(84, 65, 42, 31); break;
			case 3: c_.src = ML::Box2D(126, 65, 42, 31); break;
			}
			break;
		case Motion::Move:
			c_.drawBase = ML::Box2D(-14, -16, 28, 32);
			switch ((c_.animCnt / 5) % 6) {
			case 0: c_.src = ML::Box2D(0, 0, 28, 32); break;
			case 1: c_.src = ML::Box2D(28, 0, 28, 32); break;
			case 2: c_.src = ML::Box2D(56, 0, 28, 32); break;
			case 3: c_.src = ML::Box2D(84, 0, 28, 32); break;
			case 4: c_.src = ML::Box2D(112, 0, 28, 32); break;
			case 5: c_.src = ML::Box2D(140, 0, 28, 32); break;
			}
			break;
		case Motion::Dead:
			c_.drawBase = ML::Box2D(-12, -10, 24, 20);
			switch ((c_.animCnt /  5) % 5) {
			case 0: c_.src = ML::Box2D(0, 35, 24, 20); break;
			case 1: c_.src = ML::Box2D(24, 35, 24, 20); break;
			case 2: c_.src = ML::Box2D(48, 35, 24, 20); break;
			case 3: c_.src = ML::Box2D(72, 35, 24, 20); break;
			case 4: c_.state = State::Non; break;
			}
			break;
		}

		if (c_.angle == Angle_LR::Left && c_.drawBase.w >= 0) {
			c_.drawBase.x = -c_.drawBase.x;
			c_.drawBase.w = -c_.drawBase.w;
		}
	}
	//
	//
	void Enemy_Render(Chara& c_) {
		if (c_.state == State::Non) { return; }

		Enemy_Anim(c_);

		ML::Box2D draw = c_.drawBase.OffsetCopy(int(c_.x), int(c_.y));
		draw.Offset(-ge->camera2D.x, -ge->camera2D.y);
		imgEnemy->Draw(draw, c_.src);


		if (checkMode) {
     		if (c_.motion != Motion::Dead) {
	    	    ML::Box2D drawH = c_.hitBase.OffsetCopy(int(c_.x), int(c_.y));
		        drawH.Offset(-ge->camera2D.x, -ge->camera2D.y);
	         	ML::Box2D srcH = ML::Box2D(0, 0, 32, 48);
         		imgHitBase->Draw(drawH, srcH);
	       	}
		}




	}
	//----------------------------------------------------------------------------------------


	//shot
	//----------------------------------------------------------------------------------------
	//---------------------------------------------------------------------------------------

	//attack
	//--------------------------------------------------------------------------------------

	//キャラクターの座標と向きを代入する
	void Attack_Initialize(Chara& c_, int x_, int y_, Angle_LR d_) {
		c_.x = float(x_);
		c_.y = float(y_);
		c_.hitFlag = false;
		c_.hitBase = ML::Box2D(-8, -10, 15, 20);
		c_.footBase = ML::Box2D(0, 0, 0, 0);
		c_.headBase = ML::Box2D(0, 0, 0, 0);
		c_.drawBase = ML::Box2D(-8, -10, 15, 20);
		c_.src = ML::Box2D(0, 0, 15, 20);
		c_.state = State::Normal;
		c_.motion = Motion::Move;
		c_.angle = d_;
		c_.moveCnt = 0;
		c_.animCnt = 0;
		c_.fallSpeed = -3.6f;
		c_.jumpPow = 0;
		c_.attackFlag = false;
		c_.anglePix = 16;
	}
	//
	//
	void Attack_UpDate(Chara& c_) {
		if (c_.state == State::Non) { return; }

		if (c_.motion == Motion::Move) {
			ML::Vec2 est(0, 0);
			if (c_.angle == Angle_LR::Left) { est.x += -7.0f; }
			else { est.x += +7.0f; }

			c_.x += est.x;

			//壁と重なったら消滅
			ML::Box2D me = c_.hitBase.OffsetCopy(int(c_.x), int(c_.y));
			if (Map_CheckHit(mapData, me,c_)) {
				c_.state = State::Non;
			}
			Chara_CheckInCamera(me, c_);


			if (c_.motion == Motion::Move) {
				ML::Box2D me = c_.hitBase.OffsetCopy(int(c_.x) + c_.anglePix, int(c_.y) + c_.anglePix);
				for (int i = 0; i < _countof(enemy); i++) {
					if (enemy[i].state == State::Normal) {
						if (enemy[i].motion != Motion::Dead) {
							ML::Box2D you = enemy[i].hitBase.OffsetCopy(int(enemy[i].x), int(enemy[i].y));
							if (you.Hit(me)) {
								//attack消滅
								c_.state = State::Non;
								enemy[i].animCnt = 0;
								enemy[i].motion = Motion::Dead;
								se::Play("damageE");
							}
						}
					}
				}
			}

			//キャラクターの向きに合わせて攻撃の表示する向きを変えている
			if (c_.angle == Angle_LR::Left && c_.drawBase.w >= 0) {
				c_.drawBase.x = -c_.drawBase.x;
				c_.drawBase.w = -c_.drawBase.w;
				c_.anglePix = -c_.anglePix;//キャラクターより少し前から出現させるための追加移動量。
			}

		}


		c_.moveCnt++;
	}
	//
	//
	void Attack_Render(Chara& c_) {
		if (c_.state == State::Non) { return; }

		Attack_Anim(c_);


		ML::Box2D draw = c_.drawBase.OffsetCopy(int(c_.x) + c_.anglePix, int(c_.y));
		draw.Offset(-ge->camera2D.x, -ge->camera2D.y);
		imgAttack->Draw(draw, c_.src);

		if (checkMode) {
	    	ML::Box2D drawh = ML::Box2D(-8, -10, 15, 20);
	    	ML::Box2D drawH = drawh.OffsetCopy(int(c_.x) + c_.anglePix, int(c_.y));//キャラクタの位置に合わせて出現位置を調整している
	    	ML::Box2D srcH = ML::Box2D(0, 0, 32, 48);
	    	drawH.Offset(-ge->camera2D.x, -ge->camera2D.y);
	    	imgHitBase->Draw(drawH, srcH);
		}

	}
	//
	//
	void Attack_Appear(int x_, int y_, Angle_LR d_) {

		for (int i = 0; i < _countof(attack); i++) {
			if (attack[i].state == State::Non) {
				Attack_Initialize(attack[i], x_, y_, d_);
				return;
			}
		}
	}

	void Attack_Anim(Chara& c_) {
		switch ((c_.moveCnt / 5) % 2) {
		case 0: c_.src = ML::Box2D(0, 0, 15, 20); break;
		case 1: c_.src = ML::Box2D(15, 0, 15, 20); break;
		}
	}
	//---------------------------------------------------------------------------------------------------


	//slash
	//---------------------------------------------------------------------------------------------------
	void Slash_Initialize(Slash& s_, int x_, int y_) {
		s_.x = float(x_);
		s_.y = float(y_);
		s_.slashBase = ML::Box2D(-17, -16, 34, 32);
		s_.state = State::Normal;
		s_.anglePix = 20;
	}

	void Slash_UpData(Slash& s_) {
		if (s_.state == State::Non) { return; }

		if (player.angle == Angle_LR::Left) {
			s_.anglePix = -s_.anglePix;//キャラクターより少し前から出現させるための追加移動量。
		}
		ML::Box2D me = s_.slashBase.OffsetCopy(int(s_.x) + s_.anglePix, int(s_.y));
		for (int i = 0; i < _countof(enemy); i++) {
			if (enemy[i].state == State::Normal) {
				if (enemy[i].motion != Motion::Dead) {
					ML::Box2D you = enemy[i].hitBase.OffsetCopy(int(enemy[i].x), int(enemy[i].y));
					if (you.Hit(me)) {
						//敵は一定時間で復帰する
						enemy[i].motion = Motion::Dead;
						enemy[i].animCnt = 0;
						se::Play("damageE");
					}
				}
			}
		}


	}
	//
	//
	void Slash_Render(Slash& s_) {
		if (s_.state == State::Non) { return; }

		if (checkMode) {
	    	ML::Box2D drawh = ML::Box2D(-17, -16, 34, 32);
	     	ML::Box2D drawH = drawh.OffsetCopy(int(s_.x) + s_.anglePix, int(s_.y));//キャラクタの位置に合わせて出現位置を調整している
	    	ML::Box2D srcH = ML::Box2D(0, 0, 32, 48);
	     	drawH.Offset(-ge->camera2D.x, -ge->camera2D.y);
		    imgHitBase->Draw(drawH, srcH);
		}

	}
	//
	//
	void Slash_Appear(int x_, int y_) {

		Slash_Initialize(slash,x_,y_);
	}

	//---------------------------------------------------------------------------------------------------


	//camera
	//---------------------------------------------------------------------------------------------------
	void Camera_CheckMove() {

		//カメラとマップの矩形を両方用意する。
		ML::Rect  c = {
			ge->camera2D.x,
			ge->camera2D.y,
			ge->camera2D.x + ge->camera2D.w,
			ge->camera2D.y + ge->camera2D.h
		};

		ML::Rect  m = {
			mapData.mapHitbase.x,
			mapData.mapHitbase.y,
			mapData.mapHitbase.x + mapData.mapHitbase.w,
			mapData.mapHitbase.y + mapData.mapHitbase.h
		};

		//マップの外に出ていたら位置をマップ内に戻す。
		if (c.right > m.right) { ge->camera2D.x = m.right - ge->camera2D.w; }
		if (c.bottom > m.bottom) { ge->camera2D.y = (m.bottom - ge->camera2D.h) - (mapData.mapHitbase.h - ge->camera2D.h); }
		if (c.left < m.left) { ge->camera2D.x = m.left; }
		if (c.top < m.top) { ge->camera2D.y = m.top; }

		//マップがカメラより小さい場合範囲をマップと同じにする。
		if (mapData.mapHitbase.w < ge->camera2D.w) { ge->camera2D.x = m.left; }
		if (mapData.mapHitbase.h < ge->camera2D.h) { ge->camera2D.y = m.top; }
	}
	//
	//
	void Map_RenderInCamera(MapData& md_) {

		if (false == md_.mapHitbase.Hit(ge->camera2D)) { return; }
		//カメラとマップの矩形を両方用意する。
		ML::Rect  c = {
			ge->camera2D.x,
			ge->camera2D.y,
			ge->camera2D.x + ge->camera2D.w,
			ge->camera2D.y + ge->camera2D.h
		};

		ML::Rect  m = {
			md_.mapHitbase.x,
			md_.mapHitbase.y,
			md_.mapHitbase.x + md_.mapHitbase.w,
			md_.mapHitbase.y + md_.mapHitbase.h
		};

		ML::Rect hit;
		hit.left = max(c.left, m.left);
		hit.top = max(c.top, m.top);
		hit.right = min(c.right, m.right);
		hit.bottom = min(c.bottom, m.bottom);

		//ループ範囲調整
		int sx, sy, ex, ey;
		sx = hit.left / 32;
		sy = hit.top / 32;
		ex = (hit.right - 1) / 32;
		ey = (hit.bottom - 1) / 32;

		//範囲内の障害物を探す
		for (int y = sy; y <= ey; ++y) {
			for (int x = sx; x <= ex; ++x) {
				if (md_.arr2[y][x] > -1 && md_.arr2[y][x] < 10) {
					ML::Box2D draw(0, 0, 32, 32);
					draw.Offset(x * 32, y * 32);
					draw.Offset(-ge->camera2D.x, -ge->camera2D.y);
					ML::Box2D src = md_.chip[md_.arr2[y][x]];
					imgMapChip->Draw(draw, src);
				}
			}
		}
	}
	//
	//
	void Camera_UpDate() {
		int px = ge->camera2D.w / 2;
		int py = ge->camera2D.h / 2;

		int cpx = int(player.x) - px;
		int cpy = int(player.y) - py;

		ge->camera2D.x = cpx;
		ge->camera2D.y = cpy;
		Camera_CheckMove();
	}
	//-------------------------------------------------------------------------------------------

	//-------------------------------------------------------------------------------------------
}