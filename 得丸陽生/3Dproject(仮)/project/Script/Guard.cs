using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class Guard : MonoBehaviourPunCallbacks
{

    public PlayerController playerController; // Guard時間を管理するスクリプトへの参照
    public float extraGuardTime = 2f; // 延長する時間（秒）

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            if (playerController != null)
            {
                Debug.Log("ガード！！");
                //photonView.RPC("ExtendGuardTime", RpcTarget.All, extraGuardTime);
                playerController.ExtendGuardTime(extraGuardTime);
            }
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }
}
