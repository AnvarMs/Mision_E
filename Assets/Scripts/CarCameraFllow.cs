using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarCameraFllow : MonoBehaviour
{
    public Transform car;
    private Rigidbody carRB;
    public Vector3 offset;
    public float speed;
    // Start is called before the first frame update
    void Start()
    {
        carRB = car.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 carForword= (carRB.velocity+car.transform.forward).normalized;
        transform.position = Vector3.Lerp(transform.position,
            car.position+car.transform.TransformVector(offset)+carForword*(-5f),speed*Time.deltaTime);
           transform.LookAt(car);
    }
    
}
