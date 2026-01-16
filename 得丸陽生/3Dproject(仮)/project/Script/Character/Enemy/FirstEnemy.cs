using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using static PlayerStats;

public class FirstEnemy : BaseCharacter
{
    public CharacterState state = CharacterState.Idle;
    private Transform player;
    private float fireTimer;
    float lastFire = 0.0f;
    float lastDash = 0.0f;
    bool enterToStep = false;
    bool enterTojumoFall = false;

    float waitTimer = 0.0f;
    bool isWaiting = false;

    bool findTarget = false;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        health = 1000;
        defense = 0;
        player = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        SerchState();
        findTarget = Headmove();
        if (isWaiting)
        {
            if(waitTimer > 0)
            {
                waitTimer -= Time.deltaTime;
            }
        }
    }



    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
    }
    protected override void Move()
    {
        base.Move();
    }
    protected override bool Serch(float range)
    {
        if (player == null) return false;
        base.Serch(range);
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < range)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    protected override void Fire()
    {
        base.Fire();
        Ballet bulletcs = bulletPrefab.GetComponent<Ballet>();
        if (bulletcs)
        {
            bulletForce = bulletcs.bulletForce;
            fireCooldown = bulletcs.cooldown;
        }

        GameObject bullet = Instantiate(bulletPrefab, head.position, head.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb)
        {
            rb.velocity = head.forward * bulletForce;

        }
        Ballet prefabcs = bullet.GetComponent<Ballet>();
        if (prefabcs)
        {
            prefabcs.shooter = gameObject;
        }
    }

    protected override bool Headmove()
    {
        base.Headmove();

        Vector3 toPlayer = player.position - transform.position;
        Vector3 localDirection = transform.InverseTransformDirection(toPlayer.normalized);

        // プレイヤー方向の回転を計算
        // 左右角（XZ平面上の角度）
        float horizontalAngle = Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg;

        // 上下角（Y軸方向の角度）
        float verticalAngle = Mathf.Atan2(localDirection.y, localDirection.z) * Mathf.Rad2Deg;
        if (Mathf.Abs(horizontalAngle) <= 90f && Mathf.Abs(verticalAngle) <= 90f)
        {
            //Quaternion lookRotation = Quaternion.LookRotation(toPlayer.normalized);
            ////追加分
            //Vector3 euler = lookRotation.eulerAngles;

            //// 角度を0~180と-1~-180に変換
            //float pitch = euler.x > 180 ? euler.x - 360 : euler.x;
            //float yaw = euler.y > 180 ? euler.y - 360 : euler.y;

            ////回転できる角度を制限
            //pitch = Mathf.Clamp(pitch, -60f, 60f);
            //yaw = Mathf.Clamp(yaw, -70f, 70f);

            //Quaternion targetRotation = Quaternion.Euler(pitch, yaw, 0f);

            //head.rotation = Quaternion.Slerp(head.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            Quaternion targetRotation = Quaternion.LookRotation(toPlayer.normalized);
            head.rotation = Quaternion.Slerp(head.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            return true;
        }
        else
        {
            head.rotation = Quaternion.Slerp(head.rotation, transform.rotation, Time.deltaTime * rotationSpeed);
            return false;
        }


    }

    protected override void Step()
    {
        base.Step();

        if (!isStep)
        {
            int random = Random.Range(0, 2);
            if (random == 0)
            {
                targetVelocity = -transform.right * stepSpeed; // 左方向に目標速度セット
            }
            else
            {
                targetVelocity = transform.right * stepSpeed; // 左方向に目標速度セット
            }
            isStep = true;
        }
        else
        {
            // currentVelocity を targetVelocity へ加速で近づける
            currentVelocity = Vector3.MoveTowards(
                currentVelocity,
                targetVelocity,
                 stepAcceleration * Time.deltaTime
            );

            // 移動
            transform.position += currentVelocity * Time.deltaTime;

            // もしほぼ目標速度に到達したらダッシュ終了
            if (Vector3.Distance(currentVelocity, targetVelocity) < 0.1)
            {
                // ここで止めたいなら targetVelocity = Vector3.zero;
                // currentVelocity = Vector3.zero; とか入れてもOK

                isStep = false;
            }
        }
    }

    protected override void Jump()
    {
        base.Jump();
        isJumping = true;
        jumpTimeCounter += Time.deltaTime;
        if (jumpTimeCounter <= jumpLimitTime)
        {
            targetVelocity = transform.up * moveSpeed; // 上方向に目標速度セット
            isJumping = true;
            // currentVelocity を targetVelocity へ加速で近づける
            currentVelocity = Vector3.MoveTowards(
                currentVelocity,
                targetVelocity,
                 acceleration * Time.deltaTime
            );

            // 移動
            transform.position += currentVelocity * Time.deltaTime;
        }
        else
        {
            isJumping = false;
            jumpTimeCounter = 0.0f;
        }
    }

    protected override void Fall()
    {
        base.Fall();
        isFalling = true;
        fallTimeCounter += Time.deltaTime;
        if (fallTimeCounter <= jumpLimitTime)
        {
            targetVelocity = -transform.up * jumpPower; // 上方向に目標速度セット
            isJumping = true;
            // currentVelocity を targetVelocity へ加速で近づける
            currentVelocity = Vector3.MoveTowards(
                currentVelocity,
                targetVelocity,
                 acceleration * Time.deltaTime
            );

            // 移動
            transform.position += currentVelocity * Time.deltaTime;
        }
        else
        {
            isFalling = false;
            fallTimeCounter = 0.0f;
        }
    }

    protected override void Avoidance()
    {
        base.Avoidance();
        isAvoidance = true;
        avoidanceTimeCounter += Time.deltaTime;
        if (avoidanceTimeCounter <= avoidanceLimitTime)
        {
            targetVelocity = -transform.forward * avoidanceForce; // 上方向に目標速度セット
            isJumping = true;
            // currentVelocity を targetVelocity へ加速で近づける
            currentVelocity = Vector3.MoveTowards(
                currentVelocity,
                targetVelocity,
                 acceleration * Time.deltaTime
            );

            // 移動
            transform.position += currentVelocity * Time.deltaTime;
        }
        else
        {
            isAvoidance = false;
            avoidanceTimeCounter = 0.0f;
        }
    }

    protected override void ChasePlayer()
    {
        base.ChasePlayer();
        if (player == null) return;

        // プレイヤーへの方向ベクトル
        Vector3 direction = (player.position - transform.position).normalized;

        //プレイヤーの方向へ移動
        transform.position += direction * moveSpeed * Time.deltaTime;
    }

    void RotationBody()
    {
        if (player == null) return;

        // プレイヤーへの方向ベクトル
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        // 回転処理
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
    }

    void SerchState()
    {
        switch (state)
        {
            case CharacterState.Start:
                Debug.Log("SerchState Start");
                if (!isWaiting)
                {
                    waitTimer = 3.0f;
                    isWaiting = true;
                }
                else
                {
                    if (waitTimer < 0)
                    {
                        state = CharacterState.Idle;
                        isWaiting = false;
                    }
                }
                break;
            case CharacterState.Idle:
                Debug.Log("SerchState Idle");
                //if (Serch(serchRange))
                state = CharacterState.Chase;
                //else
                //    state = CharacterState.Patrol;
                break;
            //case CharacterState.Patrol:
            //    Debug.Log("state patrol");
            //    if (Serch(serchRange))
            //    {
            //        state = CharacterState.Chase;
            //    }
            //    else
            //    {
            //        //Patrol();
            //    }
            //    break;
            case CharacterState.Chase:
                Debug.Log("SerchState Chase");
                RotationBody();
                if (Serch(fireRange))
                {
                    if (findTarget)
                    {
                        Debug.Log("Attack");
                        state = CharacterState.Attack;
                    }
                    else
                    {
                        Debug.Log("SideMove");
                        state = CharacterState.ThickNextMove;
                    }
                }
                else
                {
                    Debug.Log("Chase");
                    ChasePlayer();

                }
                break;
            case CharacterState.Attack:
                Debug.Log("SerchState Attack");
                if (Time.time >= lastFire + fireCooldown)
                {
                    RotationBody();
                    Fire();
                    Debug.Log("FIre!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    lastFire = Time.time;
                    state = CharacterState.Cooldown;
                }
                else
                {
                    int randomMove = Random.Range(0, 4);
                    if (randomMove == 0)
                    {
                        state = CharacterState.Step;
                    }
                    else if (randomMove == 1)
                    {
                        state = CharacterState.Jumping;
                    }
                    else if (randomMove == 2)
                    {
                        state = CharacterState.Falling;
                    }
                    else if (randomMove == 3)
                    {
                        state = CharacterState.Avoidance;
                    }
                }
                break;

            case CharacterState.Cooldown:
                Debug.Log("SerchState Cooldown");
                if (Time.time >= lastFire + fireCooldown)
                {
                    if (Serch(fireRange)) state = CharacterState.Attack;
                }
                else
                {
                    state = CharacterState.Step;
                }
                break;
            case CharacterState.Step:
                Debug.Log("SerchState Step");
                Step();
                RotationBody();
                enterToStep = true;
                if (!isStep)
                {


                    state = CharacterState.Idle;

                }
                break;
            case CharacterState.Falling:
                Debug.Log("SerchState Falling");
                Fall();
                RotationBody();
                enterTojumoFall = true;
                if (!isFalling)
                {
                    state = CharacterState.Idle;
                }
                break;
            case CharacterState.Jumping:
                Debug.Log("SerchState Jumping");
                Jump();
                RotationBody();
                enterTojumoFall = true;
                if (!isJumping)
                {
                    state = CharacterState.Idle;
                }
                break;
            case CharacterState.Avoidance:
                Debug.Log("SerchState Avoidance");
                Avoidance();
                RotationBody();
                if (!isAvoidance)
                {
                    state = CharacterState.Idle;
                }
                break;
            case CharacterState.Guard:
                Debug.Log("SerchState Guard");
                if (!isWaiting)
                {
                    waitTimer = 3.0f;
                    isWaiting = true;
                }
                else
                {
                    if(waitTimer < 0)
                    {
                        state = CharacterState.Idle;
                        isWaiting = false;
                    }
                }
                    break;
            case CharacterState.ThickNextMove:
                int random = Random.Range(0, 4);
                if (random == 0)
                {
                    state = CharacterState.Step;
                }
                else if (random == 1)
                {
                    state = CharacterState.Jumping;
                }
                else if (random == 2)
                {
                    state = CharacterState.Falling;
                }
                else if (random == 3)
                {
                    state = CharacterState.Avoidance;
                }
                break;

            case CharacterState.Dead:
                // 死亡処理
                break;
        }
    }
}
