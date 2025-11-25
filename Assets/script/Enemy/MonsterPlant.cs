using UnityEngine;

public class MonsterPlant : Enemy
{
    [SerializeField] float moveSpeed = 6.6f;

    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }
}
