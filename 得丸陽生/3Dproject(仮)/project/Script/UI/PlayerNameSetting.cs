using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerNameSetting : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private TextMeshProUGUI playerName = default;

    [SerializeField]
    private TMP_InputField playerNameInputField;

    // Start is called before the first frame update
    void Start()
    {
        PhotonNetwork.NickName = "Player";
        playerNameInputField.onValueChanged.AddListener(OnRoomNameInputFieldValueChanged);
    }

    private void OnRoomNameInputFieldValueChanged(string value)
    {
        if(value.Length > 0)
        {
            PhotonNetwork.NickName = value;
        }
        else
        {
            PhotonNetwork.NickName = "Player";
        }
    }


    // Update is called once per frame
    void Update()
    {
        //if (!playerName) return;
        //string input = playerName.text;

        //// 先頭・末尾の空白を削除
        //input = input.Trim();

        //if (!string.IsNullOrEmpty(input))
        //{
        //    PhotonNetwork.NickName = input;
        //}
        //if (playerName.text.Length > 0)
        //{
        //    PhotonNetwork.NickName = playerName.text;
        //}
    }
}
