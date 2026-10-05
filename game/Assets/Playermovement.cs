using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float move = Input.GetAxis("Horizontal");

        transform.Translate(move * speed * Time.deltaTime, 0, 0);

        animator.SetBool("IsRunning", move != 0);
    }
}