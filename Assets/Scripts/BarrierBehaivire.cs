using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BarrierBehaivire : MonoBehaviour
{
    // Start is called before the first frame update
    Animator animator;
    void Start()
    {
        animator=gameObject.GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   
    private void OnTriggerEnter(Collider other)
    {
        if (other != null && !other.gameObject.layer.Equals(7) && !other.gameObject.tag.Equals("bullet"))
        {
            animator.SetBool("boomOpene", true);
          
        }
    }  private void OnTriggerExit(Collider other)
    {
        if (other != null)
        {
            animator.SetBool("boomOpene", false);
        }
            
    }

}
