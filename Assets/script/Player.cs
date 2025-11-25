using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;


    [SerializeField]private Rigidbody2D rb;
    [SerializeField]private Animator animator;
    [SerializeField]private  float movespeed;
    public Vector3 playerMove;



    void Awake() 
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
        {
            Instance = this;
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
    }
    private void FixedUpdate()
    {
        rb.velocity = new Vector2(playerMove.x * movespeed, playerMove.y * movespeed * Time.deltaTime).normalized;
    }
}
