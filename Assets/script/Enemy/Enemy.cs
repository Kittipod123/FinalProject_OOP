using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public abstract class Enemy: MonoBehaviour
{

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject destroyEffect;
    private Vector3 direction;
    public abstract float movespeed { get; set; }
    void FixedUpdate()
    {
        if(Player.Instance.transform.position.x > transform.position.x)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipY = true;
        }
        direction = (Player.Instance.transform.position - transform.position).normalized;
        rb.velocity = new Vector2 (direction.x, direction.y);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            Instantiate(destroyEffect,transform.position,transform.rotation);
           

        }
    }
}
