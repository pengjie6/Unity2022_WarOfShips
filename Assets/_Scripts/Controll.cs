using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CnControls;

public class Controll : MonoBehaviour
{
    public bool Bot;
    public bool AutoAttack;
        [Space]
    [Header("Characteristics")]
    public float maxHp;
    public float speed;
    public float mobility;
    public float attackRange;

    [Space]
    [Header("Cannons settings")]
    [Space]
    public bool cnippel;
        [HideInInspector]
    public int maxCnippel;
    public int cnippelCount;
    public bool backMine;
        [HideInInspector]
    public int maxBackMine;
    public int backMineCount;
    public int cannons;
        [HideInInspector]
    public int maxCannons;
    public int numberShots;
    public float bulletSpeed;
    public float damage;
    public float attackDelay;
    public float accuracy;

    [Space]
    [Header("Skins")]
    [Space]
    public int typeShip;
    public int numCapitan;

    [Space]
    [Header("Static params")]
  	[Space]
    public GameObject targetPlayer;
    public GameObject Cannons;
    public GameObject Body;
    public GameObject Capitan;

    [HideInInspector]
    public GameObject infoBar;
    [HideInInspector]
    public GameObject Model;
    //[HideInInspector]
    public float curHp;

    private GameObject[] allPlayers;

    private GameObject MovementArrow;
    private GameObject attackRangeObj;
    private Rigidbody rb;
    private float coef;
    private float atkDelayTemp;
    private float findTargetTimer;
    private float zoneTimer;

    private float slowCoef;
        [HideInInspector]
    public float slowEffectTime;

    private string killerName;

    public void SetShipSkin(int num){
        var sk = Instantiate(GameObject.Find("GameManager").GetComponent<GameManager>().skinShip[num], Body.transform.position, Body.transform.rotation);
        sk.transform.parent = Body.transform;
        sk.transform.localEulerAngles = new Vector3(0,-90,0);
        sk.GetComponent<OnModelShip>().SetCannonsPos();
        if (!Bot){
           sk.GetComponent<MeshRenderer>().material.SetFloat("_Glossiness", 0.3f);
           foreach (Transform tr in sk.transform){
             if (tr.name == "Sail" ||tr.name == "Sail (1)" ||tr.name == "Sail (2)") tr.GetComponent<MeshRenderer>().material.SetFloat("_Glossiness", 0.5f);
           }
         }else{
            sk.GetComponent<MeshRenderer>().material.SetFloat("_Metallic", 0.3f);
         }
        if (cannons > maxCannons) cannons = maxCannons;
        if (backMineCount > maxBackMine) backMineCount = maxBackMine;
        if (cnippelCount > maxCnippel) cnippelCount = maxCnippel;
    }

    public void SetCapitanSkin(int num){
        var sk = Instantiate(GameObject.Find("GameManager").GetComponent<GameManager>().skinCapitan[num], Capitan.transform.position, Capitan.transform.rotation);
        sk.transform.parent = Capitan.transform;
        sk.transform.localEulerAngles = new Vector3(0,0,0);
    }

    void Start()
    {
      killerName = "57055705qwe";
      curHp = maxHp;
      infoBar.GetComponent<InfoBar>().SetHp(maxHp,curHp);

      atkDelayTemp = 99;
      findTargetTimer = Random.Range(0.001f, 0.699f);
      rb = GetComponent<Rigidbody>();

      foreach(Transform tr in transform){
        if (tr.name == "MovementArrow") MovementArrow = tr.gameObject;
        if (tr.name == "Capitan") Capitan = tr.gameObject;



        if (!Bot){
          if (tr.name == "attackRange") attackRangeObj = tr.gameObject;
        }else{
          if (tr.name == "attackRange") Destroy(tr.gameObject);
        }


      }

      //allPlayers = GameObject.FindGameObjectsWithTag("Player");
      allPlayers = GameObject.Find("GameManager").GetComponent<GameManager>().allPlayers;

      if (!Bot){

              foreach(Transform tr in attackRangeObj.transform){
                if (tr.name == "atk_forward" && !cnippel) Destroy(tr.gameObject);
                if (tr.name == "atk_back" && !backMine) Destroy(tr.gameObject);
              }
        GameObject.Find("GameManager").GetComponent<GameManager>().Character = gameObject;
        GameObject.Find("GameManager").GetComponent<GameManager>().CheckAuto();
        MovementArrow.transform.parent = null;
        MovementArrow.transform.position = Vector3.up*9999;
        SetAttackRange();
        if (Camera.main.GetComponent<CameraMovement>()) Camera.main.GetComponent<CameraMovement>().hero = gameObject;

        gameObject.name = PlayerPrefs.GetString("Nickname");
        infoBar.GetComponent<InfoBar>().setNick(gameObject.name);

      }else{
        gameObject.name = infoBar.GetComponent<InfoBar>().RandomNickname();
        infoBar.GetComponent<InfoBar>().setNick(gameObject.name);

        Destroy(MovementArrow);
        gameObject.AddComponent<AI>();
      }
    }

    public void SetAttackRange(){
      attackRangeObj.transform.localScale = Vector3.one * attackRange;
      Camera.main.fieldOfView = attackRange+5;
    }

    void FixedUpdate()
    {
      /// --------------    PLAYER CONTROLL     ---------------------------------
      if (!Bot){


          if (Input.GetMouseButton(0)){
              if (CnInputManager.GetAxis("Horizontal") != 0 || CnInputManager.GetAxis("Vertical") != 0)
              {
                coef += Time.fixedDeltaTime*2.2f;
                if (coef > 1) coef = 1;

                MovePlayer(new Vector2(CnInputManager.GetAxis("Horizontal"), CnInputManager.GetAxis("Vertical"))*100);

                MovementArrow.transform.position = transform.position;
                float angle = Mathf.Atan2(CnInputManager.GetAxis("Horizontal"), CnInputManager.GetAxis("Vertical")) * Mathf.Rad2Deg;
                float CurAngle = Mathf.LerpAngle(MovementArrow.transform.eulerAngles.y, angle, 11);
                MovementArrow.transform.eulerAngles = new Vector3(0, CurAngle, 0);
              }
          }
          if (Input.GetMouseButtonUp(0)){
            MovementArrow.transform.position = Vector3.up*9999;
          }

          transform.Translate(Vector3.forward * speed * Time.fixedDeltaTime * coef * slowCoef);
          if (coef > 0){
            coef -= Time.fixedDeltaTime*0.8f;
          }else{
            coef = 0;
          }

          if (Input.GetKeyDown("space")) DoFire();
          //=========================================================================
      }else{
          transform.Translate(Vector3.forward * speed * Time.fixedDeltaTime * slowCoef);
      }

    }


    void Update(){

      if (AutoAttack){
        if (targetPlayer){
          DoFire();
        }
      }

      atkDelayTemp += Time.deltaTime;
      findTargetTimer += Time.deltaTime;
      zoneTimer += Time.deltaTime;

      if (zoneTimer > 1f){
        var dis = Vector3.Distance( transform.position, Vector3.zero);
        if (dis > GameObject.Find("GameManager").GetComponent<GameManager>().zoneRadial){
          DoDamage(5);
          if (dis > 85) DoDamage(25);
          if (dis > 100) DoDamage(25);
          if (dis > 110) DoDamage(40);
          if (dis > 120) DoDamage(60);
        }
        zoneTimer = 0;
      }

      if (slowEffectTime > 0){
        slowEffectTime -= Time.deltaTime;
        slowCoef = 0.65f;
      }else{
        slowCoef = 1;
      }

      // ------------   FIND NEW TARGET ENEMY ------------------------------------------
      if (findTargetTimer > 0.7f){
        findTargetTimer = 0;
        if (targetPlayer){
          float curDist = Vector3.Distance(transform.position, targetPlayer.transform.position);
          if (curDist > attackRange){
            if (curDist > attackRange*1.25F){
                targetPlayer = null;
                Cannons.GetComponent<Cannons>().SetTargetCannons(targetPlayer);
            }else{
                FindTarget(curDist);
            }
          }
        }
        if (targetPlayer == null) FindTarget(999);
      }
      // -------------------------------------------------------------------------------
    }


    void FindTarget(float tempDist){
        if (allPlayers.Length <= 1) allPlayers = GameObject.FindGameObjectsWithTag("Player");
          bool newTarget = false;
          float dist = tempDist;
          float distTemp = 999;
          foreach (GameObject pl in allPlayers){
            if (pl != gameObject && pl != null){
                distTemp = Vector3.Distance(transform.position, pl.transform.position);
                if ( attackRange*1.15f > distTemp){
                  if (distTemp < dist){
                      dist = distTemp;
                      targetPlayer = pl;
                      newTarget = true;
                   }
                }
            }
          }
          if (newTarget) Cannons.GetComponent<Cannons>().SetTargetCannons(targetPlayer);
    }

    public void DoFire(){
      //GameObject.Find("GameManager").GetComponent<GameManager>().GetExp(30);
      if (atkDelayTemp > attackDelay){
        atkDelayTemp = 0;
        infoBar.GetComponent<InfoBar>().SetAttackDelay(attackDelay);
        Cannons.GetComponent<Cannons>().Fire();
      }
    }

    public void MovePlayer( Vector2 move){

            float x = move.x;
            float y = move.y;
            float coef = 1/x;
            if (x > 1 || x < -1){
              x = x*Mathf.Abs(coef);
              y = y*Mathf.Abs(coef);

            }
            if (y > 1 || y < -1){
              coef = 1/y;
              x = x*Mathf.Abs(coef);
              y = y*Mathf.Abs(coef);
            }



            move = new Vector2(x,y);
          //  if (Mathf.Abs(x) > Mathf.Abs(y)) animator.speed = Mathf.Abs(x);
          //  if (Mathf.Abs(y) > Mathf.Abs(x)) animator.speed = Mathf.Abs(y);

      //rb.velocity = new Vector3(move.x * speed * Time.fixedDeltaTime * 10, rb.velocity.y, move.y * speed * Time.fixedDeltaTime * 10 );
      float angle = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg;

      float CurAngle = Mathf.LerpAngle(transform.eulerAngles.y, angle, Time.fixedDeltaTime*0.1f * mobility);
      transform.eulerAngles = new Vector3(0, CurAngle, 0);
    }

    public void DoDamage(float dmg){
        curHp -= dmg;
        if (curHp > maxHp) curHp = maxHp;

        if (curHp < 1){ Death(); curHp = 0;  }

        infoBar.GetComponent<InfoBar>().SetHp(maxHp,curHp);
        killerName = "57055705qwe";
    }

    public void Death(){
      if (killerName == PlayerPrefs.GetString("Nickname")){
          GameObject.Find("GameManager").GetComponent<GameManager>().SetKills(1);
          GameObject.Find("GameManager").GetComponent<GameManager>().GetExp(100);
      }

      GameObject.Find("GameManager").GetComponent<GameManager>().SetPlayers(-1);

      Destroy(Cannons);
      Destroy(MovementArrow);
      Destroy(rb);
      Destroy(infoBar);
      Destroy(Capitan);
                    SphereCollider[] colliders = Model.GetComponentsInChildren<SphereCollider>();

                    foreach( SphereCollider collider in colliders )
                    {
                        Destroy(collider);
                    }


      var anim = Body.GetComponent<Animator>();

      var fake = new GameObject("fake");
      fake.transform.position = transform.position;
      fake.transform.eulerAngles = transform.eulerAngles;
      Body.transform.parent = fake.transform;
      anim.SetBool("death", true);
      Destroy(this.gameObject);
      Destroy(fake, 3);

      var ef = GameObject.Find("GameManager").GetComponent<GameManager>().Effects[4];
        Instantiate(ef, transform.position + new Vector3(0, 3, 0), ef.transform.rotation);


      if (!Bot){
         Destroy(attackRangeObj);
         GameObject.Find("GameManager").GetComponent<GameManager>().timerEnd = 0.01f;
       }else{
         Destroy(GetComponent<AI>());
       }



            Destroy(this);
    }


    private void OnTriggerEnter(Collider col)
    {
      if (col.gameObject.tag == "Bullet"){
        if (col.gameObject.name != gameObject.name){
            killerName = col.gameObject.name;
            DoDamage( col.gameObject.GetComponent<Bullet>().Damage);
            var ef = GameObject.Find("GameManager").GetComponent<GameManager>().Effects[2];
              Instantiate(ef, col.gameObject.transform.position+new Vector3(0, 0.5f, 0), ef.transform.rotation);

            if ( col.gameObject.GetComponent<Bullet>().slowEffectTime > 0){
                slowEffectTime = col.gameObject.GetComponent<Bullet>().slowEffectTime;
            }

            Destroy(col.gameObject);
        }
      }

      if (col.gameObject.tag == "Item"){
        if (col.gameObject.name == "ExpBarrel"){
          if (!Bot){
             GameObject.Find("GameManager").GetComponent<GameManager>().GetExp(40);
             GameObject.Find("s_pickItem").GetComponent<AudioSource>().Play();
           }
            var ef = GameObject.Find("GameManager").GetComponent<GameManager>().Effects[3];
            Instantiate(ef, col.gameObject.transform.position+new Vector3(0, 0.5f, 0), ef.transform.rotation);

          Destroy(col.gameObject);
        }

          if (col.gameObject.name == "HpBarrel"){
            if (!Bot){
               GameObject.Find("s_pickItem").GetComponent<AudioSource>().Play();
             }
             DoDamage(-maxHp/4);
              var ef = GameObject.Find("GameManager").GetComponent<GameManager>().Effects[3];
              Instantiate(ef, col.gameObject.transform.position+new Vector3(0, 0.5f, 0), ef.transform.rotation);

            Destroy(col.gameObject);
          }
      }
    }
}
