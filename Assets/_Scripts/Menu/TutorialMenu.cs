using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialMenu : MonoBehaviour
{
    private float timer;
    public GameObject step1;
    public GameObject step2;
    public GameObject ShipUpgrade;

    private int step;
    private MenuManager MM;
    // Start is called before the first frame update
    void Start()
    {
        MM = GameObject.Find("MenuManager").GetComponent<MenuManager>();
        step = 1;
        if ( PlayerPrefs.GetInt("TutorMenu") == 1){
          Destroy(this);
        }else{
          if ( PlayerPrefs.GetInt("StartCounts") == 1){
            step1.active = true;
            GameObject.Find("MenuManager").GetComponent<MenuManager>().SetGold(300);

            // 抖音埋点替代原来的 AppMetrica
            TTAnalytics.Tutorial("04_start_tutorial_upgrade");

          }else{
            Destroy(gameObject);
          }
        }



    }

    // Update is called once per frame
    void Update()
    {
      if (step == 1){
        if (MM.curMode == "Ships"){
          step = 2;
          step2.active = true;
          step1.active = false;

          // 抖音埋点替代原来的 AppMetrica
          TTAnalytics.Tutorial("05_tap_to_ships_button");
        }


      }


      if (step == 2){
        timer += Time.deltaTime;
        if (timer > 0.3f){
          if (GameObject.Find("UpgradeWindow")){
            PlayerPrefs.SetInt("TutorMenu", 1);
            PlayerPrefs.SetInt("StartCounts", 2);
            Destroy(gameObject);

            // 抖音埋点替代原来的 AppMetrica
            TTAnalytics.Tutorial("06_item_upgraded");

          }
        }
      }

    }
}
