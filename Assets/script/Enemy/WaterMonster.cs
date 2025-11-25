using UnityEngine;

public class WaterMonster : Enemy
{
    [SerializeField] float moveSpeed = 1f;
    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }


    [SerializeField] float damage = 2f;
    public override float Damage { get => damage; set => damage = value; }



}
