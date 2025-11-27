using Unity.VisualScripting;
using UnityEngine;

public class MonsterPlant : Enemy
{
    [SerializeField] bool Hasheal;
    float damage = 12.0f;
    public override float Damage { get => damage; set => damage = value; }


    float moveSpeed = 4.2f;
    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }


    float health = 150f;
    public override float Health { get => health; set => health = value; }

    float scorce = 6f;
    public override float Scorce { get => scorce; set => scorce = value; }

     public override void Dead()
    {
        if (Hasheal)
        { 
            if (Health <=0)
            {
                Player.Instance.PlayerHealth += 5f;
                base.Dead();
            }
       
        }
    }
   
}

