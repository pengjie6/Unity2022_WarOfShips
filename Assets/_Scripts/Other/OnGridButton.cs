using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OnGridButton : MonoBehaviour
{

    public GameObject Icon;
    public GameObject Price;
    public GameObject CannonPanel;
    public GameObject MaxCannon;
    [HideInInspector]
    public int price;
    [HideInInspector]
    public Sprite icon;
    [HideInInspector]
    public bool Ship;
    [HideInInspector]
    public bool Capitan;
    [HideInInspector]
    public int Num;
    [HideInInspector]
    public string prefName;

    private bool buy;

    private float timer;

    
    // Start is called before the first frame update
    public void SetButtonElements(string PrefName, int num)
    {
      Num = num;
      prefName = PrefName;
      Icon.GetComponent<Image>().sprite = icon;
      Price.GetComponent<Text>().text = price + "";
        if (PlayerPrefs.GetInt(PrefName) == 1){
          Destroy(Price.transform.parent.gameObject);
          buy = true;
        }

      if (transform.parent.name == "ContentShip"){
        MaxCannon.GetComponent<Text>().text = GameObject.Find("GameManager").GetComponent<GameManager>().skinShip[Num].GetComponent<OnModelShip>().maxCannons + "";

      }else{
        CannonPanel.active = false;
      }
    }

    void Update(){
      timer += Time.deltaTime;
      if (timer > 0.5f){
        if (Ship && !buy){
          if ( GameObject.Find("MenuManager").GetComponent<MenuManager>().minShipPrice > price){
            GameObject.Find("MenuManager").GetComponent<MenuManager>().minShipPrice = price;
          }
        }

        if (Capitan && !buy){
          if ( GameObject.Find("MenuManager").GetComponent<MenuManager>().minCapitanPrice > price){
            GameObject.Find("MenuManager").GetComponent<MenuManager>().minCapitanPrice = price;
          }
        }
      }
    }

    public void DelPrice(){
      if (Ship)GameObject.Find("MenuManager").GetComponent<MenuManager>().minShipPrice = 9999;
      if (Capitan)GameObject.Find("MenuManager").GetComponent<MenuManager>().minCapitanPrice = 9999;

      Destroy(Price.transform.parent.gameObject);
      buy = true;
      if (Ship){
        PlayerPrefs.SetInt("CurShips", Num);

        var ss = GameObject.Find("MenuManager").GetComponent<MenuManager>().StatsShip;
        ss.active = true;
        foreach (Transform tr in ss.transform){
          if (tr.name != "visual") tr.GetComponent<ButtonUpgrade>().Start();
        }

      }
      if (Capitan) PlayerPrefs.SetInt("CurCapitan", Num);
    }

    // Update is called once per frame
    public void ButtonPress()
    {
      GameObject.Find("MenuManager").GetComponent<AudioSource>().Play();

      if (Ship){
        GameObject.Find("MenuManager").GetComponent<MenuManager>().RespShip(Num);
        GameObject.Find("MenuManager").GetComponent<MenuManager>().RefreshShipColor(Num);
        if (buy) PlayerPrefs.SetInt("CurShips", Num);

      }
      if (Capitan){
        GameObject.Find("MenuManager").GetComponent<MenuManager>().RespCapitan(Num);
        GameObject.Find("MenuManager").GetComponent<MenuManager>().RefreshCapitanColor(Num);
        if (buy) PlayerPrefs.SetInt("CurCapitan", Num);
      }

      var mm = GameObject.Find("MenuManager").GetComponent<MenuManager>();
      if (PlayerPrefs.GetInt(prefName) == 0){
        mm.ButtonBuy.active = true;
        if (Ship) mm.StatsShip.active = false;
        mm.ButtonBuy.GetComponent<ButtonBuy>().PrefName = prefName;
        mm.ButtonBuy.GetComponent<ButtonBuy>().Price = price;
        if (Ship) mm.ButtonBuy.GetComponent<ButtonBuy>().skin_name = "ship";
        if (Capitan) mm.ButtonBuy.GetComponent<ButtonBuy>().skin_name = "capitan";
        mm.ButtonBuy.GetComponent<ButtonBuy>().SetPrice();


      }else{
        mm.ButtonBuy.active = false;
        if (Ship){
           mm.StatsShip.active = true;
           foreach (Transform tr in mm.StatsShip.transform){
             if (tr.name != "visual") tr.GetComponent<ButtonUpgrade>().Start();
           }
         }
      }
    }
}
