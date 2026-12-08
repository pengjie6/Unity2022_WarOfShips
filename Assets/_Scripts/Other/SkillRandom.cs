using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillRandom : MonoBehaviour
{
  public GameObject skillPic;
  public GameObject skillText;
  public int numSkill;


        private Sprite[] SkillIco;
        private string[] skillDescription;
      private int maxSkills;
      private GameObject sklObj;


    void Start()
    {


    }

    public int SetSkill(){
      sklObj = transform.parent.transform.gameObject;
      SkillIco = sklObj.GetComponent<SkillPanel>().SkillIco;
      skillDescription = sklObj.GetComponent<SkillPanel>().skillText;

      maxSkills = SkillIco.Length;


      int rndOk = -1;
      int minRnd = 0;
      int numShot = GameObject.Find("GameManager").GetComponent<GameManager>().Character.GetComponent<Controll>().numberShots;
      if ( numShot == 2 ) minRnd = 1;
      if ( numShot > 2 ) minRnd = 2;

      var SkillNumComp = sklObj.GetComponent<SkillPanel>().SkillNum;

      int rnd = 0;
      rnd = Random.Range( minRnd, maxSkills);


      if ( numShot == 1 && rnd == 1 ) rnd = 0;

      skillPic.GetComponent<Image>().sprite = SkillIco[rnd];
      skillText.GetComponent<Text>().text = skillDescription[rnd];
      numSkill = rnd;

      return rnd;
    }

    public void ButtonPressed(){
      sklObj.GetComponent<SkillPanel>().SkillEffect(numSkill);
    }
}
