using UnityEngine;

public class WaterMonster : Enemy
{
    float damage = 8.0f;
    public override float Damage { get => damage; set => damage = value; }


    float moveSpeed = 5.5f;
    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }


    float health = 85f;
    public override float Health { get => health; set => health = value; }

    float scorce = 4f;
    public override float Scorce { get => scorce; set => scorce = value; }

   


}
