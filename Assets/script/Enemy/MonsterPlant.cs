using UnityEngine;

public class MonsterPlant : Enemy
{
    [SerializeField] float moveSpeed = 6.6f;
    [SerializeField] float damage = 2f;

    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }
    public override float Damage { get => damage; set => damage = value; }
}

