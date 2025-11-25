using UnityEngine;

public class Ghost : Enemy
{
    [SerializeField] float damage = 10.0f;
    public override float Damage { get => damage; set => damage = value; }
    [SerializeField] float moveSpeed = 3.5f;

    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }

}
