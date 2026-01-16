using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
using Photon.Pun;
using Photon.Pun.Demo.Asteroids;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UIElements;
using static PlayerStats;
using static UnityEngine.GraphicsBuffer;

[RequireComponent(typeof(PlayerStats))]
public class PlayerController : MonoBehaviourPunCallbacks
{
    bool IsGuard = false;
    public GameObject GuardPrefab;
    GameObject nowGuard;
    public Transform GuardPoint;
    private float guardTimeRemaining = 2.0f;

    public GameObject bulletPrefab;
    public float bulletForce = 20f;
    public Transform firePoint;

    float moveSpeed = 20.0f;
    public float mouseSensitivity = 100.0f;
    public float acceleration = 10.0f;//加速

    public Transform cameraTransform;
    Vector3 currentVelocity = Vector3.zero;
    Vector3 targetVelocity = Vector3.zero;

    float posXrotation = 0.0f;
    float posYrotation = 0.0f;
    PlayerStats stats;
    PState currentState;

    [SerializeField] CheckGround checkGround;

    [SerializeField] CapsuleCollider capsule;
    [SerializeField] AnimatorFunction AFunc;

    float gravity = -9.8f; // 重力
    Vector3 useToGravity = Vector3.zero;

    bool hover = false;

    float terminalVelocity = -100f; // 落下速度の最大値（マイナス方向）

    [SerializeField] Animator characterAnimator;

    [SerializeField] string[] animationBoolName;

    [SerializeField] float distance = 5f;       // 中心からカメラまでの距離
    float yaw = 0f;   // 水平角
    float pitch = 20f; // 垂直角
    float minPitch = -30f;
    float maxPitch = 60f;

    bool componentInit = false;

    Transform target;

    float lockOnRadius = 30f;
    public LayerMask playerLayer;


    private List<Transform> targetsList = new List<Transform>();
    int currentIndex = -1;

    float boost;
    bool boostLost = false;
    float boostCooldown = 0.0f;

    // Start is called before the first frame update
    void Start()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        stats = GetComponent<PlayerStats>();
        currentState = PState.Idle;

        //transform.rotation = Quaternion.Euler(0, 180f, 0);
        //transform.forward = cameraTransform.forward;

        cameraTransform = Camera.main.transform;
        if (cameraTransform != null)
        {
            Debug.Log("カメラないよ！！");
        }

        boost = stats.boost;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (photonView.IsMine)
        {

            ChangeState();
            StateMove();

            if (currentState != stats.state)
            {
                useToGravity.y = 0;
                currentState = stats.state;
            }

            //移動ベクトルまでゆっくりと追いつく
            currentVelocity = Vector3.MoveTowards(
                currentVelocity,
                targetVelocity,
                acceleration * Time.deltaTime
            );

            transform.position += currentVelocity * Time.deltaTime;


            SearchTarget();

            if(stats.currentHealth < 0)
            {
                photonView.RPC(nameof(KillSelf), RpcTarget.All);
                //Destroy(gameObject);
            }

            boostUpDate();
        }

    }

    void CameraRotation()
    {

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

        cameraTransform.position = transform.position + offset;
        cameraTransform.LookAt(transform.position);


    }


    /// <summary>
    /// キーボードを利用したキャラクターの移動
    /// </summary>
    void CharacterMove()
    {
        //プレイヤーの移動(wasd)
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");


        //カメラの向きを基準に移動方向を決定。
        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;           // 垂直成分を無視
        camForward.Normalize();       // 長さ1に正規化

        Vector3 camRight = cameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();

        targetVelocity = camRight * h + camForward * v;

        //spaceキー入力で上昇
        if (Input.GetKey(KeyCode.Space))
        {
            targetVelocity += Vector3.up;
        }

        //空中にいる場合下降が可能
        if (stats.playerOnGround != PlayerOnGround.IsGround)
        {
            if (Input.GetKey(KeyCode.LeftControl))
            {
                targetVelocity += Vector3.down;
            }
        }

        // 長さ1に正規化されたベクトルに移動量を掛けて移動ベクトルにする
        targetVelocity = targetVelocity.normalized * stats.moveSpeed;


        //移動している方向へプレイヤーを正面に向ける
        Vector3 moveDir = currentVelocity; // 既に計算済みの移動ベクトル
        moveDir.y = 0f;
        if (moveDir.sqrMagnitude > 0.001f) // 移動がある場合のみ回転
        {
            transform.forward = moveDir.normalized;
        }

    }



    /// <summary>
    /// 弾発射処理
    /// </summary>
    [PunRPC]
    void Shoot()
    {
        //ロックオンしたターゲットがいれば、ターゲットの方向を向いて弾を打つ。いなければ自身の今向いている方向に弾を打つ。
        if(target == null)
        {
            firePoint.rotation = transform.rotation;
            Debug.Log("自分の");
        }
        else
        {
            RotationToTarget(target, firePoint);
            Debug.Log("ターゲットの");
        }

        Ballet bulletcs = bulletPrefab.GetComponent<Ballet>();
        if (bulletcs)
        {
            bulletForce = bulletcs.bulletForce;
        }
        //弾を生成する。弾は自身が持つ速度の値を参照して発射速度を変える。
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        Ballet prefabcs = bullet.GetComponent<Ballet>();
        rb.velocity = firePoint.forward * bulletForce;
        //自身を弾を打ったプレイヤーとして登録
        prefabcs.shooter = gameObject;
    }

    /// <summary>
    /// 今のキャラクターの状態に応じて処理を変える
    /// </summary>
    void StateMove()
    {
        switch (stats.state)
        {
            case PState.Idle:
                CharacterMove();
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (!hover)
                    {
                        hover = true;
                    }
                    else
                    {
                        hover = false;
                    }
                }
                break;
            case PState.Moving:
                CharacterMove();
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (!hover)
                    {
                        hover = true;
                    }
                    else
                    {
                        hover = false;
                    }
                }

                if (!hover && stats.playerOnGround != PlayerOnGround.IsGround && !KeyCheckUp())
                {
                    UseGravity();
                }
                else
                {
                    useToGravity.y = 0.0f;
                }
                    break;
            case PState.Falling:
                if (!boostLost)
                {
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        if (!hover)
                        {
                            hover = true;
                        }
                        else
                        {
                            hover = false;
                        }
                    }
                    CharacterMove();
                }
                if (!hover)
                {
                    UseGravity();
                }
                targetVelocity = Vector3.zero;
                break;
            case PState.Jumping:
                CharacterMove();
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (!hover)
                    {
                        hover = true;
                    }
                    else
                    {
                        hover = false;
                    }
                }
                break;
            case PState.Down:
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (!hover)
                    {
                        hover = true;
                    }
                    else
                    {
                        hover = false;
                    }
                }
                CharacterMove();

                break;
            case PState.shot:
                targetVelocity = Vector3.zero;

                RotationToTarget(target,transform);

                if (AFunc.shotOk)
                {
                    photonView.RPC(nameof(Shoot), RpcTarget.All);
                    //Shoot();
                    AFunc.shotOk = false;
                }
                break;
            case PState.Damage:
                if (stats.takeDamage)
                {
                    characterAnimator.Play("Damage", 0, 0f);
                    stats.takeDamage = false;
                }
                targetVelocity = Vector3.zero;
                break;
            case PState.Guard:
                if (guardTimeRemaining > 0.0f)
                {
                    guardTimeRemaining -= Time.deltaTime;
                }

                if (!IsGuard)
                {
                    RotationToTarget(target, transform);
                    IsGuard = true;
                }

                targetVelocity = Vector3.zero;
                photonView.RPC(nameof(GuardOnOff), RpcTarget.All,true);
                //GuardOnOff(true);
                break;
            default:
                break;
        }

    }

    /// <summary>
    /// プレイヤーの状態を入力やダメージに応じて変化させる。
    /// </summary>
    void ChangeState()
    {
        switch (stats.state)
        {
            case PState.Idle:
                if (stats.takeDamage)
                {
                    stats.state = PState.Damage;
                    UpdateAnimation("IsDamage");
                    stats.takeDamage = false;
                }
                else
                {
                    if (KeyCheckHorizontal())
                    {
                        stats.state = PState.Moving;
                        UpdateAnimation("IsMove");
                    }
                    if (KeyCheckUp())
                    {
                        stats.state = PState.Jumping;
                        UpdateAnimation("IsJump");
                    }
                    if (KeyCheckShot())
                    {
                        stats.state = PState.shot;
                        UpdateAnimation("IsShoot");
                    }
                    if (KeyCheckGuard())
                    {
                        stats.state = PState.Guard;
                        InitGuard();
                        UpdateAnimation("IsGuard");
                    }
                    if (KeyCheckDown() && stats.playerOnGround != PlayerOnGround.IsGround)
                    {
                        stats.state = PState.Down;
                        UpdateAnimation("IsDown");
                    }
                    if ((!hover && stats.playerOnGround != PlayerOnGround.IsGround && NoInput()) || boostLost)
                    {
                        stats.state = PState.Falling;
                        UpdateAnimation("IsFall");
                    }
                }
                break;
            case PState.Moving:
                if (KeyCheckUp() && !KeyCheckHorizontal())
                {
                    stats.state = PState.Jumping;
                    UpdateAnimation("IsJump");
                }
                if (KeyCheckDown() && stats.playerOnGround != PlayerOnGround.IsGround)
                {
                    stats.state = PState.Down;
                    UpdateAnimation("IsDown");
                }
                if (KeyCheckShot())
                {
                    stats.state = PState.shot;
                    UpdateAnimation("IsShoot");
                }
                if (KeyCheckGuard())
                {
                    stats.state = PState.Guard;
                    InitGuard();
                    UpdateAnimation("IsGuard");
                }
                if (NoInput())
                {
                    stats.state = PState.Idle;
                    UpdateAnimation("IsIdle");
                }
                if ((!hover && stats.playerOnGround != PlayerOnGround.IsGround && NoInput()) || boostLost)
                {
                    stats.state = PState.Falling;
                    UpdateAnimation("IsFall");
                }
                if (stats.takeDamage)
                {
                    stats.state = PState.Damage;
                    UpdateAnimation("IsDamage");
                    stats.takeDamage = false;
                }
                break;
            case PState.Falling:
                if (!boostLost)
                {
                    if (KeyCheckHorizontal())
                    {
                        stats.state = PState.Moving;
                        UpdateAnimation("IsMove");
                    }
                    if (KeyCheckUp())
                    {
                        stats.state = PState.Jumping;
                        UpdateAnimation("IsJump");
                    }
                    if (KeyCheckGuard())
                    {
                        stats.state = PState.Guard;
                        InitGuard();
                        UpdateAnimation("IsGuard");
                    }
                    if (hover || stats.playerOnGround == PlayerOnGround.IsGround)
                    {
                        stats.state = PState.Idle;
                        UpdateAnimation("IsIdle");
                    }
                }
                if (KeyCheckShot())
                {
                    stats.state = PState.shot;
                    UpdateAnimation("IsShoot");
                }
                if (stats.takeDamage)
                {
                    stats.state = PState.Damage;
                    UpdateAnimation("IsDamage");
                    stats.takeDamage = false;
                }

                break;
            case PState.Jumping:
                if (KeyCheckHorizontal() && !KeyCheckUp())
                {
                    stats.state = PState.Moving;
                    UpdateAnimation("IsMove");
                }
                if (KeyCheckDown() && stats.playerOnGround != PlayerOnGround.IsGround)
                {
                    stats.state = PState.Down;
                    UpdateAnimation("IsDown");
                }
                if (KeyCheckShot())
                {
                    stats.state = PState.shot;
                    UpdateAnimation("IsShoot");
                }
                if (KeyCheckGuard())
                {
                    stats.state = PState.Guard;
                    InitGuard();
                    UpdateAnimation("IsGuard");
                }
                if (hover && NoInput())
                {
                    stats.state = PState.Idle;
                    UpdateAnimation("IsIdle");
                }
                if ((!hover && stats.playerOnGround != PlayerOnGround.IsGround && NoInput()) || boostLost)
                {
                    stats.state = PState.Falling;
                    UpdateAnimation("IsFall");
                }
                if (KeyCheckShot())
                {
                    stats.state = PState.shot;
                    UpdateAnimation("IsShoot");
                }
                if (stats.takeDamage)
                {
                    stats.state = PState.Damage;
                    UpdateAnimation("IsDamage");
                    stats.takeDamage = false;
                }
                break;
            case PState.Down:
                //if (KeyCheckHorizontal())
                //{
                //    stats.state = PState.Moving;
                //    UpdateAnimation("IsMove");
                //}
                if (KeyCheckUp())
                {
                    stats.state = PState.Jumping;
                    UpdateAnimation("IsJump");
                }
                if (KeyCheckShot())
                {
                    stats.state = PState.shot;
                    UpdateAnimation("IsShoot");
                }
                if (KeyCheckGuard())
                {
                    stats.state = PState.Guard;
                    InitGuard();
                    UpdateAnimation("IsGuard");
                }
                if (NoInput() || stats.playerOnGround == PlayerOnGround.IsGround)
                {
                    stats.state = PState.Idle;
                    UpdateAnimation("IsIdle");
                }
                if (boostLost)
                {
                    stats.state = PState.Idle;
                    UpdateAnimation("IsFall");
                }
                if (stats.takeDamage)
                {
                    stats.state = PState.Damage;
                    UpdateAnimation("IsDamage");
                    stats.takeDamage = false;
                }
                break;
            case PState.shot:
                if (!KeyCheckShot() && AFunc.shootEnd)
                {
                    stats.state = PState.Idle;
                    AFunc.shootEnd = false;
                    AFunc.shotOk = false;

                    Quaternion currentRotation = transform.rotation;
                    // Y軸の回転のみを保持し、X軸とZ軸の回転を除去
                    Quaternion fixedRotation = Quaternion.Euler(0f, currentRotation.eulerAngles.y, 0f);
                    // 新しい回転を適用
                    transform.rotation = fixedRotation;

                    //transform.rotation = Quaternion.Euler(0f, transform.rotation.y, transform.rotation.z);
                    UpdateAnimation("IsIdle");
                }
                if (stats.takeDamage)
                {
                    stats.state = PState.Damage;
                    AFunc.shootEnd = false;
                    AFunc.shotOk = false;

                    Quaternion currentRotation = transform.rotation;
                    // Y軸の回転のみを保持し、X軸とZ軸の回転を除去
                    Quaternion fixedRotation = Quaternion.Euler(0f, currentRotation.eulerAngles.y, 0f);
                    // 新しい回転を適用
                    transform.rotation = fixedRotation;

                    stats.takeDamage = false;
                    UpdateAnimation("IsDamage");
                }
                break;
            case PState.Damage:
                if (!stats.takeDamage && AFunc.damageEnd)
                {
                    AFunc.damageEnd = false;
                    stats.state = PState.Idle;
                    UpdateAnimation("IsIdle");
                }
                break;
            case PState.Guard:
                if (guardTimeRemaining <= 0.0f)
                {
                    stats.state = PState.Idle;
                    AFunc.guardEnd = false;

                    Quaternion currentRotation = transform.rotation;
                    // Y軸の回転のみを保持し、X軸とZ軸の回転を除去
                    Quaternion fixedRotation = Quaternion.Euler(0f, currentRotation.eulerAngles.y, 0f);
                    // 新しい回転を適用
                    transform.rotation = fixedRotation;

                    photonView.RPC(nameof(GuardOnOff), RpcTarget.All,false);
                    //GuardOnOff(false);
                    UpdateAnimation("IsIdle");

                    IsGuard = false;
                }

                if (stats.takeDamage)
                {
                    stats.state = PState.Damage;

                    Quaternion currentRotation = transform.rotation;
                    // Y軸の回転のみを保持し、X軸とZ軸の回転を除去
                    Quaternion fixedRotation = Quaternion.Euler(0f, currentRotation.eulerAngles.y, 0f);
                    // 新しい回転を適用
                    transform.rotation = fixedRotation;


                    photonView.RPC(nameof(GuardOnOff), RpcTarget.All, false);
                    UpdateAnimation("IsDamage");
                    stats.takeDamage = false;
                    IsGuard = false;
                }
                //if (AFunc.guardEnd)
                //{
                //    stats.state = PState.Idle;
                //    AFunc.guardEnd = false;
                //    GuardOnOff(false);
                //    UpdateAnimation("IsIdle");
                //}
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// wasdの入力確認
    /// </summary>
    /// <returns></returns>
    bool KeyCheckHorizontal()
    {

        if (Input.GetAxis("Horizontal") != 0.0f)
        {
            return true;
        }
        if (Input.GetAxis("Vertical") != 0.0f)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// spaceキーの入力確認
    /// </summary>
    /// <returns></returns>
    bool KeyCheckUp()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 左コントロールキー入力確認
    /// </summary>
    /// <returns></returns>
    bool KeyCheckDown()
    {
        if (Input.GetKey(KeyCode.LeftControl))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 左クリック確認
    /// </summary>
    /// <returns></returns>
    bool KeyCheckShot()
    {
        if (Input.GetMouseButton(0))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// Qキー入力確認
    /// </summary>
    /// <returns></returns>
    bool KeyCheckGuard()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            return true;
        }
        return false;
    }



    /// <summary>
    /// アニメーション
    /// </summary>
    /// <param name="next"></param>
    void UpdateAnimation(string next)
    {
        if (characterAnimator == null)
        {
            Debug.Log("animator null!!");
            return;
        }

        if (animationBoolName == null || animationBoolName.Length == 0)
        {
            Debug.Log("animationboolname null!!");
            return;
        }
        foreach (var paramName in animationBoolName)
        {
            characterAnimator.SetBool(paramName, paramName == next);
        }

    }

    /// <summary>
    /// 何も入力がないことを確認
    /// </summary>
    /// <returns></returns>
    bool NoInput()
    {
        if (!KeyCheckDown() && !KeyCheckUp() && !KeyCheckHorizontal() && !KeyCheckGuard() && !KeyCheckShot())
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 敵の方へ回転する
    /// </summary>
    /// <param name="target"></param>
    /// <param name="self"></param>
    void RotationToTarget(Transform target,Transform self)
    {

        if(target == null)
        {
            return;
        }
        // ターゲットの方向を計算
        Vector3 direction = target.position - self.position;

        // 方向ベクトルがゼロでない場合に回転を適用
        if (direction != Vector3.zero)
        {
            // ターゲット方向を向くクォータニオンを計算
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            //// 現在の回転とターゲット回転の差分を計算
            //Quaternion rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            //// 回転を適用（X軸は固定）
            //transform.rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f);

            self.rotation = targetRotation;
        }
    }


    /// <summary>
    /// ガードオブジェクトを表示
    /// </summary>
    /// <param name="onOff"></param>
    [PunRPC]
    void GuardOnOff(bool onOff)
    {
        if (GuardPrefab == null || GuardPoint == null)
        {
            return;
        }
        if (onOff)
        {
            if (nowGuard == null)
            {
                //シールド生成
                nowGuard = Instantiate(GuardPrefab, GuardPoint.position, GuardPoint.rotation);
                nowGuard.transform.SetParent(GuardPoint);
                nowGuard.SetActive(true);
                Guard prefabcs = nowGuard.GetComponent<Guard>();
                //自身を生成者として登録
                prefabcs.playerController = this;
            }
            nowGuard.SetActive(true);
        }
        else
        {
            nowGuard.SetActive(false);
        }
    }

    /// <summary>
    /// ガード時間更新
    /// </summary>
    /// <param name="time"></param>
    [PunRPC]
    public void ExtendGuardTime(float time)
    {
        guardTimeRemaining = time;
    }

    /// <summary>
    /// ガード持続時間初期化
    /// </summary>
    void InitGuard()
    {
        guardTimeRemaining = 2.0f;
    }

    void SearchTarget()
    {
        //Collider[] hits = Physics.OverlapSphere(transform.position, lockOnRadius, playerLayer);
        //Transform closest = hits.OrderBy(c => (c.transform.position - transform.position).sqrMagnitude).Select(c => c.transform).FirstOrDefault();

        Collider[] hits = Physics.OverlapSphere(transform.position, lockOnRadius, playerLayer);//範囲内のプレイヤーを検索
        hits = hits.Where(c => c.gameObject != gameObject).ToArray();//自分自身を除外
        //ターゲットをリストとして登録
        targetsList = hits
            .Select(c => c.transform)//トランスフォームのみを抽出
            .OrderBy(t => (t.position - transform.position).sqrMagnitude)//自信と距離が近い順に並べ替え
            .ToList();//listに変換

        //ターゲットがいなかった場合
        if (targetsList.Count == 0)
        {
            target = null;
            currentIndex = -1;
            return;
        }

        //ターゲットがいた場合、tabキーで対象変更可能
        if (Input.GetKeyDown(KeyCode.Tab))
        {
             currentIndex = (currentIndex + 1) % targetsList.Count;
             target = targetsList[currentIndex];
                //ここにエフェクトやUI更新など追加する
            
        }

    }

    void OnDrawGizmosSelected()
    {
        // デバッグ用に検出範囲を可視化
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, lockOnRadius);
    }


    /// <summary>
    /// 自身を消滅させる
    /// </summary>
    [PunRPC]
    void KillSelf()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// ブースト残量更新
    /// </summary>
    void boostUpDate()
    {
        if (boostLost)
        {
            if (hover) hover = false;
            if(stats.playerOnGround == PlayerOnGround.IsGround)
            {
                boostCooldown -= 1 * Time.deltaTime;
            }
            if(boostCooldown <= 0)
            {
                stats.currentBoost = stats.boost;
                boostLost = false;
                hover = false;
            }
        }
        else
        {
            if(stats.playerOnGround != PlayerOnGround.IsGround)
            {
                switch (stats.state)
                {
                    case PState.walk:
                        stats.currentBoost -= 1.3f * Time.deltaTime;
                        break;
                    case PState.Jumping:
                        stats.currentBoost -= 1.5f * Time.deltaTime;
                        break;
                    case PState.Down:
                        stats.currentBoost -= 0.8f * Time.deltaTime;
                        break;
                    default:
                        stats.currentBoost -= 1.0f * Time.deltaTime;
                        break;
                }
            }
            if (stats.currentBoost <= 0.0f)
            {
                boostLost = true;
                boostCooldown = stats.boostCooldown;
                stats.currentBoost = 0.0f;
                if (hover) hover = false;
            }
        }
        Debug.Log($"boost {stats.currentBoost}");
    }

    /// <summary>
    /// 重力計算
    /// </summary>
    void UseGravity()
    {
        //useToGravity.y += gravity * Time.deltaTime;

        if( useToGravity.y > gravity )
        {
            useToGravity.y += gravity * Time.deltaTime;
        }
        // 速度に応じて上下移動
        transform.position += useToGravity * Time.deltaTime;
    }

}