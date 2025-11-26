using JetBrains.Annotations;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;


    [SerializeField]private Rigidbody2D rb;
    [SerializeField]private Animator animator;
    private  int movespeed =3 ;
    public Vector3 playerMove;
    public float score;
    public GameObject attackPoint;
    public float raduis;
    public LayerMask enimes;

  
    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
        {
            Instance = this;
        }
    }
    float playerMaxHealth = 100f;
    float playerHealth = 100f;

    public  float PlayerMaxHealth { get => playerMaxHealth; set => playerMaxHealth = value; }
    public float PlayerHealth { get => playerHealth; set => playerHealth = value; }
    


    void Start()
    {
        PlayerHealth = PlayerMaxHealth;
    }

    public void TakeDamage(float Damage)
    {
        PlayerHealth -= Damage;
        if (PlayerHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        float inputx = Input.GetAxisRaw("Horizontal"); //input X-Yเพราะเป็นแกนXกับYของการเคลื่อนที่
        float inputy = Input.GetAxisRaw("Vertical"); //เป็นflaotเพราะเนื่องจากตอนกดเดินUnityจะค่อยๆนับเช่น0.1ทำให้ต้องใช้float
        playerMove = new Vector2(inputx, inputy).normalized*movespeed;


        animator.SetFloat("MoveX", inputx);
        animator.SetFloat("MoveY", inputy);


        if(playerMove == Vector3.zero)
        {
            animator.SetBool("Move", false);
        }
        else
        {
            animator.SetBool("Move", true);

        }

        if (Input.GetMouseButtonDown(0))
        {
            animator.SetBool("IsAttack",true);
        }
        
    }
    private void endAttack()
    {
        animator.SetBool("IsAttack", false);
    }
    private void FixedUpdate()
    {
        rb.velocity = new Vector2(playerMove.x * movespeed, playerMove.y * movespeed );
    }

    public void Attack()
    {
        Collider2D[] enemy = Physics2D.OverlapCircleAll(attackPoint.transform.position, enimes);

        foreach (Collider2D enemyGameObject in enemy)
        {
            Debug.Log("Hit enemy");
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.transform.position, raduis);
    }
}
