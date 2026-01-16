using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using TMPro.Examples;
using UnityEngine;

public class ConecMaster : MonoBehaviourPunCallbacks
{
    // Start is called before the first frame update
    void Start()
    {
        // PhotonServerSettingsの設定内容を使ってマスターサーバーへ接続する
        PhotonNetwork.ConnectUsingSettings();
    }


    // マスターサーバーへの接続が成功した時に呼ばれるコールバック
    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();  // ロビーに入る
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("joinsuccece");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
