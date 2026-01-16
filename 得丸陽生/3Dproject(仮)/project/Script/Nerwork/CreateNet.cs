using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class CreateNet : MonoBehaviourPunCallbacks
{
    [SerializeField] CameraController cameraController;
    [SerializeField] Transform spawn = default;
    public static string SelectedCharacter = "Arnval"; // デフォルト値
    public static string roomName = "room";//デフォルト値

    private List<RoomInfo> cachedRoomList = new List<RoomInfo>();
    // Start is called before the first frame update
    private void Start()
    {

        // PhotonServerSettingsの設定内容を使ってマスターサーバーへ接続する
        //PhotonNetwork.ConnectUsingSettings();
        var avatar = PhotonNetwork.Instantiate(SelectedCharacter, spawn.position, Quaternion.identity);

        if (avatar.GetComponent<PhotonView>().IsMine)
        {
            cameraController.target = avatar.transform;
        }
    }

    // マスターサーバーへの接続が成功した時に呼ばれるコールバック
    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();  // ロビーに入る

        // "Room"という名前のルームに参加する（ルームが存在しなければ作成して参加する）
        //PhotonNetwork.JoinOrCreateRoom("Room", new RoomOptions(), TypedLobby.Default);
    }

    // ゲームサーバーへの接続が成功した時に呼ばれるコールバック
    public override void OnJoinedRoom()
    {

        var avatar = PhotonNetwork.Instantiate(SelectedCharacter, spawn.position, Quaternion.identity);

        if (avatar.GetComponent<PhotonView>().IsMine)
        {
            cameraController.target = avatar.transform;
        }
    }

    //ロビーにいる状態で、マスターサーバー内でルームが作成されると更新される。
    //public override void OnRoomListUpdate(List<RoomInfo> roomList)
    //{
    //    foreach (var info in roomList)
    //    {
    //        if (!info.RemovedFromList)
    //        {
    //            Debug.Log($"Room: {info.Name} Players: {info.PlayerCount}/{info.MaxPlayers}");
    //        }
    //        else
    //        {
    //            Debug.Log($"Room removed: {info.Name}");
    //        }
    //    }

    //    //受け取った roomList は「更新があったルームのみ」なので、キャッシュして完全な一覧を生成する
    //    foreach (var room in roomList)
    //    {
    //        if (room.RemovedFromList)
    //        {
    //            cachedRoomList.RemoveAll(r => r.Name == room.Name);
    //        }
    //        else
    //        {
    //            var existing = cachedRoomList.Find(r => r.Name == room.Name);
    //            if (existing != null)
    //                cachedRoomList[cachedRoomList.IndexOf(existing)] = room;
    //            else
    //                cachedRoomList.Add(room);
    //        }
    //    }
    //}

    //void OnGUI()
    //{
    //    GUILayout.BeginVertical();
    //    GUILayout.Label("Available Rooms:");
    //    foreach (var room in cachedRoomList)
    //    {
    //        string label = $"{room.Name} ({room.PlayerCount}/{room.MaxPlayers})";
    //        if (GUILayout.Button(label))
    //        {
    //            PhotonNetwork.JoinRoom(room.Name);
    //        }
    //    }
    //    GUILayout.EndVertical();
    //}

    // Update is called once per frame
    void Update()
    {
        
    }
}
