using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public class LobyUpdateUI : MonoBehaviourPunCallbacks
{
    [SerializeField] private TextMeshProUGUI playerCountText; // 例: "2/4"
    [SerializeField] private Transform playerListContent; // ScrollView Content
    [SerializeField] private GameObject playerNamePrefab; // Text または TMP_Text プレハブ

    // Start is called before the first frame update
    void Start()
    {
        UpdateRoomUI();
    }

    // 他のプレイヤーが入ったとき
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdateRoomUI();
    }

    // 他のプレイヤーが退出したとき
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdateRoomUI();
    }


    private void UpdateRoomUI()
    {
        if (PhotonNetwork.CurrentRoom == null) return;

        //人数表示
        playerCountText.text = $"{PhotonNetwork.CurrentRoom.PlayerCount}/{PhotonNetwork.CurrentRoom.MaxPlayers}";

        //プレイヤー名リスト表示
        //古いリストを削除
        foreach (Transform child in playerListContent)
        {
            Destroy(child.gameObject);
        }

        //プレイヤー名を生成
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            GameObject nameObj = Instantiate(playerNamePrefab, playerListContent);
            foreach (var name in nameObj.GetComponentsInChildren<TextMeshProUGUI>())
            {
                name.text = player.NickName;
            }
            //if (tmpText != null)
            //{
            //    tmpText.text = player.NickName;
            //}
            //else
            //{
            //    TextMeshProUGUI text = nameObj.GetComponent<TextMeshProUGUI>();
            //    if (text != null) text.text = player.NickName;
            //}
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
