using UnityEngine;

public class Effect : MonoBehaviour
{
    [SerializeField]private Animator animator;

    // Update is called once per frame
    void Start()
    {
        Destroy(gameObject,animator.GetCurrentAnimatorStateInfo(0).length);
    }
}
