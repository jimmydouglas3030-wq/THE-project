using UnityEngine;

public class Boom : MonoBehaviour
{
    private Animator animator;


    void start()
    {
        animator =GetComponent<Animator>();
        Destroy(gameObject, animator.GetCurrentAnimatorStateInfo(0).length);
    }
}
