using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseCharacter : MonoBehaviour
{

    public enum CharacterState
    {
        Start,
        Idle,
        Moving,
        Jumping,
        Falling,
        Dashing,
        Attacking,
        Dead,
        Serch,
        Find,
        Attack,
        Avoidance,
        Approach,
        SideMove,
        Patrol,
        Chase,
        Cooldown,
        Step,
        Guard,
        ThickNextMove

    }

    [Header("ステータス")]
    public int defense = 10;
    public float health = 100;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Transform head;
    public float bulletForce = 20f;
    public float serchRange = 30f;

    public float fireRange = 15f;
    public float fireCooldown = 2f;

    public float rotationSpeed = 10;
    public float moveSpeed = 10.0f;

    public float stepSpeed = 3.0f;
    public float stepCooldown = 2.0f;
    public float stepAcceleration = 5.0f;
    public bool isStep = false;

    public float fallLimitTime = 0.5f;
    public float fallTimeCounter = 0.0f;
    public float fallPower = 50.0f;
    public bool isFalling = false;

    public float jumpLimitTime = 0.5f;
    public float jumpTimeCounter = 0.0f;
    public float jumpPower = 50.0f;
    public bool isJumping = false;

    public float avoidanceLimitTime = 2.0f;
    public float avoidanceTimeCounter = 0.0f;
    public float avoidanceForce = 10.0f;
    public bool isAvoidance = false;

    public float acceleration = 10.0f;


    protected Vector3 currentVelocity = Vector3.zero;
    protected Vector3 targetVelocity = Vector3.zero;
    // Start is called before the first frame update
    virtual protected void Start()
    {
        
    }

    /// <summary>
    /// ダメージ処理。防御力を差し引いてHP減少。
    /// </summary>
    public virtual void TakeDamage(int damage)
    {
        int actualDamage = Mathf.Max(damage - defense, 1);
        health -= actualDamage;

        Debug.Log($"{gameObject.name} が {actualDamage} ダメージを受けた（残りHP: {health}）");

        if (health <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// 死亡処理（必要ならオーバーライド）
    /// </summary>
    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} は倒された！");
        Destroy(gameObject);
    }

    protected virtual void Move()
    {
    }

    protected virtual void Fire()
    {
    }

    virtual protected void CameraRotation()
    {
    }

    virtual protected bool Serch(float range)
    {
        return false;
    }

    virtual protected bool Headmove()
    {
        return false;
    }

    virtual protected void ChasePlayer()
    {
    }
    
    virtual protected void Step()
    {
    }

    virtual protected void Jump()
    {
    }

    virtual protected void Fall()
    {
    }

    virtual protected void Avoidance()
    {
    }

}
