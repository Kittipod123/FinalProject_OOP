using UnityEditor;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public abstract class Enemy: MonoBehaviour  
{
    public static Player Instance;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject destroyEffect;
    private Vector3 direction;
    public bool IsAlive;
    public abstract float movespeed { get; set; }
    public abstract float Damage { get; set; }
    public abstract float Health { get; set; }
    public abstract float Scorce { get; set; }

    
    void FixedUpdate()
    {
        if (Player.Instance.gameObject.activeSelf == true)
        {
            if (Player.Instance.transform.position.x > transform.position.x)
            {
                spriteRenderer.flipX = true;
            }
            else
            {
                spriteRenderer.flipY = true;
            }
            direction = (Player.Instance.transform.position - transform.position).normalized;
            rb.velocity = new Vector2(direction.x * movespeed, direction.y * movespeed);

        }
        else
        {
            rb.velocity = Vector2.zero;
        }
        Dead();

    }
    public virtual void Dead()
    {
        if (Health <= 0)
        {
            IsAlive = false;
            if (IsAlive == false)
            {
                Player.Instance.score += Scorce;
                TextScorce.Instance.AddPoint();
                Destroy(gameObject);
                Instantiate(destroyEffect, transform.position, transform.rotation);

            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            IsAlive = false
                ; if (IsAlive == false)
            {
                Player.Instance.score += Scorce;
                TextScorce.Instance.AddPoint();
            }
            Player.Instance.TakeDamage(Damage);
            Destroy(gameObject);
            Instantiate(destroyEffect,transform.position,transform.rotation);

        }
    }


}
