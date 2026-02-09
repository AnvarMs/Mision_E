using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerToCarAndBack : MonoBehaviour
{
    [Header("Car Key Finding")]
    
    [SerializeField] float objectPicUpRange = 5f;
    RaycastHit hit;
    GameObject hitItem;
    [Header("Camara seting")]
    [SerializeField] GameObject carCamera=null;
    [SerializeField] GameObject mainCamera=null;


    [Header("Player thinks")]
    [SerializeField] GameObject human = null;

    [Space, Header("Car thinks")]
    [SerializeField] GameObject car = null;
    [SerializeField] CarController carController = null;
   

    [Header("Input")]
    [SerializeField] KeyCode EventKey = KeyCode.F;

    [Header("Canvas Controler")]
    [SerializeField] GameObject thirdPersonCanvas = null;
    [SerializeField] TMP_Text instroctionText;


    // Start is called before the first frame update
    void Start()
    {
        instroctionText.text = "Go To The Miltary Base And Deffeet The Enemy";
    }

    // Update is called once per frame
    void Update()
    {
       
        
       
        
            if (Input.GetKeyDown(EventKey) && Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit, objectPicUpRange))
            {
            hitItem = hit.transform.gameObject;
            PicUptheItem();
            if (GameManager.isKeyFind)
            {
                
                EnterTheCar();
            }
            else
            {
                instroctionText.text = "Find The Key To Ender Vehicle";
            }
            }
        }

    void EnterTheCar()
    {
        instroctionText.text = "Ender To The Vehicle And Escape In The Base";
        GameManager.isEterTheVehicle = true;
        if (Vector3.Distance(car.transform.position, human.transform.position) < 5f && !carController.isIntheCar)
        {
            GetOutOFtheCar();
            thirdPersonCanvas.SetActive(!thirdPersonCanvas.activeSelf);
        }
        else if (carController.isIntheCar)
        {
            GetOutOFtheCar();
            thirdPersonCanvas.SetActive(!thirdPersonCanvas.activeSelf);
        }
    }
    void GetOutOFtheCar()
    {
        instroctionText.text = "Escape To The Base";
        
        human.transform.position = car.transform.position + car.transform.TransformDirection(Vector3.left);
        human.SetActive(!human.activeSelf);
        carCamera.SetActive(!carCamera.activeSelf);
        mainCamera.SetActive(!mainCamera.activeSelf);



        carController.collaiders.B_L_Wheel.brakeTorque = carController.bracke * 0.3f;
        carController.collaiders.B_R_Wheel.brakeTorque = carController.bracke * 0.3f;
        carController.collaiders.F_L_Wheel.brakeTorque = carController.bracke * 0.7f;
        carController.collaiders.F_R_Wheel.brakeTorque = carController.bracke * 0.7f;
        carController.gasPower = 0;
       
        carController.brackInput = 0;

        if (carController != null && !carController.isIntheCar)
        {
            carController.isIntheCar = true;

        }
        else
        {
            carController.isIntheCar = false;

        }
        GameManager.isEterTheVehicle = false;      
    }

    void PicUptheItem()
    {
        if( hitItem== null)
        { return; }
           
        

            if (hitItem.transform.name == "Car_key")
            {
                Debug.Log(hit.transform.gameObject);
            hitItem.transform.gameObject.SetActive(false);
            instroctionText.text = "Ender The Vehicle";
            GameManager.isKeyFind = true;
            }

        
    }
}
