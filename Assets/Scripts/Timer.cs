using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System;

public class Timer : MonoBehaviour
{
    [SerializeField] float maxTimer = 60f;
    [SerializeField] float maxMinit = 2f;

    public TMP_Text SecondText;
    public TMP_Text MintText;
    private void Update()
    {
        if (maxMinit > 0)
        {
            maxTimer -= Time.deltaTime;
            SecondText.text = Convert.ToInt32(maxTimer).ToString();
            MintText.text = maxMinit.ToString();
            if (maxTimer <= 0)
            {
                count();
            }
        }

    }
    private void Start()
    {
        
    }


    void count()
    {
        maxMinit--;
        maxTimer = 60;
    }
}
