using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonBuy : MonoBehaviour
{
    public GameObject textPrice;
    public string PrefName;
    public string skin_name;
    public int Price;
    // Start is called before the first frame update
    public void TryBuy()
    {
        if ( PlayerPrefs.GetInt("Gold") >= Price){
          GameObject.Find("s_coins").GetComponent<AudioSource>().Play();
          GameObject.Find("MenuManager").GetComponent<MenuManager>().BuySkin(PrefName, skin_name);
          GameObject.Find("MenuManager").GetComponent<MenuManager>().SetGold(-Price);
        }else{
          GameObject.Find("MenuManager").GetComponent<AudioSource>().Play();
          GameObject.Find("MenuManager").GetComponent<MenuManager>().InfoText("NOT ENOUGH MONEY", 0);

        }
    }

    public void SetPrice(){
          textPrice.GetComponent<Text>().text = Price + "";
    }

    // Update is called once per frame
    void Update()
    {

    }
}
