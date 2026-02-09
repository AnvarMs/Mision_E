using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using JetBrains.Annotations;

public class enimyHelth : MonoBehaviour
{
    public float enimyHitHelth;
    Animator animator;
    Enemy enemy;
    Rigidbody[] ragdoll;
    Collider collider;
    public Slider slider;
    public GameObject canvas;
    public GameObject dieCanvas;
    public TMP_Text instroctionText;

    public Material metierial;
    private void Awake()
    {
      /*  enimyHitHelth = 100;
        animator = gameObject.GetComponent<Animator>();
        enemy = gameObject.GetComponent<Enemy>();
        slider.value = enimyHitHelth;
        collider = gameObject.GetComponent<CapsuleCollider>();*/
        
    }
    private void Start()
    {
        ragdoll = GetComponentsInChildren<Rigidbody>();
        ActivateRigidBoody();
    }
    void ActivateRigidBoody()
    {
        foreach (var rb in ragdoll)
        {
            
            rb.isKinematic = true;
        }
    }
    public void HitEnimy(float damage)
    {
        enimyHitHelth -= damage;
       slider.value = enimyHitHelth;
        /*TMP_Text Text= canvas.GetComponentInChildren<TMP_Text>();
        Text.text = enimyHitHelth.ToString();*/
        if (enimyHitHelth < 0&&gameObject.tag== "Enemy")
        {
          //  EnimyDai();
        }
        if (enimyHitHelth < 0 && gameObject.tag == "Player")
        {

          //  PlayerDai();
        }
        if (gameObject.tag == "cube")
        {
            DestroyCube();
        }
        if(gameObject.tag == "color")
        {
            changeCollor();
        }
    }

   void DestroyCube()
    {
        Destroy(gameObject);
    }
    void changeCollor()
    {
        gameObject.GetComponent<Material>().color = Color.red;
    }



    void PlayerDai()
    {
       dieCanvas.SetActive(true);

    }
    void EnimyDai()
    {
        instroctionText.text = "Find Vehicle Key";
       canvas.SetActive(false); 
       collider.isTrigger = true;
        animator.enabled = false;   
        enemy.enabled = false;
        GameManager.isEnemyAlive = false;
        foreach (var rb in ragdoll)
        {
           
            rb.isKinematic = false;
        }
        if (!GameManager.isEnemyAlive)
        {
            Destroy(gameObject, 5f);
        }
    }
  
}
