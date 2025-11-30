using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime : Enemy
{
    private void Start()
    {
        HP = 100;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            HP -= 10;
        }

        if (HP == 0)
        {
            Destroy(this.gameObject);
        }
    }

    public override void Attack()
    {

    }
}
