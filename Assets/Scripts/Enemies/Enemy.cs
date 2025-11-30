using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected float HP;
    protected float AttackSpeed;
    protected float MoveSpeed;
    protected float Strength;
    protected float Armor;
    protected float MagicResistance;
    protected bool element1;
    protected bool element2;
    protected bool element3;

    public virtual void Attack()
    {

    }

    public void Death()
    {

    }
}
