using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannons : MonoBehaviour
{

    // Start is called before the first frame update
    public void SetTargetCannons(GameObject target)
    {
          foreach( Transform tr in transform){
                tr.GetComponent<OnCannon>().targetPlayer = target;
          }
    }

    // Update is called once per frame
    public void Fire()
    {
        foreach( Transform tr in transform){
          tr.GetComponent<OnCannon>().Fire();
        }
    }
}
