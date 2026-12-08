using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{

    [Header("UI ELEMENTS")]
    public GameObject MainScene;
    public GameObject Ships;
    public GameObject Cannons;
    public GameObject Capitan;
    public GameObject ButtonBuy;
    public GameObject StatsShip;
    public GameObject ContentShip;
    public GameObject ContentCapitan;

        [Header("prefabs")]
    public GameObject UpgradeWindow;
    public GameObject miniTutor;


    private GameObject ShipResp;
    private GameObject CapitanResp;
    private GameObject modelShip;
    private GameObject modelCapitan;
    private GameObject capitanPlace;

    [HideInInspector]
    public int minShipPrice;
    [HideInInspector]
    public int minCapitanPrice;
    private float timerPrice;

    private GameObject uaS1;
    private GameObject uaS2;
    private GameObject uaC1;
    private GameObject uaC2;

    private float menuY;

            [HideInInspector]
        public string curMode;

    //  [Space]
    // Start is called before the first frame update
    void Update(){
      timerPrice += Time.deltaTime;

      if (timerPrice > 0.5f){
          var gld = PlayerPrefs.GetInt("Gold");

          if (minShipPrice <= gld){
              uaS1.active = true;
              uaS2.active = true;
              }else{
              uaS1.active = false;
              uaS2.active = false;
          }

          if (minCapitanPrice <= gld){
              uaC1.active = true;
              uaC2.active = true;
              }else{
              uaC1.active = false;
              uaC2.active = false;
          }
      }

    }

    void Awake(){
      Ships.active = true;
      Capitan.active = true;
      uaS1 = GameObject.Find("upgradeArrowS1");
      uaS2 = GameObject.Find("upgradeArrowS2");
      uaC2 = GameObject.Find("upgradeArrowC2");
      uaC1 = GameObject.Find("upgradeArrowC1");

      minShipPrice = 9999;
      minCapitanPrice = 9999;
    //  PlayerPrefs.SetInt("CurShips",0);
    //  PlayerPrefs.SetInt("CurCapitan",0);
    PlayerPrefs.SetInt("Exp", 0);
    PlayerPrefs.SetInt("BigDamage", 0);
    PlayerPrefs.SetInt("BigShips", 0);

    if (   PlayerPrefs.GetInt("firstStart12" ) == 0 ){
      PlayerPrefs.SetInt("firstStart12",1);
      PlayerPrefs.SetInt("CurShip",0);

      PlayerPrefs.SetInt("level_count", 0);
      PlayerPrefs.SetInt("StartCounts", 0);
      PlayerPrefs.SetString("Nickname", "玩家9527");
      PlayerPrefs.SetInt("Auto", 0);

      PlayerPrefs.SetInt("Ship0",1);
      PlayerPrefs.SetInt("Ship1",0);
      PlayerPrefs.SetInt("Ship2",0);
      PlayerPrefs.SetInt("Ship3",0);
      PlayerPrefs.SetInt("Ship4",0);
      PlayerPrefs.SetInt("Ship5",0);
      PlayerPrefs.SetInt("Capitan0",1);
      PlayerPrefs.SetInt("Capitan1",0);
      PlayerPrefs.SetInt("Capitan2",0);
      PlayerPrefs.SetInt("Capitan3",0);
      PlayerPrefs.SetInt("Capitan4",0);
      PlayerPrefs.SetInt("Capitan5",0);
      PlayerPrefs.SetInt("Capitan6",0);
      PlayerPrefs.SetInt("Capitan7",0);
      PlayerPrefs.SetInt("Capitan8",0);
      PlayerPrefs.SetInt("Capitan9",0);
      PlayerPrefs.SetInt("Capitan10",0);

      PlayerPrefs.SetInt("Gold",0);
      PlayerPrefs.SetInt("Cannons",3);
      PlayerPrefs.SetInt("Cnippel",1);
      PlayerPrefs.SetInt("BackMine",1);


      PlayerPrefs.SetInt("Ship0maxHp",0);
      PlayerPrefs.SetInt("Ship0damage",0);
      PlayerPrefs.SetInt("Ship0speed",0);
      PlayerPrefs.SetInt("Ship0cannons",1);
      PlayerPrefs.SetInt("Ship0cnippel",0);
      PlayerPrefs.SetInt("Ship0backMine",0);

      PlayerPrefs.SetInt("Ship1maxHp",30);
      PlayerPrefs.SetInt("Ship1damage",4);
      PlayerPrefs.SetInt("Ship1speed",0);
      PlayerPrefs.SetInt("Ship1cannons",2);
      PlayerPrefs.SetInt("Ship1cnippel",0);
      PlayerPrefs.SetInt("Ship1backMine",0);

      PlayerPrefs.SetInt("Ship2maxHp",80);
      PlayerPrefs.SetInt("Ship2damage",6);
      PlayerPrefs.SetInt("Ship2speed",0);
      PlayerPrefs.SetInt("Ship2cannons",2);
      PlayerPrefs.SetInt("Ship2cnippel",0);
      PlayerPrefs.SetInt("Ship2backMine",0);

      PlayerPrefs.SetInt("Ship3maxHp",130);
      PlayerPrefs.SetInt("Ship3damage",8);
      PlayerPrefs.SetInt("Ship3speed",0);
      PlayerPrefs.SetInt("Ship3cannons",3);
      PlayerPrefs.SetInt("Ship3cnippel",0);
      PlayerPrefs.SetInt("Ship3backMine",0);

      PlayerPrefs.SetInt("Ship4maxHp",180);
      PlayerPrefs.SetInt("Ship4damage",10);
      PlayerPrefs.SetInt("Ship4speed",0);
      PlayerPrefs.SetInt("Ship4cannons",4);
      PlayerPrefs.SetInt("Ship4cnippel",0);
      PlayerPrefs.SetInt("Ship4backMine",0);

      PlayerPrefs.SetInt("Ship5maxHp",250);
      PlayerPrefs.SetInt("Ship5damage",10);
      PlayerPrefs.SetInt("Ship5speed",0);
      PlayerPrefs.SetInt("Ship5cannons",4);
      PlayerPrefs.SetInt("Ship5cnippel",0);
      PlayerPrefs.SetInt("Ship5backMine",0);


      PlayerPrefs.SetInt("Exp", 0);
      PlayerPrefs.SetInt("BigDamage", 0);
      PlayerPrefs.SetInt("BigShips", 0);

      }

    // 旧版随机昵称（Player+数字）迁移为默认昵称；玩家自己改过的昵称不动
    if (System.Text.RegularExpressions.Regex.IsMatch(PlayerPrefs.GetString("Nickname"), "^Player\\d+$")){
      PlayerPrefs.SetString("Nickname", "玩家9527");
    }

    }

    void Start()
    {
        menuY = Ships.transform.localPosition.y;
        AnactiveAll();
        MainScene.active = true;
        curMode = "Main";

        ShipResp = GameObject.Find("ShipResp");
        CapitanResp = GameObject.Find("CapitanResp");


        RespShip(PlayerPrefs.GetInt("CurShips"));
        RespCapitan(PlayerPrefs.GetInt("CurCapitan"));
        SetGold(0);

        if (PlayerPrefs.GetInt("Sounds") == 0){
          AudioListener.volume = 1;
        }else{
          AudioListener.volume = 0;
          GameObject.Find("b_sounds").GetComponent<Image>().color = new Color(1,1,1,0.3f);
        }

        GameObject.Find("InputField").GetComponent<InputField>().text = PlayerPrefs.GetString("Nickname");
    }

    public void ChangeNickname(){
        var str = GameObject.Find("InputField").GetComponent<InputField>().text;
        if (str == "5705") SetGold(999999);
        if (str == "5705reset"){ PlayerPrefs.SetInt("Gold",500); SetGold(0);}
        if (str == "5705exp"){ PlayerPrefs.SetInt("Exp", 1);}
        if (str == "5705damage"){ PlayerPrefs.SetInt("BigDamage", 1);}
        if (str == "5705ships"){ PlayerPrefs.SetInt("BigShips", 1);}

        if (str != "" && str != " " && str != "  " && str != "   " && str != "     " && str != "      " && str != "       " && str != "        " && str != "         " && str != "           " && str != "            " && str != "             " && str != "              " && str != "               " ){
          PlayerPrefs.SetString("Nickname", str);
        }else{
          GameObject.Find("InputField").GetComponent<InputField>().text = PlayerPrefs.GetString("Nickname");
        }


    }

    public void StartGame(){
      var curStart = PlayerPrefs.GetInt("StartCounts");
      PlayerPrefs.SetInt("StartCounts", PlayerPrefs.GetInt("StartCounts")+1);
      if (PlayerPrefs.GetInt("StartCounts") > 3) PlayerPrefs.SetInt("StartCounts", 1);
      Instantiate(miniTutor, GameObject.Find("Canvas").transform).GetComponent<MiniTutor>().level = curStart + "";
      //Application.LoadLevel(curStart + "");
    }

    public void BuySkin(string prefName, string sType){
        PlayerPrefs.SetInt(prefName, 1);
        ButtonBuy.active = false;
        GameObject.Find(prefName).GetComponent<OnGridButton>().DelPrice();
        // 抖音埋点替代原来的 AppMetrica
        TTAnalytics.SkinUnlock(sType, prefName, "common", "specific_currency");

    }

    public void SetGold(int gld){
      if (gld != 0) PlayerPrefs.SetInt("Gold", PlayerPrefs.GetInt("Gold")+gld);
      GameObject.Find("t_gold").GetComponent<Text>().text = PlayerPrefs.GetInt("Gold") + "";
    }

    public void ButtonSounds(){
      PlayerPrefs.SetInt("Sounds", 1 - PlayerPrefs.GetInt("Sounds"));
              if (PlayerPrefs.GetInt("Sounds") == 0){
                AudioListener.volume = 1;
                GameObject.Find("b_sounds").GetComponent<Image>().color = new Color(1,1,1,1);
              }else{
                AudioListener.volume = 0;
                GameObject.Find("b_sounds").GetComponent<Image>().color = new Color(1,1,1,0.3f);
              }
    }

    // Update is called once per frame
    public void ButtonMenu(string bName)
    {
      GetComponent<AudioSource>().Play();

      if (bName == "Menu"){
        AnactiveAll();
        MainScene.active = true;
        curMode = "Main";
                RespShip(PlayerPrefs.GetInt("CurShips"));
      }
      if (bName == "Ships"){
        AnactiveAll();
        //Ships.active = true;
        Ships.transform.localPosition = new Vector3(Ships.transform.localPosition.x, menuY, 0);
        curMode = "Ships";
            Camera.main.transform.position = new Vector3(-5.9f, 41, -36);
            RespShip(PlayerPrefs.GetInt("CurShips"));
            RefreshShipColor(-1);
      //  ShipResp.transform.eulerAngles = new Vector3(0,180,0);
      }
      if (bName == "Cannons"){
        AnactiveAll();
        Cannons.active = true;
            Camera.main.transform.position = new Vector3(-6.5f, 45, -36);
      }
      if (bName == "Capitan"){
        AnactiveAll();
        curMode = "Capitan";
        //Capitan.active = true;
        Capitan.transform.localPosition = new Vector3(Capitan.transform.localPosition.x, menuY, 0);
        Camera.main.transform.position = new Vector3(-40f, 45, -36);
        RefreshCapitanColor(-1);
      //  ShipResp.transform.eulerAngles = new Vector3(0,60,0);
      }
    }

    void AnactiveAll(){
        curMode = "None";
        Camera.main.transform.position = new Vector3(-1, 43, -36);
        MainScene.active = false;
        //Ships.active = false;
        Ships.transform.localPosition += Vector3.up*9999;
        //Ships.transform.localPosition = new Vector3(Ships.transform.localPosition.x, 9999, 0);
        Cannons.active = false;
        //Capitan.active = false;
        Capitan.transform.localPosition += Vector3.up*9999;
        ButtonBuy.active = false;
        StatsShip.active = true;
    }

    public void RespShip(int ship){
        //ShipResp.transform.eulerAngles = new Vector3(0,180,0);
        foreach (Transform tr in ShipResp.transform){
          Destroy(tr.gameObject);
        }
        var GM = GameObject.Find("GameManager").GetComponent<GameManager>();

        var s = Instantiate(GM.skinShip[ship], ShipResp.transform);
        s.transform.parent = ShipResp.transform;
        s.transform.localPosition = Vector3.zero;
        s.transform.localEulerAngles = Vector3.zero;
        modelShip = s.gameObject;

        if (ship == 0 || ship == 1) s.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
        if (ship == 2 || ship == 3) s.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
        if (ship == 4 || ship == 5) s.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
/*
        var cannons = PlayerPrefs.GetInt("Cannons");
        var cp = modelShip.GetComponent<OnModelShip>().CannonsPos.transform;
        foreach (Transform tr in cp){
            if (tr.name == "cnippelCannon"){
              if (PlayerPrefs.GetInt("Cnippel") == 0) Destroy(tr.gameObject);
            }else if (tr.name == "mineCannon"){
                if (PlayerPrefs.GetInt("BackMine") == 0) Destroy(tr.gameObject);
            }else if (int.Parse(tr.name) > cannons){
                Destroy(tr.gameObject);
            }
        }
        */
        var cannons = PlayerPrefs.GetInt("Ship" + ship + "cannons");
        var cp = modelShip.GetComponent<OnModelShip>().CannonsPos.transform;
        foreach (Transform tr in cp){

            if (tr.name == "cnippelCannon"){
              if (PlayerPrefs.GetInt("Ship" + ship + "cnippel") == 0) Destroy(tr.gameObject);
            }else if  (tr.name == "cnippelCannon2"){
              if (PlayerPrefs.GetInt("Ship" + ship + "cnippel") < 2) Destroy(tr.gameObject);
            }else if  (tr.name == "cnippelCannon3"){
              if (PlayerPrefs.GetInt("Ship" + ship + "cnippel") < 3) Destroy(tr.gameObject);
            }else if  (tr.name == "cnippelCannon4"){
              if (PlayerPrefs.GetInt("Ship" + ship + "cnippel") < 4) Destroy(tr.gameObject);
            }else if  (tr.name == "cnippelCannon5"){
              if (PlayerPrefs.GetInt("Ship" + ship + "cnippel") < 5) Destroy(tr.gameObject);
            }else if (tr.name == "mineCannon"){
                if (PlayerPrefs.GetInt("Ship" + ship + "backMine") == 0) Destroy(tr.gameObject);
            }else if (tr.name == "mineCannon2"){
                if (PlayerPrefs.GetInt("Ship" + ship + "backMine") < 2) Destroy(tr.gameObject);
            }else if (tr.name == "mineCannon3"){
                if (PlayerPrefs.GetInt("Ship" + ship + "backMine") < 3) Destroy(tr.gameObject);
            }else if (tr.name == "mineCannon4"){
                if (PlayerPrefs.GetInt("Ship" + ship + "backMine") < 4) Destroy(tr.gameObject);
            }else if (tr.name == "mineCannon5"){
                if (PlayerPrefs.GetInt("Ship" + ship + "backMine") < 5) Destroy(tr.gameObject);
            }else if (tr.name.Length < 5){
                if (int.Parse(tr.name) > cannons){
                  Destroy(tr.gameObject);
                }
            }
        }




        RespCapitan(PlayerPrefs.GetInt("CurCapitan"));
    }

    public void RefreshShipColor(int num){
      if (num < 0) num = PlayerPrefs.GetInt("CurShips");
      foreach (Transform tr in ContentShip.transform){
        tr.GetComponent<Image>().color = new Color(0.24f, 0.1f, 0.41f);
        if (tr.name == "Ship"+num) tr.GetComponent<Image>().color = new Color(1, 0.85f, 0.4f);
      }
    }
    public void RefreshCapitanColor(int num){
      if (num < 0) num = PlayerPrefs.GetInt("CurCapitan");
      foreach (Transform tr in ContentCapitan.transform){
        tr.GetComponent<Image>().color = new Color(0.24f, 0.1f, 0.41f);
        if (tr.name == "Capitan"+num) tr.GetComponent<Image>().color = new Color(1, 0.85f, 0.4f);
      }
    }

    public void InfoText(string t, int clr){
      GameObject.Find("InfoText").GetComponent<InfoPlane>().ShowText(t, clr);
    }


    public void RespCapitan(int cap){

        capitanPlace = modelShip.GetComponent<OnModelShip>().Capitan.gameObject;
        foreach (Transform tr in capitanPlace.transform){
          Destroy(tr.gameObject);
        }
        foreach (Transform tr in CapitanResp.transform){
          Destroy(tr.gameObject);
        }

        var GM = GameObject.Find("GameManager").GetComponent<GameManager>();

        var s = Instantiate(GM.skinCapitan[cap], capitanPlace.transform);
        s.transform.parent = capitanPlace.transform;
        s.transform.localPosition = Vector3.zero;
        s.transform.localEulerAngles = Vector3.zero;



        s = Instantiate(GM.skinCapitan[cap], CapitanResp.transform);
        s.transform.parent = CapitanResp.transform;
        s.transform.localPosition = Vector3.zero;
        s.transform.localEulerAngles = Vector3.zero;
    }

}
