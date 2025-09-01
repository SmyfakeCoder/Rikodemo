using System.Collections;
using System.Collections.Generic;
using DefaultNamespace.PackageSystem;
using UnityEngine;
using UnityEngine.AI;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5;
    private bool canCombo = false;
    private Animator animator;

    private int comboIndex = 0;
    private float comboTimer = 0f;

    public Transform target;
    private NavMeshAgent nav;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        nav = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        
        if (Input.GetKeyDown(KeyCode.B))
        {
            PackagePanel.Instance.ShowMe();
        }

        if (Input.GetKey(KeyCode.K))
        {
            nav.destination = target.position;
            if (nav.hasPath)
            {
                Vector3 dir = (nav.steeringTarget - transform.position).normalized;
                Vector3 localDir = transform.InverseTransformDirection(dir);
                
                animator.SetFloat("HorizontalSpeed", localDir.x);
                animator.SetFloat("VerticalSpeed", localDir.z);
                animator.SetBool("isRunning", true);
                
                transform.rotation = Quaternion.LookRotation(dir);
            }
        }
    }
    void Move()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack")) 
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isRunning", false);
            return; // 攻击中直接跳出，不执行移动逻辑
        }
        
        Vector3 currentDirection = new Vector3(Input.GetAxis("Horizontal"), 0 ,Input.GetAxis("Vertical"));
        animator.SetFloat("HorizontalSpeed", currentDirection.x);
        animator.SetFloat("VerticalSpeed", currentDirection.z);
        if ( currentDirection != Vector3.zero )
        {
            Vector3 moveDirection = new Vector3(Camera.main.transform.forward.x, 0, Camera.main.transform.forward.z);
            if (Input.GetKey(KeyCode.W))
            {
                transform.rotation = Quaternion.Lerp(transform.rotation,Quaternion.LookRotation(moveDirection),Time.deltaTime * 10);
            }
            else
            {
                transform.rotation = Quaternion.Lerp(transform.rotation,Quaternion.LookRotation(moveDirection),Time.deltaTime * 10);
            }
            
            if (Input.GetKey(KeyCode.LeftShift))
            {
                animator.SetBool("isRunning", true);
                // transform.Translate(currentDirection * moveSpeed * 2 * Time.deltaTime, Space.Self);
            }
            else
            {
                animator.SetBool("isRunning", false);
                animator.SetBool("isWalking", true);
                // transform.Translate(currentDirection * moveSpeed  * Time.deltaTime, Space.Self);
            }
        }
        else
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isRunning", false);
        }
    }


}
