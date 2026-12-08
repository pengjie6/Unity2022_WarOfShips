using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class newLineText : MonoBehaviour
{
    void Update()
    {

        var TextScript = gameObject.GetComponent<Text>();
        var texts = TextScript.text.Replace("\\n","\n");
        texts = TextScript.text.Replace("*","\n");
        TextScript.text = texts;
        Destroy(this);
    }
}
