using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonUpgrade : MonoBehaviour
{
    public string PrefName;
    public int Price;
            [Space]
    public int MaxLevel;
    public int numberPlus;

    private GameObject upgradeArrow;
    private GameObject bgPrice;
    private GameObject tPrice;
    private GameObject ico;
    private int FromV;
    // Start is called before the first frame update
    public void Start()
    {

      var gm = GameObject.Find("GameManager").GetComponent<GameManager>();
      var curShip = PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + PrefName);



      foreach (Transform tr in transform){
        if (tr.name == "t_count"){
          if (PrefName == "damage")  FromV = (int)(gm.ShipController.GetComponent<Controll>().damage + curShip);
          if (PrefName == "maxHp") FromV =  (int)(gm.ShipController.GetComponent<Controll>().maxHp + curShip) ;
          if (PrefName == "speed") FromV =  (int)(gm.ShipController.GetComponent<Controll>().speed + curShip);
          if (PrefName == "cannons"){
            MaxLevel = gm.skinShip[PlayerPrefs.GetInt("CurShips")].GetComponent<OnModelShip>().maxCannons;
            FromV = gm.ShipController.GetComponent<Controll>().cannons + curShip;
            if (FromV >  MaxLevel) FromV = MaxLevel;
            tr.GetComponent<Text>().text = FromV + " / " + MaxLevel;
          }

          if (PrefName == "cnippel"){
             MaxLevel = gm.skinShip[PlayerPrefs.GetInt("CurShips")].GetComponent<OnModelShip>().maxCnippel;
             FromV = gm.ShipController.GetComponent<Controll>().cnippelCount + curShip;
             if (FromV >  MaxLevel) FromV = MaxLevel;
             tr.GetComponent<Text>().text = FromV + " / " + MaxLevel;
           }
          if (PrefName == "backMine"){
             MaxLevel = gm.skinShip[PlayerPrefs.GetInt("CurShips")].GetComponent<OnModelShip>().maxBackMine;
             FromV = gm.ShipController.GetComponent<Controll>().backMineCount + curShip;
             if (FromV >  MaxLevel) FromV = MaxLevel;
             tr.GetComponent<Text>().text = FromV + " / " + MaxLevel;
          }

          if (PrefName != "cannons" && PrefName != "cnippel" && PrefName != "backMine") tr.GetComponent<Text>().text = FromV + "";
        }

          if (tr.name == "upgradeArrow") upgradeArrow = tr.gameObject;
          if (tr.name == "BgPrice") bgPrice = tr.gameObject;
          if (tr.name == "ico") ico = tr.gameObject;
          if (tr.name == "t_price"){ tPrice = tr.gameObject; tr.GetComponent<Text>().text = Price + "";}

        }



        if ((curShip/numberPlus)>= MaxLevel){
          //if (bgPrice) bgPrice.active = false;
          //if (tPrice) tPrice.active = false;
        }

    }

    void Update(){
              var curShip = PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + PrefName);
              if (PlayerPrefs.GetInt("Gold") < Price || (curShip/numberPlus) >= MaxLevel ){
                upgradeArrow.GetComponent<Image>().enabled = false;
                GetComponent<Button>().enabled = false;
              }else{
                upgradeArrow.GetComponent<Image>().enabled = true;
                GetComponent<Button>().enabled = true;
              }
    }

    // Update is called once per frame
    public void UpgradeThis()
    {
        Debug.Log(gameObject.name);
        var uws = Instantiate(GameObject.Find("MenuManager").GetComponent<MenuManager>().UpgradeWindow, GameObject.Find("Canvas").transform);
        uws.name = "UpgradeWindow";
        var uw = uws.GetComponent<UpgradeWindow>();

        uw.ico.GetComponent<Image>().sprite = ico.GetComponent<Image>().sprite;
        uw.Price = Price;
        uw.vFrom = FromV;
        uw.vCount = numberPlus;
        uw.MaxLevel = MaxLevel;


        uw.PrefName = "Ship" + PlayerPrefs.GetInt("CurShips") + PrefName;

        uw.Fill();

        GameObject.Find("MenuManager").GetComponent<AudioSource>().Play();
    }
}
