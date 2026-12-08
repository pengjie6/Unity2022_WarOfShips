using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnIslandBulletDestroy : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }


        private void OnTriggerEnter(Collider col)
        {
          if (col.gameObject.tag == "Bullet"){
            var ef = GameObject.Find("GameManager").GetComponent<GameManager>().Effects[2];
              Instantiate(ef, col.gameObject.transform.position+new Vector3(0, 0.5f, 0), ef.transform.rotation);
            Destroy(col.gameObject);
          }
        }
}
