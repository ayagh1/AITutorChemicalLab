using UnityEngine;

public class FacePlayer : MonoBehaviour
{
    public Transform player;
    public float followSpeed = 2f;
    public float stopDistance = 2f;
    public float rotationSpeed = 5f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null) return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0;
        float distance = direction.magnitude;

        if (distance > stopDistance)
        {
            // Move using transform directly but keep Y fixed
            Vector3 newPos = transform.position + direction.normalized * followSpeed * Time.deltaTime;
            newPos.y = transform.position.y; // lock Y so he doesn't float
            transform.position = newPos;
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation,
                                 targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}