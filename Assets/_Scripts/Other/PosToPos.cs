using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PosToPos : MonoBehaviour
{

  private GameObject prt;
    // Start is called before the first frame update
    void Start()
    {
        prt = transform.parent.transform.gameObject;
        transform.parent = null;

    }

    // Update is called once per frame
    void Update()
    {
        if (prt){
          transform.position = prt.transform.position;
        }else{
          Destroy(this);
        }
    }
}
