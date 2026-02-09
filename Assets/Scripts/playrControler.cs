using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playrControler : MonoBehaviour
{

    [Header("__Player Movement")]
    [Range(0f,5f)]
    public float playerSpeed = 1.1f;
    [Range(2f, 10f)]
    public float playerSprint = 3f;

    // [Header("player Helth things")]

    [Header("__Transform on camara")]
    public Transform playerCamera;

 
    [Header("__Player Animator And Gravity")]
    public CharacterController cC;
    public float gravity = -9.81f;
    public Animator animator;
   
   

    [Header("__Player jumbing and velocity")]
    [Range(0f, 5f)]
    public float jumpRange = 1.0f;
    Vector3 velocity;
    [Range(0f, 5f)]
    public float teurnCalmTime = 0.1f;
    float teurnCalmVelosity;
    public Transform surfaseCheck;
    bool onSurfase;
    [Range(0f, 1f)]
    public float surfaseDistens = 0.4f;
    public LayerMask SurfaceMask;
    bool isJumping=false;
    Rifil rifil;
    public float blendSpeed;
    float blendAnime;

    // Start is called before the first frame update
    void Start()
    {
        rifil = GetComponentInChildren<Rifil>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {

        onSurfase = Physics.CheckSphere(surfaseCheck.position, surfaseDistens, SurfaceMask);
        
        if (onSurfase && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        if (isJumping && blendAnime < 1)
        {
            blendAnime += Mathf.Abs( Mathf.Lerp(blendAnime, 1.0f, blendSpeed * Time.deltaTime));

            animator.SetFloat("walkJump", blendAnime);
        }
        else if (!isJumping  && blendAnime > 0)
        {
            blendAnime -= Mathf.Lerp(blendAnime, 1.0f, blendSpeed * Time.deltaTime);

            animator.SetFloat("walkJump", blendAnime);
        }

        //gravit\\
        velocity.y += gravity * Time.deltaTime;
        cC.Move(velocity*Time.deltaTime);
        if (GameManager.isPlayerAlive)
        {
            playerMove();
            jump();
            sprintMove();
            aimRotation();
        }
        else
        {
            if(Input.GetKeyDown(KeyCode.Escape)&&!GameManager.isPlayerAlive)
            {
                SceneManager.LoadScene("MenuScene");
                Cursor.lockState = CursorLockMode.Confined;
            }
        }


    }


    // player move function;
    void playerMove()
    {
        float horizontal_axiss = Input.GetAxisRaw("Horizontal");
        float verticl_axiss = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal_axiss, 0f, verticl_axiss).normalized;
        animator.SetBool("Idle", false);
        if(direction.magnitude > 0.1f&&!Rifil.setReloading)
        {
           
            
            if (!rifil.isShooting)
            {
                animator.SetBool("Walk", true);
               

            }
            else
            {
                animator.SetBool("Walk", false);
                animator.SetBool("AimWalk", true);
                animator.SetBool("Fire", false);
            }
            animator.SetBool("Running", false);
            
            animator.SetTrigger("Jump");
            //animator.SetBool("AimWalk",false);
            animator.SetBool("IdleAime", false);

            // Here controling the player rotation for moving

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + playerCamera.eulerAngles.y;

            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y,targetAngle, ref teurnCalmVelosity, teurnCalmTime);

            transform.rotation = Quaternion.Euler(0f,angle, 0f);

            Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
         
            cC.Move(moveDirection * playerSpeed * Time.deltaTime);

            



        }
        else
        {
            
            animator.SetBool("Idle", true);
           // animator.SetTrigger("Jump");
            animator.SetBool("Walk", false);
            animator.SetBool("Running", false);
            animator.SetBool("AimWalk", false);
        }
    }



    //Jump function, when player inpuit will get
    void jump()
    {
        

        if (Input.GetButtonDown("Jump")&& onSurfase&&!Input.GetKey(KeyCode.LeftShift)&&!isJumping)
        {
            isJumping = true;
            StartCoroutine(isJumping_false());
            
            //animator.SetBool("Walk", false);
            animator.SetBool("Idle", false);
          
            animator.SetTrigger("Jump");



            velocity.y = Mathf.Sqrt(jumpRange * -2 * gravity);


            



        }
        else
        {
           
            animator.ResetTrigger("Jump");
           
        }
      
    }
    IEnumerator isJumping_false()
    {
        yield return new WaitForSeconds(1.3f);
    
    
        isJumping = false;
    }

    void sprintMove()
    {
        if (Input.GetButton("Sprint") && onSurfase && (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A)|| Input.GetKey(KeyCode.D))) 
        {
            float horizontal_axiss = Input.GetAxisRaw("Horizontal");
            float verticl_axiss = Input.GetAxisRaw("Vertical");

            Vector3 direction = new Vector3(horizontal_axiss, 0f, verticl_axiss).normalized;

            if (direction.magnitude > 0.1f)
            {
                animator.SetBool("Running", true);
                animator.SetBool("Idle",false);
                animator.SetBool("Walk", false);
                animator.SetBool("IdleAime", false);

                float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + playerCamera.eulerAngles.y;

                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref teurnCalmVelosity, teurnCalmTime);

                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

                cC.Move(moveDirection * playerSprint * Time.deltaTime);

               
            }
            else
            {
                animator.SetBool("Idle", false);
                animator.SetBool("Walk", false);
            }

        }
       
    }
    public void aimRotation()
    {
        float horizontal_axiss = Input.GetAxisRaw("Horizontal");
        float verticl_axiss = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal_axiss, 0f, verticl_axiss).normalized;
        if (Input.GetButton("Fire1") || Input.GetButton("Fire2"))
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + playerCamera.eulerAngles.y;

            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref teurnCalmVelosity, teurnCalmTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
        }
    }


   /* private void OnCollisionEnter(Collision collision)
    {



        if (collision.gameObject.tag == "Enmy");
        {

            Destroy(collision.gameObject);

        }



    }*/

}
