using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgress : MonoBehaviour
{
    private float curFill;
    private float curFillStart;
    private float timer;
    // Start is called before the first frame update
    public void SetFill(float fl)
    {
        curFill = fl;
        curFillStart = GetComponent<Image>().fillAmount;
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
      if (timer <= 1){
        timer += Time.deltaTime*3;
        GetComponent<Image>().fillAmount = Mathf.Lerp(curFillStart, curFill, timer);
      }
    }
}
