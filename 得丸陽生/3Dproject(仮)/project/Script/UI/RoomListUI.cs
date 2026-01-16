using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;
using UnityEngine;
using System.Xml;
using UnityEngine.UIElements;
using TMPro;
using UnityEngine.SceneManagement;

public class RoomListUI : MonoBehaviourPunCallbacks
{

    public GameObject roomButtonPrefab;      // ルームボタンプレハブ（Inspector で指定）
    public Transform contentParent;          // ScrollView の Content オブジェクト（Inspector で指定）
    private Dictionary<string, GameObject> roomButtons = new Dictionary<string, GameObject>();

    [SerializeField]
    private TextMeshProUGUI playerCounter = default;

    [SerializeField]
    private CanvasGroup canvas;


    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (RoomInfo room in roomList)
        {
            if (room.RemovedFromList/* || room.PlayerCount == 0*/)
            {
                // 存在しない or 空のルームの場合は削除
                if (roomButtons.ContainsKey(room.Name))
                {
                    Destroy(roomButtons[room.Name]);
                    roomButtons.Remove(room.Name);
                }
            }
            else
            {
                // 既に表示中なら内容を更新
                if (roomButtons.ContainsKey(room.Name))
                {
                    UpdateRoomButton(roomButtons[room.Name], room);
                }
                else
                {
                    // 新しいルームとしてボタンを生成
                    var btn = Instantiate(roomButtonPrefab, contentParent, false);
                    btn.name = room.Name;
                    UpdateRoomButton(btn, room);
                    roomButtons.Add(room.Name, btn);

                    // ボタンクリックで入室
                    btn.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => {
                        canvas.interactable = false;
                        PhotonNetwork.JoinRoom(room.Name);
                    });
                }
            }
        }
    }

    private void UpdateRoomButton(GameObject btn, RoomInfo room)
    {
        foreach (var txt in btn.GetComponentsInChildren<Text>())
        {
            if (txt.name == "RoomName") txt.text = room.Name;
            else if (txt.name == "PlayerCount") txt.text = $"{room.PlayerCount}/{room.MaxPlayers}";

        }

        foreach (var txt in btn.GetComponentsInChildren<TextMeshProUGUI>())
        {
            txt.SetText("{0} / {1}", room.PlayerCount, room.MaxPlayers);
        }
    }

    public override void OnJoinedRoom()
    {
        SceneManager.LoadScene("LobyScene");
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        canvas.interactable = true;
    }
    //public void Show(RoomInfo roomInfo)
    //{
    //    nameLabel.text = roomInfo.Name;
    //    playerCounter.SetText("{0} / {1}", roomInfo.PlayerCount, roomInfo.MaxPlayers);

    //    // ルームが満員でない時のみ、参加ボタンを押せるようにする
    //    button.interactable = (roomInfo.PlayerCount < roomInfo.MaxPlayers);

    //    gameObject.SetActive(true);
    //}

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
