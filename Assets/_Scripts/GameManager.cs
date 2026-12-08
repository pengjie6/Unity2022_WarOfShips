using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public bool GameScene;
    public bool Tutorial;
    public GameObject ShipController;
        [Space]
    public GameObject[] Effects;
        [Space]
    public GameObject[] skinShip;
        [Space]
    public GameObject[] skinCapitan;
        [Space]
    public GameObject SkillPanel;
    public GameObject Character;
        [Space]
    public GameObject dangeonZone;
    public float startRadial;
    public float minRadial;
    public float speedZone;
        [HideInInspector]
    public float zoneRadial;
        [Space]
    public int numerPlayers;
    public int numerKills;



    public GameObject[] allPlayers;

    private GameObject Canvas;
    private GameObject levelProgress;
    private GameObject textLevel;
    private GameObject pivotEnemy;
    private bool endStart;
    private string levelName;

    [HideInInspector]
    public float timerEnd;
    [HideInInspector]
    public int numBigShips;

    private float exp;
    private int level;
    private float timer;
    public int leave;

    private int grandExp;
    // Start is called before the first frame update
    void Start()
    {
        if (GameScene){
          levelProgress = GameObject.Find("levelProgress");
          textLevel = GameObject.Find("textLevel");
          Canvas = GameObject.Find("Canvas");
          pivotEnemy = GameObject.Find("_PivotEnemy");

            if (Application.loadedLevelName == "1") levelName = "镜湖";
            if (Application.loadedLevelName == "2") levelName = "荷塘";
            if (Application.loadedLevelName == "3") levelName = "烟雨";

          if (Application.loadedLevelName != "0"){
            PlayerPrefs.SetInt("level_count", PlayerPrefs.GetInt("level_count")+1);
            // 抖音埋点替代原来的 AppMetrica
            TTAnalytics.LevelStart(1, levelName, PlayerPrefs.GetInt("level_count"));
          }

          zoneRadial = startRadial;
          dangeonZone = Instantiate(dangeonZone, Vector3.zero, dangeonZone.transform.rotation);

          Respawn();

          if (PlayerPrefs.GetInt("Exp") != 0) grandExp = 1;

        }else{
        }
    }



    void Respawn(){
          var respawns = GameObject.FindGameObjectsWithTag("Respawn");

          int i = respawns.Length;

          while (i > 0){

            int rnd = Random.Range (0, respawns.Length);
            if (respawns[rnd] != null){
              var sc = Instantiate(ShipController, respawns[rnd].transform.position, ShipController.transform.rotation);
              if (i != respawns.Length){
                sc.GetComponent<Controll>().Bot = true;
                  sc.AddComponent<SetShipSettingsBot>();
              }else{
                Character = sc.gameObject;
                sc.AddComponent<SetShipSettings>();
              }
              DestroyImmediate(respawns[rnd]);
              i -= 1;
            }

          }
          allPlayers = GameObject.FindGameObjectsWithTag("Player");
          SetPlayers(allPlayers.Length);
    }

    void Update(){

          if (GameScene){
            timer += Time.deltaTime;

              if (zoneRadial > minRadial){
                zoneRadial -= Time.deltaTime * speedZone;
                dangeonZone.transform.localScale = new Vector3(zoneRadial, 1 , zoneRadial);
                pivotEnemy.transform.localScale = new Vector3(zoneRadial, 1 , zoneRadial);
              }


              if (numerPlayers < 2 && !endStart) timerEnd = 0.01f;

              if (timerEnd > 0 && !Tutorial){
                if (!endStart){
                  LevelFinish("SaveParams");
                }

                  endStart = true;
                  timerEnd += Time.deltaTime;

                  if (timerEnd > 2.5f){
                    LevelFinish("EndScene");
                  }
              }
          }
    }

    public void LevelFinish(string stage){

      if (stage == "SaveParams"){  // <==============================

                var place = numerPlayers;
                if (place < 1) place = 1;
                if (!Character && place<3) place = 2;
                PlayerPrefs.SetInt("place",place);
                PlayerPrefs.SetInt("kills",numerKills);

                var result = "win";
                if (place > 1) result = "lose";
                if (leave == 1) result = "leave";

                var progress = 100;
                if (place > 1) progress = (int)(110 - ((place/9f)*100f));
                if (Application.loadedLevelName != "0"){

                // 抖音埋点替代原来的 AppMetrica
                TTAnalytics.LevelFinish(1, levelName, PlayerPrefs.GetInt("level_count"), result, progress, (int)timer, 0);
                }

                // 胜利 / 失败各展示一次插屏广告（玩家主动退出 leave 不算）
                if (result != "leave"){
                  var ad = AdManager.Instance;
                  if (ad != null){
                    ad.ShowInterstitialAd();
                  }else{
                    Debug.LogWarning("[广告] 场景里没有 AdManager，跳过结算插屏");
                  }
                }
            }


      if (stage == "EndScene"){  // <=================================
            Application.LoadLevel("Reward");
            }


      if (stage == "EndTutorial"){  // <=================================
            Application.LoadLevel("1");
            }


    }



    public void GetExp(float ex){
      if (!Tutorial){
        float coef = 1f - ((level*6f)/100f );
        if (coef < 0.4f) coef = 0.4f;
        Debug.Log(coef);
        exp += ex*coef;

        if (grandExp > 0) exp = 110;

        if (exp >= 100){
            exp = 0;
            level += 1;
            textLevel.GetComponent<Text>().text = "境阶 "+level;

            var sp = Instantiate(SkillPanel, Canvas.transform.position, SkillPanel.transform.rotation);
            sp.transform.parent = Canvas.transform;
            sp.transform.localScale = new Vector3(1,1,1);
            sp.transform.localPosition = new Vector3(0,0,0);
            sp.transform.localPosition = new Vector3(0,0,0);
        }

        levelProgress.GetComponent<LevelProgress>().SetFill(exp/100);
      }
    }

    public void SetKills(int n){
      numerKills += n;
      GameObject.Find("t_kills").GetComponent<Text>().text = numerKills + "";
    }
    public void SetPlayers(int n){
      numerPlayers += n;
      GameObject.Find("t_players").GetComponent<Text>().text = numerPlayers + "";
    }
    public void CheckAuto(){
        if ( PlayerPrefs.GetInt("Auto") == 1 ){
          Character.GetComponent<Controll>().AutoAttack = true;
          GameObject.Find("textAuto").GetComponent<Text>().text = "开";
          GameObject.Find("textAuto").GetComponent<Text>().color = new Color(0,1,0,1f);
          GameObject.Find("Textaaa").GetComponent<Text>().color = new Color(0,1,0,1f);
          GameObject.Find("ButtonAuto").GetComponent<Image>().color = new Color(0,1,0,1f);
        }else{
          Character.GetComponent<Controll>().AutoAttack = false;
          GameObject.Find("textAuto").GetComponent<Text>().text = "关";
          GameObject.Find("textAuto").GetComponent<Text>().color = new Color(1,0.25f,0,1f);
          GameObject.Find("Textaaa").GetComponent<Text>().color = new Color(1,0.25f,0,1f);
          GameObject.Find("ButtonAuto").GetComponent<Image>().color = new Color(1,0.25f,0,1f);
        }
    }

    // Update is called once per frame
    public void ButtonAutoAttack()
    {
        if (Character.GetComponent<Controll>().AutoAttack){
          PlayerPrefs.SetInt("Auto", 0);
        } else{
          PlayerPrefs.SetInt("Auto", 1);
        }

        CheckAuto();
    }

    public void ButtonFire()
    {
        if (Character) Character.GetComponent<Controll>().DoFire();
    }
}
