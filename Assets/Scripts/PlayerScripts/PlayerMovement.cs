using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class PlayerMovement : MonoBehaviour
{
   public LayerMask solidObjectsLayer;
    public LayerMask boxLayer;
    public float moveSpeed;
    public float reducedMoveSpeed; // New variable for reduced speed when near a box
    private bool isMoving;
    private Vector2 input;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        // Initialization logic if needed
    }

    void Update()
    {
        if (!isMoving)
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");

            // Prevent diagonal movement
            if (input.x != 0 && input.y != 0)
            {
                input.y = 0;
            }

            if (input != Vector2.zero)
            {
                Vector3 targetPos = transform.position + new Vector3(input.x, input.y);
                animator.SetFloat("moveX", input.x);
                animator.SetFloat("moveY", input.y);

                // Check if there is a box next to the player
                if (IsBoxNextToPlayer(input))
                {
                    moveSpeed = reducedMoveSpeed; // Reduce speed if a box is next to the player
                }
                else
                {
                    moveSpeed = 5f; // Reset to default speed
                }

                // Check surroundings and move if valid
                if ((input.y > 0 && checkSurroundingUp(transform.position)) ||
                    (input.y < 0 && CheckSurroundingDown(transform.position)) ||
                    (input.x < 0 && CheckSurroundingLeft(transform.position)) ||
                    (input.x > 0 && CheckSurroundingRight(transform.position)))
                {
                    StartCoroutine(MoveToPosition(targetPos));
                }
            }
        }
        animator.SetBool("isMoving", isMoving);
    }

    private IEnumerator MoveToPosition(Vector3 targetPos)
    {
        isMoving = true;

        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
    }

    private IEnumerator MoveBoxToPosition(Transform box, Vector3 targetPos)
    {
        while ((targetPos - box.position).sqrMagnitude > Mathf.Epsilon)
        {
            box.position = Vector3.MoveTowards(box.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        box.position = targetPos;
    }

    private bool isWalkable(Vector3 targetPos)
    {
        if (Physics2D.OverlapCircle(targetPos, 0.2f, solidObjectsLayer) != null)
        {
            return false;
        }
        return true;
    }

    private bool checkSurroundingUp(Vector3 targetPos)
    {
        Vector3 upPos = targetPos + Vector3.up;
        Collider2D boxCollider = Physics2D.OverlapCircle(upPos, 0.2f, boxLayer);

        if (boxCollider != null)
        {
            Vector3 boxTargetPos = upPos + Vector3.up;
            if (isWalkable(boxTargetPos))
            {
                StartCoroutine(MoveBoxToPosition(boxCollider.transform, boxTargetPos));
                return true;
            }
            return false;
        }

        if (Physics2D.OverlapCircle(upPos, 0.2f, solidObjectsLayer) != null)
        {
            return false;
        }

        return true;
    }

    private bool CheckSurroundingDown(Vector3 targetPos)
    {
        Vector3 downPos = targetPos + Vector3.down;
        Collider2D boxCollider = Physics2D.OverlapCircle(downPos, 0.2f, boxLayer);

        if (boxCollider != null)
        {
            Vector3 boxTargetPos = downPos + Vector3.down;
            if (isWalkable(boxTargetPos))
            {
                StartCoroutine(MoveBoxToPosition(boxCollider.transform, boxTargetPos));
                return true;
            }
            return false;
        }

        if (Physics2D.OverlapCircle(downPos, 0.2f, solidObjectsLayer) != null)
        {
            return false;
        }

        return true;
    }

    private bool CheckSurroundingLeft(Vector3 targetPos)
    {
        Vector3 leftPos = targetPos + Vector3.left;
        Collider2D boxCollider = Physics2D.OverlapCircle(leftPos, 0.2f, boxLayer);

        if (boxCollider != null)
        {
            Vector3 boxTargetPos = leftPos + Vector3.left;
            if (isWalkable(boxTargetPos))
            {
                StartCoroutine(MoveBoxToPosition(boxCollider.transform, boxTargetPos));
                return true;
            }
            return false;
        }

        if (Physics2D.OverlapCircle(leftPos, 0.2f, solidObjectsLayer) != null)
        {
            return false;
        }

        return true;
    }

    private bool CheckSurroundingRight(Vector3 targetPos)
    {
        Vector3 rightPos = targetPos + Vector3.right;
        Collider2D boxCollider = Physics2D.OverlapCircle(rightPos, 0.2f, boxLayer);

        if (boxCollider != null)
        {
            Vector3 boxTargetPos = rightPos + Vector3.right;
            if (isWalkable(boxTargetPos))
            {
                StartCoroutine(MoveBoxToPosition(boxCollider.transform, boxTargetPos));
                return true;
            }
            return false;
        }

        if (Physics2D.OverlapCircle(rightPos, 0.2f, solidObjectsLayer) != null)
        {
            return false;
        }

        return true;
    }

    private bool IsBoxNextToPlayer(Vector2 direction)
    {
        Vector3 checkPos = transform.position + new Vector3(direction.x, direction.y);
        return Physics2D.OverlapCircle(checkPos, 0.2f, boxLayer) != null;
    }
}
