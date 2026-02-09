using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ZoomRifil : MonoBehaviour
{
    public GameObject Tomy_Gun_Rifil;
    Rifil rifil;

    private void Start()
    {
        rifil = Tomy_Gun_Rifil.GetComponent<Rifil>();
    }


    // Update is called once per frame
    void Update()
    {

        CheckInput();

        rifil.amoCount.text = rifil.presentAmunation.ToString();
        rifil.mageCount.text = rifil.mag.ToString();
    }
    public void CheckInput()
    {
        if (Rifil.setReloading)
        {
            return;
        }
        if (rifil.presentAmunation <= 0)
        {
            StartCoroutine(Reload());
            return;
        }
        if (Input.GetButton("Fire1") && Time.time >= rifil.nextTimeToShoot && !Input.GetButton("Sprint"))
        {

            rifil.animator.SetBool("Fire", true);
            rifil.animator.SetBool("Idle", false);
            rifil.nextTimeToShoot = Time.time + 1f / rifil.rifilFireCharge;

            rifil.Shoot();
            rifil.muzilSparc.Play();
            if (rifil.presentAmunation <= 0)
            {
                rifil.mag--;
            }
        }


    }



    IEnumerator Reload()
    {
        rifil.playr.playerSpeed = 0f;
        rifil.playr.playerSprint = 0f;
        Rifil.setReloading = true;
        Debug.Log("Reloading./.");
        rifil.animator.SetBool("Realoding", true);

        yield return new WaitForSeconds(rifil.relodingTime);

        rifil.animator.SetBool("Realoding", false);
        rifil.presentAmunation = rifil.maximumAmmunition;
        rifil.playr.playerSpeed = 1.1f;
        rifil.playr.playerSprint = 3f;
        Rifil.setReloading = false;
    }
}
