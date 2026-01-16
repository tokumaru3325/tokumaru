using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public enum PState
    {
        Idle,
        Moving,
        Jumping,
        Falling,
        Dashing,
        Attacking,
        Dead,
        Ground,
        NoGround,
        walk,
        Hover,
        Down,
        shot,
        Damage,
        Guard
    }
    public enum PlayerOnGround {
        IsGround,
        IsNoGround
    }

    public PlayerOnGround playerOnGround = PlayerOnGround.IsGround;


    [SerializeField] CheckGround checkGround;

    public PState state = PState.Idle;
    public float health = 100;
    public float currentHealth = 0;
    public float moveSpeed = 5.0f;
    public float boost = 100.0f;
    public float currentBoost = 0;
    public float boostCooldown = 1.0f;

    public bool takeDamage = false;

    private PhotonView pv;
    // Start is called before the first frame update
    void Start()
    {
        currentHealth = health;
        currentBoost = boost;
        pv = GetComponent<PhotonView>();
    }

    // Update is called once per frame
    void Update()
    {
        if (checkGround.isGrounded)
        {
            playerOnGround = PlayerOnGround.IsGround;
        }
        else
        {
            playerOnGround = PlayerOnGround.IsNoGround;

        }
    }
    public void ChangeState()
    {
        switch (state)
        {
            case PState.Idle:
                break;
            case PState.Moving:
                break;
            case PState.Falling:
                break;
            case PState.Dead:
                break;
            default:
                break;
        }
    }

    [PunRPC]
    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        takeDamage = true;
        Debug.Log($"{gameObject.name} が {damage} ダメージを受けた（残りHP: {currentHealth}）");

        //if (health <= 0)
        //{
        //    Die();
        //}
    }

    public void RequestTakeDamage(int damage)
    {
        pv.RPC("TakeDamage", RpcTarget.All, damage);
    }
}
