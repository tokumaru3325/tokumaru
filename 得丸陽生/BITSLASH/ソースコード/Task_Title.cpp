#include "MyPG.h"
#include "MyGameMain.h"

#include "randomLib.h"

#include "easing.h"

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

//タイトル画面
namespace Title
{
	//ゲーム情報
	int					logoPosY;
	DG::Image::SP       imgTitle,imgTitleText, imgFont;
	int                 timeCnt;
	bool                sceneChange;
	float               alpha;
	float               addAlpha;


	void ImageFont_Draw(int x_, int y_, const char* msg_);

	//-----------------------------------------------------------------------------
	//初期化処理
	//機能概要：プログラム起動時に１回実行される（素材などの準備を行う）
	//-----------------------------------------------------------------------------
	void Initialize()
	{
		imgTitle = DG::Image::Create("./data/image/Title.png");
		imgTitleText = DG::Image::Create("./data/image/TitleText.png");
		imgFont = DG::Image::Create("./data/image/font_text.png");

		logoPosY = -540; //タイトル画像の初期位置を画面外に配置する



		timeCnt = 0;
		sceneChange = false;
		alpha = 0.0f;
		addAlpha = 0.0f;

		bgm::LoadFile("title", "./data/sound/BGM/Title.mp3");
		bgm::VolumeControl("title",60);
		bgm::Play("title");


		ge->camera2D = ML::Box2D(0, 0, 480 * 2, 270 * 2);
	}
	//-----------------------------------------------------------------------------
	//解放処理
	//機能概要：プログラム終了時に１回実行される（素材などの解放を行う）
	//-----------------------------------------------------------------------------
	void Finalize()
	{
		imgTitle.reset();
		imgFont.reset();
	}
	//-----------------------------------------------------------------------------
	//更新処理
	//機能概要：ゲームの１フレームに当たる処理
	//-----------------------------------------------------------------------------
	TaskFlag UpDate()
	{
		auto inp = ge->in1->GetState();
		logoPosY += 18;
		if (logoPosY > 0) { logoPosY = 0; }

		TaskFlag rtv = TaskFlag::Title;//取りあえず現在のタスクを指定
		if (logoPosY >= 0) {
			if (true == inp.ST.down) {
				ge->CreateEffect(99, ML::Vec2(300, 300));
				sceneChange = true;
			}
			if (timeCnt > 50) {
				rtv = TaskFlag::NewGame;
				bgm::Stop("title");
			}
		}

		if (alpha >= 1) {
			addAlpha = -0.01f;
		}
		else if (alpha <= 0) {
			addAlpha = +0.01f;
		}

		alpha += addAlpha;

		if (sceneChange == true) {
		    timeCnt++;

		}

		return rtv;
	}
	//-----------------------------------------------------------------------------
	//描画処理
	//機能概要：ゲームの１フレームに当たる表示処理
	//-----------------------------------------------------------------------------
	void Render()
	{


		ML::Box2D  drawTitle(0, 0, 960, 540);
		ML::Box2D  srcTitle(0, 0, 960, 540);
		imgTitle->Draw(drawTitle, srcTitle);


		string buf;
		buf = "Push S:Start";
		ImageFont_Draw(300, 400, buf.c_str());


		ML::Box2D  drawText(150, 220, 660, 100);
		ML::Box2D  srcText(0, 0, 660, 100);
		imgTitleText->Draw(drawText, srcText);

	}
	//------------------------------------------------------------------------------


	//------------------------------------------------------------------------------
	void ImageFont_Draw(int x_, int y_, const char* msg_) {

		int draw_x = x_, draw_y = y_;
		for (int i = 0; i < (int)strlen(msg_); i++) {
			int font_x = ((unsigned char)msg_[i]) % 16 * 32;
			int font_y = ((unsigned char)msg_[i]) / 16 * 32;
			ML::Box2D  draw(draw_x, draw_y, 32, 32);
			ML::Box2D  src(font_x, font_y, 32, 32);
			imgFont->Draw(draw, src,ML::Color(alpha,1,1,1));
			draw_x += 32;
		}
	}
}