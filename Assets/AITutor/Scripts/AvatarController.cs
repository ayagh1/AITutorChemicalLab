using System.Collections;
using UnityEngine;

public class AvatarController : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform playerTransform;

    [Header("Settings")]
    public float walkSpeed = 1.2f;

    private bool _isTalking = false;
    private bool _isMoving = false;
    private Vector3 _startPos;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        _startPos = transform.position;
        StartCoroutine(IdleBehaviour());
    }

    void Update()
    {
        // Always face player
        if (playerTransform != null && !_isMoving)
        {
            Vector3 dir = playerTransform.position - transform.position;
            dir.y = 0;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir),
                    2f * Time.deltaTime);
        }
    }

    public void OnStartSpeaking()
    {
        _isTalking = true;
        animator.SetBool("isTalking", true);
        Debug.Log("[Avatar] Talking started");
    }

    public void OnStopSpeaking()
    {
        _isTalking = false;
        animator.SetBool("isTalking", false);
        Debug.Log("[Avatar] Talking stopped");
    }

    public void DoPointing()
    {
        animator.SetTrigger("doPoint");
        Debug.Log("[Avatar] Pointing");
    }

    public void DoNod()
    {
        animator.SetTrigger("doNod");
        Debug.Log("[Avatar] Nodding");
    }

    public void DoWarning()
    {
        animator.SetTrigger("doWarn");
        Debug.Log("[Avatar] Warning");
    }

    public void WalkToPlayer()
    {
        if (playerTransform != null)
            StartCoroutine(WalkTo(playerTransform.position));
    }

    public void WalkToPosition(Vector3 target)
    {
        StartCoroutine(WalkTo(target));
    }

    IEnumerator WalkTo(Vector3 target)
    {
        _isMoving = true;
        animator.SetBool("isWalking", true);

        Vector3 direction = (target - transform.position).normalized;
        Vector3 destination = target - direction * 1.5f;
        destination.y = transform.position.y;

        while (Vector3.Distance(transform.position, destination) > 0.15f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, destination,
                walkSpeed * Time.deltaTime);
            yield return null;
        }

        animator.SetBool("isWalking", false);
        _isMoving = false;
    }

    IEnumerator IdleBehaviour()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(8f, 15f));

            if (!_isTalking && !_isMoving
                && playerTransform != null)
            {
                Vector3 dir =
                    playerTransform.position - transform.position;
                dir.y = 0;
                if (dir != Vector3.zero)
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(dir),
                        0.5f);
            }
        }
    }
}