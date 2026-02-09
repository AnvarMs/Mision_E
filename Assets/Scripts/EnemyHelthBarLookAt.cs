using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHelthBarLookAt : MonoBehaviour
{
    public Camera MainCamera;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       

        transform.LookAt(MainCamera.transform.position, MainCamera.transform.up);
      
    }
}
