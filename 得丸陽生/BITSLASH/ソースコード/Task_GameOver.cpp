#include "MyPG.h"
#include "MyGameMain.h"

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

//エンディング
namespace GameOver
{
	//ゲーム情報
	DG::Image::SP		img,imgFont;

	float               alpha;
	float               addAlpha;

	int                 timeCnt;
	bool                sceneChange;

	void ImageFont_Draw(int x_, int y_, const char* msg_);

	//-----------------------------------------------------------------------------
	//初期化処理
	//機能概要：プログラム起動時に１回実行される（素材などの準備を行う）
	//-----------------------------------------------------------------------------
	void Initialize()
	{
		img = DG::Image::Create("./data/image/GameOver.png");


		alpha = 0.0f;
		addAlpha = 0.0f;
		imgFont = DG::Image::Create("./data/image/font_text.png");

		bgm::LoadFile("gameover", "./data/sound/BGM/GameOver.mp3");
		bgm::VolumeControl("gameover", 60);
		bgm::Play("gameover");

		timeCnt = 0;
		sceneChange = false;
	}
	//-----------------------------------------------------------------------------
	//解放処理
	//機能概要：プログラム終了時に１回実行される（素材などの解放を行う）
	//-----------------------------------------------------------------------------
	void Finalize()
	{
		img.reset();
		imgFont.reset();
	}
	//-----------------------------------------------------------------------------
	//更新処理
	//機能概要：ゲームの１フレームに当たる処理
	//-----------------------------------------------------------------------------
	TaskFlag UpDate()
	{
		auto  inp = ge->in1->GetState();

		TaskFlag rtv = TaskFlag::GameOver;//取りあえず現在のタスクを指定

		if (true == inp.ST.down) {
			ge->CreateEffect(99, ML::Vec2(300, 300));
			sceneChange = true;
		}
		if (timeCnt > 50) {
			bgm::Stop("gameover");
			rtv = TaskFlag::Title;
			
		}

		if (sceneChange == true) {
			timeCnt++;

		}

		if (alpha >= 1) {
			addAlpha = -0.01f;
		}
		else if (alpha <= 0) {
			addAlpha = +0.01f;
		}

		alpha += addAlpha;

		return rtv;
	}
	//-----------------------------------------------------------------------------
	//描画処理
	//機能概要：ゲームの１フレームに当たる表示処理
	//-----------------------------------------------------------------------------
	void Render()
	{
		ML::Box2D  draw(0, 0, 960, 540);
		ML::Box2D  src(0, 0, 960, 540);
		img->Draw(draw, src);

		string buf;
		buf = "Push S:TITLE";
		ImageFont_Draw(300, 400, buf.c_str());
	}


	void ImageFont_Draw(int x_, int y_, const char* msg_) {

		int draw_x = x_, draw_y = y_;
		for (int i = 0; i < (int)strlen(msg_); i++) {
			int font_x = ((unsigned char)msg_[i]) % 16 * 32;
			int font_y = ((unsigned char)msg_[i]) / 16 * 32;
			ML::Box2D  draw(draw_x, draw_y, 32, 32);
			ML::Box2D  src(font_x, font_y, 32, 32);
			imgFont->Draw(draw, src, ML::Color(alpha, 1, 1, 1));
			draw_x += 32;
		}
	}
}