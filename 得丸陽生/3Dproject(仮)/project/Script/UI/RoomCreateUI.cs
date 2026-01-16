using System.Collections;
using System.Collections.Generic;
//using TMPro.EditorUtilities;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RoomCreateUI : MonoBehaviourPunCallbacks
{
    // Start is called before the first frame update

    [SerializeField]
    private CanvasGroup canvas;

    [SerializeField]
    private Button createButton;

    [SerializeField]
    private TMP_InputField roomNameInputField;

    [SerializeField]
    private Button playerCnt2;

    [SerializeField]
    private Button playerCnt3;

    [SerializeField]
    private Button playerCnt4;

    private int roomPlayerCnt = 2;

    void Start()
    {
        if (canvas)
        {
            canvas.interactable = false;
        }

        if (roomNameInputField)
        {
            roomNameInputField.onValueChanged.AddListener(OnRoomNameInputFieldValueChanged);
            createButton.onClick.AddListener(OnCreateRoomButtonClick);
            playerCnt2.onClick.AddListener(OnPlayerCnt2Click);
            playerCnt3.onClick.AddListener(OnPlayerCnt3Click);
            playerCnt4.onClick.AddListener(OnPlayerCnt4Click);
        }
        createButton.interactable = false;
    }

    public override void OnJoinedLobby()
    {
        canvas.interactable = true;
    }

    private void OnRoomNameInputFieldValueChanged(string value)
    {
        createButton.interactable = (value.Length > 0);
    }

    private void OnCreateRoomButtonClick()
    {
        canvas.interactable = false;

        var roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = roomPlayerCnt;
        PhotonNetwork.CreateRoom(roomNameInputField.text,roomOptions);
    }

    private void OnPlayerCnt2Click()
    {
        roomPlayerCnt = 2;
    }

    private void OnPlayerCnt3Click()
    {
        roomPlayerCnt = 3;
    }

    private void OnPlayerCnt4Click()
    {
        roomPlayerCnt = 4;
    }

    public void OnJoiningRoom()
    {
        canvas.interactable = false;
    }

    public override void OnJoinedRoom()
    {
        gameObject.SetActive(false);
        SceneManager.LoadScene("LobyScene");
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        canvas.interactable = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
