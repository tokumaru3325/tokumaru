using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviourPunCallbacks
{
    public Transform target;       // プレイヤー（追従対象）
    public float mouseSensitivity = 100.0f;

    [SerializeField] float distance = 5f;       // 中心からカメラまでの距離
    float yaw = 0f;   // 水平角
    float pitch = 0f; // 垂直角
    float minPitch = -30f;
    float maxPitch = 60f;

    bool ok = false;

    public Vector3 offsetV3 = new Vector3(0, 0, -5); // 背中側に回り込むオフセット


    public float moveSpeed = 5f;         // 移動スピード

    float rotationX = 0f;
    float rotationY = 0f;

    // Start is called before the first frame update
    void Start()
    {
        if (target != null)
        {
            //// キャラクターの向きに合わせてオフセットを回転させる
            //transform.position = target.position + target.rotation * offset;
            //transform.LookAt(target.position); // キャラクターの頭付近を見る



            //Vector3 desiredPosition = target.position
            //            + target.transform.forward * offsetV3.z; // 前後方向

            //transform.position = desiredPosition;
            //transform.LookAt(target.position); // 少し上を注視

            //yaw = Mathf.Atan2(target.forward.x, target.forward.z) * Mathf.Rad2Deg;
            //yaw += 180f; // forward の反対方向に回す

            // 180度回転させて背面に回す
            yaw += 180f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(target == null)
        {
            // --- マウスで視点回転 ---
            float mouseXe = Input.GetAxis("Mouse X") * 1;
            float mouseYe = Input.GetAxis("Mouse Y") * 1;

            rotationX += mouseXe;
            rotationY -= mouseYe;
            rotationY = Mathf.Clamp(rotationY, -80f, 80f); // 上下の回転制限

            transform.rotation = Quaternion.Euler(rotationY, rotationX, 0);

            // --- キー入力で移動 ---
            float horizontal = Input.GetAxis("Horizontal"); // A,D または ←, →
            float vertical = Input.GetAxis("Vertical");   // W,S または ↑, ↓

            Vector3 move = transform.right * horizontal + transform.forward * vertical;

            // --- 上昇/下降 ---
            if (Input.GetKey(KeyCode.Space))
            {
                move += Vector3.up;
            }
            if (Input.GetKey(KeyCode.LeftControl))
            {
                move += Vector3.down;
            }

            transform.position += move.normalized * moveSpeed * Time.deltaTime;
            return;
        }
        //if (photonView.IsMine)
        //{
        //    // マウス入力
        //    float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        //    float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        //    // 水平・垂直角を更新
        //    yaw += mouseX;
        //    pitch -= mouseY;
        //    pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        //    // カメラ位置を計算
        //    Vector3 offset;
        //    offset.x = distance * Mathf.Cos(Mathf.Deg2Rad * pitch) * Mathf.Sin(Mathf.Deg2Rad * yaw);
        //    offset.y = distance * Mathf.Sin(Mathf.Deg2Rad * pitch);
        //    offset.z = distance * Mathf.Cos(Mathf.Deg2Rad * pitch) * Mathf.Cos(Mathf.Deg2Rad * yaw);

        //    transform.position = target.position + offset;
        //    transform.LookAt(target.position);
        //}


        //if (!ok)
        //{
        //    if(Input.GetKeyUp(KeyCode.H))
        //    {
        //        ok = true;
        //    }
        //    return;
        //}


        // マウス入力
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 水平・垂直角を更新
        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // カメラ位置を計算
        Vector3 offset;
        offset.x = distance * Mathf.Cos(Mathf.Deg2Rad * pitch) * Mathf.Sin(Mathf.Deg2Rad * yaw);
        offset.y = distance * Mathf.Sin(Mathf.Deg2Rad * pitch);
        offset.z = distance * Mathf.Cos(Mathf.Deg2Rad * pitch) * Mathf.Cos(Mathf.Deg2Rad * yaw);

        Vector3 position = target.position;
        position.y = target.position.y + 1.5f;

        transform.position = position + offset;
        transform.LookAt(position);

        //transform.position = target.position + offset;
        //transform.LookAt(target.position);
    }
}
