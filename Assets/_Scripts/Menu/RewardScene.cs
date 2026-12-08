using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RewardScene : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GameObject.Find("t_kills").GetComponent<Text>().text = PlayerPrefs.GetInt("kills") + "";

        var pl = PlayerPrefs.GetInt("place");


                int goldRew = 1;
        if (pl > 1){
          Destroy (GameObject.Find("b_next"));
          goldRew = 5+(9-pl)*15;
          GameObject.Find("t_status").GetComponent<Text>().text = "落影";
        }else{
          Destroy (GameObject.Find("b_tryagain"));
          goldRew = 160;
        }

        PlayerPrefs.SetInt("Gold", PlayerPrefs.GetInt("Gold")+goldRew);
        GameObject.Find("t_place").GetComponent<Text>().text = pl + "";
        GameObject.Find("t_gold").GetComponent<Text>().text = goldRew + "";


    }

    // Update is called once per frame
    public void ButtonMainMenu()
    {
      GetComponent<AudioSource>().Play();
        Application.LoadLevel("Menu");
    }

    public void ButtonNext()
    {
      if (PlayerPrefs.GetInt("TutorMenu") == 0){
        Application.LoadLevel("Menu");
      }else{
        GetComponent<AudioSource>().Play();
        PlayerPrefs.SetInt("StartCounts", PlayerPrefs.GetInt("StartCounts")+1);
        if (PlayerPrefs.GetInt("StartCounts") > 3) PlayerPrefs.SetInt("StartCounts", 1);
        Application.LoadLevel(PlayerPrefs.GetInt("StartCounts") + "");
      }
    }
}
