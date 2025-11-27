using UnityEngine;
using UnityEngine.Splines;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Ghost : Enemy
{

    float damage = 5.0f;
    public override float Damage { get => damage; set => damage = value; }


    float moveSpeed = 3.5f;
    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }


    float health = 35f;
    public override float Health { get => health; set => health = value; }

    float scorce = 2f;
    public override float Scorce { get => scorce; set => scorce = value; }
   

}
