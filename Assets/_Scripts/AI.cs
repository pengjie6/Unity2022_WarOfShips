using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI : MonoBehaviour
{
    private GameObject[] Pivots;
    public GameObject Target;

    private float timer;
    private float timerMove;
    private float timerBattle;
    private float timerRay;

    private GameObject Character;
    private GameObject pivotHero;
    private bool doSettings;
    public Vector2 targetPos;
    public int wayway;
    // Start is called before the first frame update

    void Start()
    {
        Pivots = GameObject.FindGameObjectsWithTag("Pivot");
        pivotHero = new GameObject("PivotAI");
    }



    void Update()
    {
        if (Character){
              timer -= Time.deltaTime;
              timerMove -= Time.deltaTime;
              timerBattle += Time.deltaTime;
              timerRay -= Time.deltaTime;

              float dist = Vector3.Distance(Character.transform.position, transform.position);
              if (Target == null) FindTarget();

              if (dist < 40 && timerBattle > 0){
                  if (Target != pivotHero) timerBattle = 0;

                  if (timerMove < 0){
                    Target = pivotHero;
                    if (GetComponent<Controll>().targetPlayer){
                      pivotHero.transform.position = GetComponent<Controll>().targetPlayer.transform.position;
                    }else{
                      pivotHero.transform.position = Character.transform.position;
                    }
                    pivotHero.transform.Translate(Vector3.right * Random.Range(-4.51f, 4.51f) );
                    pivotHero.transform.Translate(Vector3.forward * Random.Range(-4.51f, 4.51f) );
                    timerMove = Random.Range(1.01f, 3.99f);
                  }
                  if (timerBattle > 10) timerBattle = -5;
              }else{
                  if (timer <= 0){
                    FindTarget();
                  }
              }

              if (GetComponent<Controll>()){
                if ( dist < 40){
                  GetComponent<Controll>().AutoAttack = true;
                }else{
                  GetComponent<Controll>().AutoAttack = false;
                }
              }



                      if (Target ){
                        if (timerRay < 0){
                              RaycastHit hit;
                              Vector3 fwd = transform.TransformDirection(Vector3.forward);
                              Vector3 fwdR = transform.TransformDirection(Vector3.forward + Vector3.right*0.7f);
                              Vector3 fwdL = transform.TransformDirection(Vector3.forward - Vector3.right*0.7f);
                              int layerMask = 1 << 8;
                              layerMask = ~layerMask;

                            int way = 0;// = 1;// 1 - forward, 2 - to right, 3 - to left, 4 - to back

                            if (Physics.Raycast(transform.position, fwd, out hit, 9.0f, layerMask)){
                              way += 3;
                            }
                            //if (way == 3){
                              if (Physics.Raycast(transform.position, fwdL, out hit, 5.0f, layerMask)){
                                way += 2;
                              }
                            //}
                            //if (way == 2){
                              if (Physics.Raycast(transform.position, fwdR, out hit, 5.0f, layerMask)){
                                way += 4;
                              }
                            //}


                            if (way == 0){
                                targetPos = new Vector2(Target.transform.position.x - transform.position.x, Target.transform.position.z - transform.position.z)*100;
                            }
                            if (way == 5 || way == 2){
                                //targetPos =  new Vector2(transform.position.x+ fwdR.x, transform.position.z+ fwdR.z)*100;
                                targetPos =  new Vector2(transform.right.x*0.7f, transform.right.z*0.7f)*100;
                                //timerBattle = -1;
                              timerRay = 0.5f;
                            }
                            if (way == 7 || way == 4){
                                //targetPos =  new Vector2(transform.position.x+fwdL.x, transform.position.z+ fwdL.z)*100;
                                targetPos =  new Vector2(transform.right.x*-0.7f, transform.right.z*-0.7f)*100;
                                Debug.Log("!!!!!!!!!!!!!!!!!!!!!!!!!!!!" + way + "  "+fwdL);
                            //    timerBattle = -1;
                              timerRay = 0.5f;
                            }
                            if (way == 9){
                                targetPos = transform.position-transform.TransformDirection(-Vector3.forward);
                                //timerBattle = -5;
                                timerRay = 0.5f;
                            }
                          timerRay = -0.5f;

                            wayway = way;
                            Debug.Log(gameObject.name + " way:" + way + "  "+targetPos);
                          }
                         GetComponent<Controll>().MovePlayer(targetPos);
                    }

      }else{
        Character = GameObject.Find("GameManager").GetComponent<GameManager>().Character;
      }

    }


    // Update is called once per frame
    void LateUpdate(){

    }

    void FindTarget(){
      timer = Random.Range(6,20);
      Target = Pivots [ Random.Range(0, Pivots.Length) ];
    }
}
