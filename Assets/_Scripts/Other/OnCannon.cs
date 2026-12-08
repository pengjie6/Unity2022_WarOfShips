using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnCannon : MonoBehaviour
{
    public GameObject bullet;
    public GameObject targetPlayer;

    public bool Cnippel;
    public bool BackMine;
    public float angleCannon;

    public int NumOtherCannon;

    private bool shotWide;

    private GameObject ship;

    private float bulletGravity;
    private float shotTimer;
    private float accuracy;
    private int numShot;

    private bool sounds;

    void Start(){
      shotTimer = 99999;
        ship = transform.parent.transform.parent.transform.gameObject;

        if (!Cnippel && !BackMine){
          if (int.Parse(gameObject.name) > ship.GetComponent<Controll>().cannons){
            Destroy(this.gameObject);
          }
        }

        if (Cnippel){
          if (ship.GetComponent<Controll>().cnippel == false){
            Destroy(this.gameObject);
          }else{
            if (NumOtherCannon > ship.GetComponent<Controll>().cnippelCount){
              Destroy(this.gameObject);
            }
          }
        }

        if (BackMine){
          if (ship.GetComponent<Controll>().backMine == false){
            Destroy(this.gameObject);
          }else{
            if (NumOtherCannon > ship.GetComponent<Controll>().backMineCount){
              Destroy(this.gameObject);
            }
          }
        }
    }

    // Start is called before the first frame update
    void Update()
    {
      shotWide = true;
        if (targetPlayer){
          if (!Cnippel && !BackMine){
            float angle = Mathf.Atan2(targetPlayer.transform.position.x-transform.position.x, targetPlayer.transform.position.z-transform.position.z) * Mathf.Rad2Deg;
            float CurAngle = Mathf.LerpAngle(transform.eulerAngles.y, angle, 1);
            transform.eulerAngles = new Vector3(0, CurAngle, 0);
          }else{
            float angle = Mathf.Atan2(targetPlayer.transform.position.x-transform.position.x, targetPlayer.transform.position.z-transform.position.z) * Mathf.Rad2Deg;
            float CurAngle = Mathf.LerpAngle(transform.eulerAngles.y, angle, 1);
            transform.eulerAngles = new Vector3(0, CurAngle, 0);

            if (Cnippel){

              if (transform.localEulerAngles.y > angleCannon && transform.localEulerAngles.y < 360-angleCannon){
                shotWide = false;
                transform.localEulerAngles = new Vector3(0, 0, 0);
              }
            }
            if (BackMine){
              if (transform.localEulerAngles.y > 180+angleCannon || transform.localEulerAngles.y < 180-angleCannon){
                shotWide = false;
                transform.localEulerAngles = new Vector3(0, 180, 0);
              }
            }

          }
        }else{
          if (!BackMine && !Cnippel){
            float angle = Mathf.Atan2(0, 0) * Mathf.Rad2Deg;
            float CurAngle = Mathf.LerpAngle(transform.localEulerAngles.y, angle, Time.deltaTime*2);
            transform.localEulerAngles = new Vector3(0, CurAngle, 0);
          }else{
            shotWide = false;
          }
        }

        shotTimer -= Time.deltaTime;
        if (shotTimer < 0){
          numShot -= 1;

          if (numShot < 1){
            shotTimer = 99999;
          }else{
            shotTimer = Random.Range(0.351f, 0.599f);
            if (Cnippel || BackMine) shotTimer = 99999;
          }

          DoShot();
        }

    }

    void OnBecameInvisible()
    {
        sounds = false;
    }

    void OnBecameVisible()
    {
        sounds = true;
    }


        // Update is called once per frame
    public void Fire()
    {
      if (shotWide){
        shotTimer = Random.Range(0.001f, 0.299f);
        numShot = ship.GetComponent<Controll>().numberShots;
        accuracy = ship.GetComponent<Controll>().accuracy;
        bulletGravity = 12/ship.GetComponent<Controll>().attackRange;
      }
    }

    void DoShot(){
        var bul = Instantiate(bullet, new Vector3(transform.position.x, 0.9f+0.8f,transform.position.z), transform.rotation);
        bul.transform.Translate(Vector3.forward * 0.7f);
        if (!Cnippel){
          bul.GetComponent<Bullet>().Damage = ship.GetComponent<Controll>().damage;

        }else{
          bul.GetComponent<Bullet>().Damage = ship.GetComponent<Controll>().damage*0.4f;
        }

        if (!Cnippel){
          bul.GetComponent<Bullet>().speed = ship.GetComponent<Controll>().bulletSpeed;
        }else{
          bul.GetComponent<Bullet>().speed = ship.GetComponent<Controll>().bulletSpeed*1.5f;
        }

        if (BackMine){
          bul.GetComponent<Bullet>().Damage = ship.GetComponent<Controll>().damage * 1.5f;
        }

        if (sounds){
          GetComponent<AudioSource>().volume = Random.Range(0.2f, 0.45f);
          //GetComponent<AudioSource>().pitch = Random.Range(0.7f, 1.1f);
          GetComponent<AudioSource>().Play();
        }

        bul.GetComponent<Bullet>().bulletGravity = bulletGravity;
        bul.name = transform.parent.transform.parent.transform.name;
        bul.transform.localEulerAngles += new Vector3(0, Random.Range(-accuracy, accuracy), 0);

        var ef = GameObject.Find("GameManager").GetComponent<GameManager>().Effects[1];
          var eff = Instantiate(ef, bul.transform.position, ef.transform.rotation);
          eff.transform.parent = transform;
    }

}
