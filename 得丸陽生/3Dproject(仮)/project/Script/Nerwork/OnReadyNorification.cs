using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;
using UnityEngine.UI;
using UnityEngine;

public class OnReadyNorification : MonoBehaviour
{

    [SerializeField]
    private Button readyButton;

    bool readyCheck = false;
    // Start is called before the first frame update
    void Start()
    {
        SetButtomColor(Color.red);

        readyButton.onClick.AddListener(OnReadyButtonPressed);
    }

    public void OnReadyButtonPressed()
    {
        if (!readyCheck)
        {
            ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable();
            props["IsReady"] = true;  // 準備OKを設定
            PhotonNetwork.LocalPlayer.SetCustomProperties(props);

            SetButtomColor(Color.green);

            readyCheck = true;
        }
        else
        {
            ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable();
            props["IsReady"] = false;   // 未準備に変更
            PhotonNetwork.LocalPlayer.SetCustomProperties(props);

            SetButtomColor(Color.red);

            readyCheck = false;
        }

    }

    public void SetButtomColor(Color color)
    {
        ColorBlock cb = readyButton.colors;
        cb.normalColor = color;      // 通常状態の色
        cb.highlightedColor = color; // ホバー時の色
        cb.pressedColor = color;     // 押した時の色
        cb.selectedColor = color;    // 選択状態の色
        cb.disabledColor = color;     // 無効化された時の色
        readyButton.colors = cb;           // 変更を反映
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
