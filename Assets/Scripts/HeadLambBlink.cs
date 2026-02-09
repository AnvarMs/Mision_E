using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class HeadLambBlink : MonoBehaviour
{
    private float maxIntensity = -1.0f;
    private float minIntensity = 15.0f;
   
    private Light pointLight;
    // Start is called before the first frame update
    void Start()
    {
        pointLight = gameObject.GetComponent<Light>();
        StartCoroutine(BlinkHeadLamb());
    }


     IEnumerator BlinkHeadLamb()
    {
        while (true)
        {
           float randomIntensity = Random.Range(minIntensity, maxIntensity);
            float correntTime = 0f;
              float blinkSpeed = Random.Range(0.001f,0.2f);
            while(correntTime< blinkSpeed)
            {
                correntTime += Time.deltaTime;
                pointLight.intensity = Mathf.Lerp(pointLight.intensity, randomIntensity, correntTime / blinkSpeed);
                yield return null; 
            }

        }
       
    }
    
}
