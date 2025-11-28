using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Splines;

public class Player : MonoBehaviour
{
    public static Player Instance;


    [SerializeField]private Rigidbody2D rb;
    [SerializeField]private Animator animator;
    private  int movespeed =3 ;
    float playerMaxHealth = 100.0f;
    float playerHealth = 100.0f;
    float playerRange = 5f;
    float damage = 35.0f;
    public Vector3 playerMove;
    public float score;
    public GameObject attackPoint;
    public float raduis;
    public LayerMask enimes;

    public  float PlayerMaxHealth { get => playerMaxHealth; set => playerMaxHealth = value; }
    public  float PlayerHealth { get => playerHealth; set => playerHealth = value; }




    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
        {
            Instance = this;
        }
    }
    

    
    


    void Start()
    {
       playerHealth = playerMaxHealth;
    }

    public void TakeDamage(float Damage)
    {
        playerHealth -= Damage;
        if (playerHealth <= 0)
        {
            gameObject.SetActive(false);
            GameManager.instance.GameOverr();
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
        Collider2D[] enemy = Physics2D.OverlapCircleAll(attackPoint.transform.position, playerRange, enimes);

        foreach (Collider2D enemyGameObject in enemy)
        {
            Enemy X = enemyGameObject.GetComponentInParent<Enemy>();
            if (X != null)
            {
                X.Health -= damage;
                Debug.Log("Enemy HP: " + X.Health);

            }
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.transform.position, raduis);
    }
   
}
