using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CnControls;

public class TutorialManager : MonoBehaviour
{
    public GameObject STEP1;
    public GameObject STEP2;
    public GameObject STEP3;
    public GameObject EnemyShip;
    private int stage;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        STEP2.active = false;
        STEP3.active = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (stage == 0){
          EnemyShip.active = false;
          stage = 1;
            GetComponent<AudioSource>().Play();

            // 抖音埋点替代原来的 AppMetrica
            TTAnalytics.Tutorial("01_start_tutorial");
        }

        if (stage == 1){
          if (CnInputManager.GetAxis("Horizontal") != 0 || CnInputManager.GetAxis("Vertical") != 0)
          {
            GetComponent<AudioSource>().Play();
              Destroy(STEP1);
              stage = 2;
              STEP2.active = true;
              EnemyShip.active = true;

              // 抖音埋点替代原来的 AppMetrica
              TTAnalytics.Tutorial("02_movement_completed");
          }
        }

        if ( stage == 2){
          if (!EnemyShip){
            GetComponent<AudioSource>().Play();
            stage = 3;
            STEP2.active = false;
            STEP3.active = true;

            // 抖音埋点替代原来的 AppMetrica
            TTAnalytics.Tutorial("03_attack_completed");
          }
        }

        if (stage == 3){
          timer += Time.deltaTime;
          if (timer > 2f){
             GameObject.Find("GameManager").GetComponent<GameManager>().LevelFinish("EndTutorial");
             stage = 4;
           }
        }
    }
}
