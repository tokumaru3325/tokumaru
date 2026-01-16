#include "MyPG.h"
#include "MyGameMain.h"

#include "randomLib.h"

#include "easing.h"


namespace Game {
	extern int playerStock;
	extern int stageNum;
}

//ニューゲーム
namespace StageLogo {

	DG::Image::SP imgBack, imgFont,imgPlayer,imgStock;
	int timeCnt;
	void ImageFont_Draw(int x_, int y_, const char* msg_);


	//-----------------------------------------------------------------------------
	//初期化処理
	//機能概要：プログラム起動時に１回実行される（素材などの準備を行う）
	//-----------------------------------------------------------------------------
	void Initialize()
	{
		imgBack   = DG::Image::Create("./data/image/BGBlack.png");
		imgFont   = DG::Image::Create("./data/image/font_text.png");
		imgPlayer = DG::Image::Create("./data/image/chousei.png");
		imgStock  = DG::Image::Create("./data/image/stock.png");
		timeCnt = 0;
		ge->camera2D = ML::Box2D(0, 0, 480 * 2, 270 * 2);

	}
	//-----------------------------------------------------------------------------
	//解放処理
	//機能概要：プログラム終了時に１回実行される（素材などの解放を行う）
	//-----------------------------------------------------------------------------
	void Finalize()
	{
		imgBack.reset();
		imgFont.reset();
		imgPlayer.reset();
		imgStock.reset();
	}
	//-----------------------------------------------------------------------------
	//更新処理
	//機能概要：ゲームの１フレームに当たる処理
	//-----------------------------------------------------------------------------
	TaskFlag UpDate()
	{
		TaskFlag rtv = TaskFlag::StageLogo;
		if (timeCnt == 121) {
			ge->CreateEffect(99, ML::Vec2(300, 300));
		}
		else if (timeCnt > 160) {
            rtv = TaskFlag::Game;
		}
		

		timeCnt++;
		return rtv;
	}
	//-----------------------------------------------------------------------------
	//描画処理
	//機能概要：ゲームの１フレームに当たる表示処理
	//-----------------------------------------------------------------------------
	void Render()
	{
		ML::Box2D draw(0, 0, 960, 540);
		ML::Box2D src(0, 0, 960, 540);
		imgBack->Draw(draw, src);

		string buf;
		buf = "STAGE:" + to_string(Game::stageNum);
		ImageFont_Draw(360, 200, buf.c_str());

		buf = to_string(Game::playerStock);
		ImageFont_Draw(520, 295, buf.c_str());

		ML::Box2D drawPlayer(375, 270, 62, 90);
	    ML::Box2D srcPlayer(0, 84, 31, 45);
		imgPlayer->Draw(drawPlayer, srcPlayer);

		ML::Box2D drawStock(465, 300, 30, 30);
		ML::Box2D srcStock(0, 0, 50, 50);
		imgStock->Draw(drawStock, srcStock);

	}

	//-----------------------------------------------------------------------------
	//指定された文字列を画像フォントで描画する。
	//int x_ y_ 1文字目開始位置 X Y
	//char *msg_ 描画文字列
	//-----------------------------------------------------------------------------
	void ImageFont_Draw(int x_, int y_, const char* msg_) {

		int draw_x = x_, draw_y = y_;
		for (int i = 0; i < (int)strlen(msg_); i++) {
			int font_x = ((unsigned char)msg_[i]) % 16 * 32;
			int font_y = ((unsigned char)msg_[i]) / 16 * 32;
			ML::Box2D  draw(draw_x, draw_y, 45, 45);
			ML::Box2D  src(font_x, font_y, 32, 32);
			imgFont->Draw(draw, src);
			draw_x += 32;
		}
	}

}