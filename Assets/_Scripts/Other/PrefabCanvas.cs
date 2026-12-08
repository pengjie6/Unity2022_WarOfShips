using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabCanvas : MonoBehaviour
{
    public GameObject MenuPlane;

    private GameObject menuPlane;
    // Start is called before the first frame update

    void Start(){
      MenuPlane.active = false;

    }


    public void ButtonPress(string str)
    {
      if (str == "ButtonHome"){
        // 点左上角「设置 / 返回」按钮时展示插屏（对局内唯一的暂停入口）
        var ad = AdManager.Instance;
        if (ad != null) ad.ShowInterstitialAd();

        MenuPlane.active = true;
        var mp = Instantiate(MenuPlane, MenuPlane.transform.position, MenuPlane.transform.rotation);
        mp.transform.parent = transform.parent.transform;
        mp.transform.localPosition = MenuPlane.transform.localPosition;
        mp.transform.localScale = MenuPlane.transform.localScale;
          mp.active = true;
        menuPlane = mp;

          MenuPlane.active = false;
      }
      if (str == "ButtonClose"){
        MenuPlane.active = false;
        Destroy(menuPlane);
      }
      if (str == "ButtonExit"){
        GameObject.Find("GameManager").GetComponent<GameManager>().leave = 1;
        GameObject.Find("GameManager").GetComponent<GameManager>().timerEnd = 2.51f;
      }
    }

}
