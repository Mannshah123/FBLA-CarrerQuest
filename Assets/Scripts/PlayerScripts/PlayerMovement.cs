using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class PlayerMovement : MonoBehaviour
{
    public LayerMask solidObjectsLayer;
    public float moveSpeed;
    private bool isMoving;
    private Vector2 input;

    private Animator animator;

    private void Awake()
    {
        // animator = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!isMoving)
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");

            if(input.x!=0 && input.y !=0)
            {
                input.y = 0;
            }

            if(input != Vector2.zero)
            {
                // animator.SetFloat("moveX", input.x);
                // animator.SetFloat("moveY", input.y);
                var targetPos = transform.position;
                targetPos.x += input.x;
                targetPos.y += input.y;
                
                if(isWalkable(targetPos))
                {
                StartCoroutine(Move(targetPos));
                }
            }
        }
        // animator.SetBool("isMoving", isMoving);
    }

    IEnumerator Move(Vector3 targetPos)
    {
       isMoving = true;
        while((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

       transform.position = targetPos;

       isMoving = false;
    }

    private bool isWalkable(Vector3 targetPos)
    {
        if(Physics2D.OverlapCircle(targetPos,0.2f,solidObjectsLayer) != null)
        {
            return false;
        }
        return true;
    }


    private bool checkSurroundingUp(Vector3 targetPos)
    {
        if(Input.GetKeyDown(KeyCode.W))
        {
            Vector3 upPos = targetPos + Vector3.up;
            if(Physics2D.OverlapCircle(upPos,0.2f,solidObjectsLayer) != null)
            {
                return false;
            }
        }
        return true;
    }
    private bool CheckSurroundingDown(Vector3 targetPos)
    {
        if(Input.GetKeyDown(KeyCode.S))
        {
            Vector3 downPos = targetPos + Vector3.down;
            if(Physics2D.OverlapCircle(downPos,0.2f,solidObjectsLayer) != null)
            {
                return false;
            }
        }
        return true;
    }
    private bool CheckSurroundingLeft(Vector3 targetPos)
    {
        if(Input.GetKeyDown(KeyCode.A))
        {
            Vector3 leftPos = targetPos + Vector3.left;
            if(Physics2D.OverlapCircle(leftPos,0.2f,solidObjectsLayer) != null)
            {
                return false;
            }
        }
        return true;
    }
    private bool CheckSurroundingRight(Vector3 targetPos)
    {
        if(Input.GetKeyDown(KeyCode.D))
        {
            Vector3 rightPos = targetPos + Vector3.right;
            if(Physics2D.OverlapCircle(rightPos,0.2f,solidObjectsLayer) != null)
            {
                return false;
            }
        }
        return true;
    }
}
