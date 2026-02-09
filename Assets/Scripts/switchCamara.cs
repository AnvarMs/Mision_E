using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class switchCamara : MonoBehaviour
{

    [Header("__Camera to Assing")]
    public GameObject TPPCinimishin;
    public GameObject TPPCanvas;
    public GameObject TPPBody;

    public GameObject ScopCinimishien;
    public GameObject ScopCanvas;
    public GameObject ScopGun;

    [Header("__Aiming animation")]
    public Animator animator;
    // Update is called once per frame
    void Update()
    {
        if (!GameManager.isPlayerAlive) return;
        if(Input.GetButton("Fire2")&& Input.GetButton("Sprint") && !Rifil.setReloading && Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)&&!Rifil.setReloading)
        {
            animator.SetBool("Idle", false);
            animator.SetBool("IdleAime", true);
            animator.SetBool("AimWalk", true);
            animator.SetBool("Walk", true);

            TPPCinimishin.SetActive(false);
            TPPCanvas.SetActive(false);
            TPPBody.SetActive(false);
            ScopCanvas.SetActive(true);
            ScopCinimishien.SetActive(true);
            ScopGun.SetActive(true);
        }else if (Input.GetButton("Fire2"))
        {
            animator.SetBool("Idle", false);
            animator.SetBool("IdleAime", true);
            animator.SetBool("AimWalk", false);
            animator.SetBool("Walk", false);


            TPPCinimishin.SetActive(false);
            TPPCanvas.SetActive(false);
            TPPBody.SetActive(false);
            ScopCanvas.SetActive(true);
            ScopCinimishien.SetActive(true);
            ScopGun.SetActive(true);

        }
        else
        {
           animator.SetBool("Idle", true);
            animator.SetBool("IdleAime", false);
            animator.SetBool("AimWalk", false);


            TPPCinimishin.SetActive(true);
            TPPCanvas.SetActive(true);
            TPPBody.SetActive(true);
            ScopCanvas.SetActive(false);
            ScopCinimishien.SetActive(false);
            ScopGun.SetActive(false);
        }
    }
}
