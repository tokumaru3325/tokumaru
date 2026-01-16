using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Pun.Demo.Asteroids;

public class PlayerUISetUp : MonoBehaviourPunCallbacks
{
    [SerializeField] private Canvas hudCanvas;       // HUD
    [SerializeField] private Canvas headHpCanvas;    //頭上のHPバー
    // Start is called before the first frame update
    void Start()
    {

        if (photonView.IsMine)
        {
            // 自分のキャラクターなら画面固定HUDを有効
            if (hudCanvas != null) hudCanvas.gameObject.SetActive(true);
            if (headHpCanvas != null) headHpCanvas.gameObject.SetActive(false);
        }
        else
        {
            // 他人のキャラクターなら頭上HPバーを有効
            if (hudCanvas != null) hudCanvas.gameObject.SetActive(false);
            if (headHpCanvas != null) headHpCanvas.gameObject.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
