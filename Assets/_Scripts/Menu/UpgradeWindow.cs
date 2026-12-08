using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeWindow : MonoBehaviour
{
    public GameObject t_from;
    public GameObject t_to;
    public GameObject ico;
    public GameObject price;

        public int vFrom;
        public int vCount;
        public string PrefName;
        public int Price;
        public int MaxLevel;
    // Start is called before the first frame update
    public void Fill()
    {
        t_from.GetComponent<Text>().text = vFrom + "";
        t_to.GetComponent<Text>().text = (vFrom + vCount) + "";
        price.GetComponent<Text>().text = Price + "";
    }

    // Update is called once per frame
    public void BuyThis()
    {


          if (  Price <= PlayerPrefs.GetInt("Gold") ){
            GameObject.Find("s_coins").GetComponent<AudioSource>().Play();
            GameObject.Find("MenuManager").GetComponent<MenuManager>().SetGold(-Price);
            vFrom += vCount;
            PlayerPrefs.SetInt(PrefName, PlayerPrefs.GetInt(PrefName) + vCount );
             Fill();


                     foreach (Transform tr in GameObject.Find("StatsShip").transform){
                        if (tr.name != "visual") tr.GetComponent<ButtonUpgrade>().Start();
                     }

               if ((PlayerPrefs.GetInt(PrefName)/vCount)>= MaxLevel || Price > PlayerPrefs.GetInt("Gold")){
                   CancelButton();
               }
          }else{
            GameObject.Find("MenuManager").GetComponent<AudioSource>().Play();
          }
    }


    public void CancelButton(){
      GameObject.Find("MenuManager").GetComponent<AudioSource>().Play();
      Destroy(this.gameObject);
    }
}
