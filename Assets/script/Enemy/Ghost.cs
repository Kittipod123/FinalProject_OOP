using UnityEngine;

public class Ghost : Enemy
{
    [SerializeField] float moveSpeed = 3.5f;

    public override float movespeed { get => moveSpeed; set => moveSpeed = value; }
}
