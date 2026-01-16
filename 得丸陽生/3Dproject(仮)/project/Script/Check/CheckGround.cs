using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckGround : MonoBehaviour
{
    [SerializeField] Transform groundCheck;   // 足元位置
    [SerializeField] float groundDistance = 0.2f; // 判定距離
    [SerializeField] LayerMask groundMask;    // 地面レイヤー

    RaycastHit hit;
    public Vector3 hitGroundPos = Vector3.zero;


    public bool isGrounded { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.Raycast(
          groundCheck.position,     // 発射位置
          Vector3.down,             // 下方向
          out hit,
          groundDistance,           // 判定距離
          groundMask                 // ヒット対象レイヤー
        );

        Debug.DrawRay(groundCheck.position, Vector3.down * groundDistance,
              isGrounded ? Color.green : Color.red);
        if(isGrounded)
        {
            Vector3 hitPos = hit.point;
            hitGroundPos.y = hitPos.y;
        }
    }
}
