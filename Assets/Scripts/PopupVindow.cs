using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopupVindow : MonoBehaviour
{
    // Start is called before the first frame update


    // Reference to the parent GameObject whose children you want to check
    public GameObject parentObject;
    public GameObject PopUPcanvas;
    public GameObject thirdPersoncanvas;

    // Function to check if all children are destroyed
    bool AreChildrenDestroyed()
    {
        // Get all the child GameObjects
        Transform[] children = parentObject.GetComponentsInChildren<Transform>();

        // Iterate through each child GameObject
        foreach (Transform child in children)
        {
            // Skip the parent GameObject itself
            if (child.gameObject == parentObject)
                continue;

            // If any child GameObject is active, return false
            if (child.gameObject.activeSelf)
                return false;
        }

        // If all child GameObjects are inactive, return true
        return true;
    }

    // Example function to demonstrate how to use the AreChildrenDestroyed() function
    void Update()
    {
        // Check if all children are destroyed
        if (AreChildrenDestroyed())
        {
            // Do something when all children are destroyed

            PopUPcanvas.SetActive(true);
            thirdPersoncanvas.SetActive(false);
            Time.timeScale = 0f;


        }
    }
}


