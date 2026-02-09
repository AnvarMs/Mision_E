using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public class BulletFire : MonoBehaviour
{
    public LayerMask enemyLayerMask,playerLayerMask;
   
    private void OnCollisionEnter(Collision collision)
    {
      
        

        if (collision.gameObject.tag =="Enemy")
        {
            Debug.Log(collision.gameObject.layer + "Is collision" + enemyLayerMask);
            /*Transform corentParent = transform.parent;

            while(corentParent != null)
            {
                enimyHelth helth = corentParent.GetComponent<enimyHelth>();
                if( helth != null )
                {
                    Debug.Log("Parent Find"+helth.gameObject.layer);
                }
                corentParent = corentParent.parent; 
            }*/
            collision.gameObject.GetComponent<enimyHelth>().HitEnimy(4.4f);

        }
        if (collision.gameObject.tag == "Player")
        {
           


            collision.gameObject.GetComponent<PlayerHelth>().PlayerHelthDamage(4);
           

        }
        Destroy(gameObject);
    }

  





}
