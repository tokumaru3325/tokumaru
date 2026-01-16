using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;
using UnityEngine;

public class MasterReadyCheck : MonoBehaviourPunCallbacks
{
    // Start is called before the first frame update
    void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
    }


    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            if (AllPlayersReady())
            {
                // 全員準備完了 → ゲームシーンへ移行
                PhotonNetwork.CurrentRoom.IsOpen = false; // これ以上参加できないようにする
                PhotonNetwork.CurrentRoom.IsVisible = false;
                PhotonNetwork.LoadLevel("PlayerScene"); // 全員でシーン移行（自動同期ON前提）
            }
        }
    }

    private bool AllPlayersReady()
    {
        foreach (Player p in PhotonNetwork.PlayerList)
        {
            if (!(p.CustomProperties.ContainsKey("IsReady") && (bool)p.CustomProperties["IsReady"]))
            {
                return false;
            }
        }
        return true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
