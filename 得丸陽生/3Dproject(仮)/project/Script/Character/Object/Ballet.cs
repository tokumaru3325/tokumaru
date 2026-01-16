using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ballet : MonoBehaviour
{
    public int damage = 1;
    public float bulletForce = 0;
    public GameObject shooter;
    public float cooldown = 5;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == shooter) return;

        if (other.CompareTag("Enemy"))
        {
            BaseCharacter basechara = other.GetComponent<BaseCharacter>();
            if (basechara)
            {
                basechara.TakeDamage(damage);
            }

        }
        else
        {
            PlayerStats player = other.GetComponent<PlayerStats>();
            if (player)
            {
                player.RequestTakeDamage(damage);
            }
        }
        Destroy(gameObject); // 弾を消す
    }
}
