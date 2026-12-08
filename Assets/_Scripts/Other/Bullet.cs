using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    public float bulletGravity;
        [Space]
        public bool Static;
    public float liveTime;
        [Space]
    public float slowEffectTime;

    [HideInInspector]
    public float Damage;

    private bool off;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (transform.position.y > -0.2f){
          if (!Static){
            transform.Translate( new Vector3(0, -0.15f*bulletGravity, 1) * Time.deltaTime * speed * 10);
          }else{
            liveTime -= Time.deltaTime;
            if (liveTime < 0){
              transform.Translate( new Vector3(0, -bulletGravity* Time.deltaTime, 0));
            }else{
              transform.position = new Vector3(transform.position.x, 0.05f, transform.position.z);
            }
          }
        }else{
          if (off == false){
            var ef = GameObject.Find("GameManager").GetComponent<GameManager>().Effects[0];
              Instantiate(ef, new Vector3(transform.position.x, 0, transform.position.z), ef.transform.rotation);

            Destroy(this.gameObject);
          }
            off = true;
        }
    }
}
