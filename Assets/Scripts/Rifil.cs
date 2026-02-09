using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Rifil : MonoBehaviour
{
    [Header("Rifile Things")]
    public Camera Camera;
    public float giveDamageOF = 4.5f;
    public float ShootingRange = 100f;
    public float rifilFireCharge = 1f;
    public Animator animator;
    public playrControler playr;

    [Header("Rifile Animation and Shooting")]

     public  int maximumAmmunition = 20;
     public int mag = 15;
     public int presentAmunation;
     public float relodingTime = 1.3f;
     public float nextTimeToShoot = 1f;
     public static bool setReloading = false;
    public bool isShooting =false;
    
   
    [Header("Shooting Updates in UI")]
    public TMP_Text amoCount;
    public TMP_Text mageCount;
    public Slider helth;
    public TMP_Text helthPersetage;

    [Header("Rifile Effects")]
    public ParticleSystem muzilSparc;
    public GameObject bloodEfx;
    public GameObject Bullet;
    public float bulletSpeed;
    public GameObject BulletSpwon;
    public GameObject ImpoactEffect;
    public LayerMask surfaceLayerMask;
   
    //[Header("Sounds and UI")]


    private void Awake()
    {
        presentAmunation = maximumAmmunition;
    }

    // Update is called once per frame
    void Update()
    {

        CheckInput();


        amoCount.text = presentAmunation.ToString();
        mageCount.text = mag.ToString();
        
        
           
        
    }

    //checking the fire input for player animation
    public void CheckInput() 
    {
        if (setReloading)
        {
            return;
        }
        if (presentAmunation <= 0)
        {
            StartCoroutine(Reload());
            return;
        }
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToShoot && !Input.GetButton("Sprint"))
        {
            isShooting = true;
            animator.SetBool("Fire", true);
            animator.SetBool("Idle", false);
            nextTimeToShoot = Time.time + 1f / rifilFireCharge;
            
            Shoot();
            muzilSparc.Play();
        }
        else if (Input.GetButton("Fire1") && Time.time >= nextTimeToShoot  && !Input.GetButton("Sprint") && Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) )
        {
            isShooting= true;
            nextTimeToShoot = Time.time + 1f / rifilFireCharge;
            animator.SetBool("Idle", false);
            
            animator.SetBool("AimWalk", true);
            animator.SetBool("Walk", false);
            animator.SetBool("Realoding", false);
            Shoot();
            muzilSparc.Play();
        }
        else if (Input.GetButton("Fire2") && Time.time >= nextTimeToShoot && Input.GetButton("Fire1") && !Input.GetButton("Sprint"))
        {
            isShooting = true;
            nextTimeToShoot = Time.time + 1f / rifilFireCharge;
            animator.SetBool("Idle", false);
            animator.SetBool("IdleAime", true);
            animator.SetBool("FireWalk", true);
            animator.SetBool("Walk", true);
            animator.SetBool("Realoding", false);
            Shoot();
            muzilSparc.Play();
        }
        else if(!Input.GetButton("Fire1"))
        {
            isShooting = false;
           
            animator.SetBool("Fire", false);
            animator.SetBool("Idle", true);
            animator.SetBool("Realoding", false);
            animator.SetBool("FireWalk", false);
        }
       
        
    }

    // the inputs are true the shopot methode will call to drow ray cast
    
   public void Shoot()
    {
       
        //check for magezine
        if (mag == 0)
        {
            Debug.Log("Emty Amo");
            return;
            //show warning
        }
        presentAmunation--;
        if(presentAmunation <= 0)
        {
            mag--;
        }
        Ray ray = Camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit BullRay;
        Vector3 targetPoint;
        if(Physics.Raycast(ray,out BullRay))
        {
            targetPoint = BullRay.point;
        }
        else
        {
            targetPoint = ray.GetPoint(75);
        }
        Vector3 direactionWithoutSpred = targetPoint - BulletSpwon.transform.position;
        float x = Random.Range(0, 1);
        float y = Random.Range(0, 1);
        Vector3 directionwhithSpred= direactionWithoutSpred +new Vector3(x, y, 0);
        GameObject bulletGo =  Instantiate(Bullet, BulletSpwon.transform.position,Quaternion.identity);
        bulletGo.transform.forward = directionwhithSpred.normalized;
        bulletGo.GetComponent<Rigidbody>().AddForce(directionwhithSpred.normalized * bulletSpeed, ForceMode.Impulse);
        Destroy(bulletGo,5f);
        // Destroy(bulletGo ,5f);

        RaycastHit hitInfo;
        if(Physics.Raycast(Camera.transform.position, Camera.transform.forward, out hitInfo , ShootingRange)) {

            
            enimyHelth obj = hitInfo.transform.GetComponent<enimyHelth>();
            if (obj != null && obj.gameObject.tag == "Enemy")
            {

                // obj.hitEnimy(giveDamageOF);

                GameObject bloodGo = Instantiate(bloodEfx, hitInfo.point, Quaternion.LookRotation(hitInfo.normal));
                Destroy(bloodGo, 2.5f);
            }
            else if (!hitInfo.transform.tag.Equals("Triggers"))
            {

               
                    GameObject impactGo = Instantiate(ImpoactEffect, hitInfo.point, Quaternion.LookRotation(hitInfo.normal));
                  
                    Destroy(impactGo, 2.5f);
                
            }
            
            
        }
        //playr.gameObject.transform.rotation = Quaternion.LookRotation(Camera.transform.forward.normalized);


    }

    // this the realoding systum for weopon
    IEnumerator Reload()
    {
        playr.playerSpeed = 0f;
        playr.playerSprint = 0f;
        setReloading = true;
        Debug.Log("Reloading./.");
        animator.SetBool("Realoding", true);
       
        yield return new WaitForSeconds(relodingTime);
     
        animator.SetBool("Realoding", false);
        presentAmunation = maximumAmmunition;
        playr.playerSpeed = 1.9f;
        playr.playerSprint = 3f;
        setReloading = false;
    }
}
