using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelParentNull : MonoBehaviour
{

    public GameObject prn;
    // Start is called before the first frame update
    void Start()
    {
      if (GameObject.Find("GameManager").GetComponent<GameManager>().GameScene){
        prn = transform.parent.transform.parent.transform.parent.gameObject;
      }else{
        Destroy(this.gameObject);
      }
    }

    // Update is called once per frame
    void Update()
    {
        if (!prn) Destroy(this.gameObject);
    }
}
