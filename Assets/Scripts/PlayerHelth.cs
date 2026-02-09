using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHelth : MonoBehaviour
{
    // Start is called before the first frame update
    
    
   
    [SerializeField] int helth = 100;
    [SerializeField] Slider slider;
    [SerializeField] TMP_Text text;
    [SerializeField] GameObject[] Canvases; 
    [SerializeField] GameObject daiTimeLine;


   





    public void PlayerHelthDamage(int damage)
    {
        if (helth > 1)
        {

            helth -= damage;
            slider.value = helth;
            text.text = helth.ToString();
        }
        else
        {
            PlayerDai();
           
        }
    }

    void PlayerDai()
    {
        foreach(GameObject item in Canvases)
        {
           item.SetActive(false);
        }
        GameManager.isPlayerAlive = false;
        gameObject.GetComponent<Animator>().SetBool("Dai", true);
        daiTimeLine.SetActive(true);

    }

}
