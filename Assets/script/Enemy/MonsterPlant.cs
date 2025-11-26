using UnityEngine;

public class MonsterPlant : Enemy
{
    float damage = 12.0f;
    public override float Damage { get => damage; set => damage = value; }


    float moveSpeed = 4.2f;
    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }


    float health = 100.20f;
    public override float Health { get => health; set => health = value; }

    float scorce = 6f;
    public override float Scorce { get => scorce; set => scorce = value; }

    
}

