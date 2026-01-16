using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorFunction : MonoBehaviour
{

    public bool shotOk = false;

    public bool shootEnd = false;

    public bool damageEnd = false;

    public bool guardEnd = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if (shotOk)
        //{
        //    Debug.Log("おけ");
        //}

        //if (shootEnd)
        //{
        //    Debug.Log("ダメ");
        //}
    }

    public void ChangeShootReset()
    {
        shotOk = false;
        shootEnd = true;
    }

    public void ChangeShootOK()
    {
        shotOk = true;
    }

    public void ChangeDamageEnd()
    {
        damageEnd = true;
    }

    public void ChangeGuardEnd()
    {
        guardEnd = true;
    }
}
