using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    Rigidbody carRigidbody;
    public CarWheels collaiders;
    public CarWheelsMehs wheelsMehs;
    public WheelParticleSystem wheelParticle;

    public GameObject smokePrefab;

    public float gasPower;
    public float steering;
    public float brackInput;

    public float slipAngle;    
    private float speed;
    public AnimationCurve speedCurve;
    public float moterPower;
    public float bracke;

    [Header("Input Controler")]
    public bool isIntheCar = false;
    // Start is called before the first frame update
    void Start()
    {
        carRigidbody = gameObject.GetComponent<Rigidbody>();
        instantiateSmoke();


    }

    // Update is called once per frame
    void Update()
    {
        speed=carRigidbody.velocity.magnitude;
        UpdateWheels();
        CheckInput();
        Moter();
        SteeringWheel();
        BrackCar();
        CheckParticle();
    }
    void instantiateSmoke()
    {
        wheelParticle.F_L_Wheel = Instantiate(smokePrefab, collaiders.F_L_Wheel.transform.position - Vector3.up * collaiders.F_L_Wheel.radius, Quaternion.identity, collaiders.F_L_Wheel.transform ).GetComponent<ParticleSystem>();
        wheelParticle.F_R_Wheel = Instantiate(smokePrefab, collaiders.F_R_Wheel.transform.position - Vector3.up * collaiders.F_R_Wheel.radius, Quaternion.identity, collaiders.F_R_Wheel.transform).GetComponent<ParticleSystem>();
        wheelParticle.B_L_Wheel = Instantiate(smokePrefab, collaiders.B_L_Wheel.transform.position - Vector3.up * collaiders.B_L_Wheel.radius, Quaternion.identity, collaiders.B_L_Wheel.transform).GetComponent<ParticleSystem>();
        wheelParticle.B_R_Wheel = Instantiate(smokePrefab, collaiders.B_R_Wheel.transform.position - Vector3.up * collaiders.B_R_Wheel.radius, Quaternion.identity, collaiders.B_R_Wheel.transform).GetComponent<ParticleSystem>();
    }
    void CheckParticle()
    {
        WheelHit[] wheelHits = new WheelHit[4];
        collaiders.F_R_Wheel.GetGroundHit(out wheelHits[0]);
        collaiders.F_L_Wheel.GetGroundHit(out wheelHits[1]);
        collaiders.B_R_Wheel.GetGroundHit(out wheelHits[2]);
        collaiders.B_L_Wheel.GetGroundHit(out wheelHits[3]);
        float slipAllowance = 1.0f;
        if ((Mathf.Abs(wheelHits[0].sidewaysSlip) + Mathf.Abs(wheelHits[0].forwardSlip)) > slipAllowance)
        {
            wheelParticle.F_R_Wheel.Play();
        }
        else
        {
            wheelParticle.F_R_Wheel.Stop();
        }
        if ((Mathf.Abs(wheelHits[1].sidewaysSlip) + Mathf.Abs(wheelHits[1].forwardSlip)) > slipAllowance)
        {
            wheelParticle.F_L_Wheel.Play();
        }
        else
        {
            wheelParticle.F_L_Wheel.Stop();
        }
        if ((Mathf.Abs(wheelHits[2].sidewaysSlip) + Mathf.Abs(wheelHits[2].forwardSlip)) > slipAllowance)
        {
            wheelParticle.B_R_Wheel.Play();
        }
        else
        {
            wheelParticle.B_R_Wheel.Stop();
        }
        if ((Mathf.Abs(wheelHits[3].sidewaysSlip) + Mathf.Abs(wheelHits[3].forwardSlip)) > slipAllowance)
        {
            wheelParticle.B_L_Wheel.Play();
        }
        else
        {
            wheelParticle.B_L_Wheel.Stop();
        }
    }
    void SteeringWheel()
    {
        float steeringAngle = steering*speedCurve.Evaluate(speed);
        /*steeringAngle += Vector3.SignedAngle(transform.forward, carRigidbody.velocity + transform.forward, Vector3.up);
        steeringAngle = Mathf.Clamp(steeringAngle, -90f, 90f);*/
        collaiders.F_L_Wheel.steerAngle = steeringAngle;
        collaiders.F_R_Wheel.steerAngle = steeringAngle;    
    }
    void CheckInput()
    {
        if (isIntheCar)
        {
            gasPower = Input.GetAxis("Vertical");
            steering = Input.GetAxis("Horizontal");
        }
        slipAngle = Vector3.Angle(transform.forward, carRigidbody.velocity-transform.forward);
        if (slipAngle < 120f)
        {
            if (gasPower < 0)
            {
                brackInput = Mathf.Abs(gasPower);
                gasPower = 0;
            }
            else
            {
                brackInput = 0;
            }


        }
        else
        {
            brackInput = 0;
        }




    }
    void BrackCar()
    {
        if (isIntheCar)
        {
            collaiders.B_L_Wheel.brakeTorque = brackInput * bracke * 0.3f;
            collaiders.B_R_Wheel.brakeTorque = brackInput * bracke * 0.3f;
            collaiders.F_L_Wheel.brakeTorque = brackInput * bracke * 0.7f;
            collaiders.F_R_Wheel.brakeTorque = brackInput * bracke * 0.7f;
        }
        else
        {
            collaiders.B_L_Wheel.brakeTorque = bracke * 0.3f;
            collaiders.B_R_Wheel.brakeTorque = bracke * 0.3f;
            collaiders.F_L_Wheel.brakeTorque = bracke * 0.7f;
            collaiders.F_R_Wheel.brakeTorque = bracke * 0.7f;
        }
    }
    void Moter()
    {
        collaiders.B_L_Wheel.motorTorque = moterPower*gasPower;
        collaiders.B_R_Wheel.motorTorque = moterPower*gasPower;
        collaiders.F_L_Wheel.motorTorque = moterPower*gasPower;
        collaiders.F_R_Wheel.motorTorque = moterPower*gasPower;
    }
    void UpdateWheels()
    {
        UpdateWheel(collaiders.F_L_Wheel,wheelsMehs.F_L_Wheel);
        UpdateWheel(collaiders.F_R_Wheel, wheelsMehs.F_R_Wheel);
        UpdateWheel(collaiders.B_L_Wheel,wheelsMehs.B_L_Wheel);
        UpdateWheel(collaiders.B_R_Wheel,wheelsMehs.B_R_Wheel);
    }
    void UpdateWheel(WheelCollider coll,MeshRenderer mesh)
    {
        Quaternion qate;
        Vector3 posse;

        coll.GetWorldPose(out posse, out qate);
        mesh.transform.position = posse;
        mesh.transform.rotation = qate;

    }
}
[System.Serializable]
public class CarWheels
{
    public WheelCollider F_R_Wheel;
    public WheelCollider F_L_Wheel;
    public WheelCollider B_R_Wheel;
    public WheelCollider B_L_Wheel;
    
}
[System.Serializable]
public class CarWheelsMehs
{
    public MeshRenderer F_R_Wheel;
    public MeshRenderer F_L_Wheel;
    public MeshRenderer B_R_Wheel;
    public MeshRenderer B_L_Wheel;

}
[System.Serializable]
public class WheelParticleSystem
{
    public ParticleSystem F_R_Wheel;
    public ParticleSystem F_L_Wheel;
    public ParticleSystem B_R_Wheel;
    public ParticleSystem B_L_Wheel;
}