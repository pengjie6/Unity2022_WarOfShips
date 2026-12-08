using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
    private GameObject heroObj;
    // Start is called before the first frame update
    void Start()
    {
        heroObj = transform.parent.transform.gameObject;
        transform.parent = null;
        if (heroObj.GetComponent<Controll>().Bot == true) Destroy(gameObject);

    }

    // Update is called once per frame
    void Update()
    {
      if (heroObj){
        if (heroObj.GetComponent<Controll>()){
          if ( heroObj.GetComponent<Controll>().targetPlayer != null ){
            transform.position = heroObj.transform.position;
            float angle = Mathf.Atan2(heroObj.GetComponent<Controll>().targetPlayer.transform.position.x - transform.position.x, heroObj.GetComponent<Controll>().targetPlayer.transform.position.z - transform.position.z) * Mathf.Rad2Deg;
            float CurAngle = Mathf.LerpAngle(transform.eulerAngles.y, angle, 11);
            transform.eulerAngles = new Vector3(0, CurAngle, 0);
          }else{
            transform.position = Vector3.up * 999;
          }
        }else{
          Destroy(this.gameObject);
        }
      }else{
        Destroy(this.gameObject);
      }
    }
}
