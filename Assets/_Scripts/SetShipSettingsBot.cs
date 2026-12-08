using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetShipSettingsBot : MonoBehaviour
{
    // Start is called before the first frame update

    void Awake()
    {

      var numStart = PlayerPrefs.GetInt("StartCounts");
        var ship = GetComponent<Controll>();
        var GameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        var hero = GameManager.Character.GetComponent<Controll>();
      var lvl_count = PlayerPrefs.GetInt("level_count");
      int connon_lvl = 0;
        if (lvl_count > 5) connon_lvl = 1;
        if (lvl_count > 10) connon_lvl = 2;
      float coef_lvl = 0.5f + (lvl_count/40);
      float coef_lvl2 = 2f - (lvl_count/20);
        if (coef_lvl>1) coef_lvl = 1;
        if (coef_lvl2<1) coef_lvl2 = 1;

        ship.maxHp = hero.maxHp + Random.Range(-hero.maxHp/3, (hero.maxHp/4)*coef_lvl);
        var cano = ship.cannons+2;
        ship.cannons = Random.Range(2, hero.cannons+connon_lvl);
        ship.cnippel = (Random.value > 0.5f);
        if (ship.cnippel) ship.cnippelCount = Random.Range(1,6);

        ship.backMine = (Random.value > 0.5f);
        if (ship.backMine) ship.backMineCount = Random.Range(1,6);
        ship.accuracy = hero.accuracy + Random.Range(-hero.accuracy/3, (hero.accuracy/4)*coef_lvl);
        ship.damage = (hero.damage + Random.Range(-hero.damage/2, hero.damage/10))*coef_lvl;
        ship.attackDelay = (hero.attackDelay + Random.Range(hero.attackDelay*0.8f, hero.attackDelay*0.2f))*coef_lvl2;
        //ship.speed = hero.speed + Random.Range(-hero.speed/6, hero.speed/6);
        ship.speed = hero.speed - Random.Range(hero.speed/(5f+coef_lvl), hero.speed/(0.8f+coef_lvl));
        ship.mobility = hero.mobility + Random.Range(-hero.mobility/3, hero.mobility/(8*coef_lvl));
        ship.attackRange = hero.attackRange + Random.Range(-hero.attackRange/4*coef_lvl, hero.attackRange/4);
        ship.bulletSpeed = hero.bulletSpeed - Random.Range(hero.bulletSpeed*0.21f, hero.bulletSpeed*0.35f);

        var heroCur = PlayerPrefs.GetInt("CurShips");
        heroCur = Random.Range(0, heroCur+4);
          if (numStart < 4){
              if (heroCur > 1 && GameManager.numBigShips < 4){
                 GameManager.numBigShips +=1;
               }else{
                 heroCur = Random.Range(0,2);
               }
          }


          if (PlayerPrefs.GetInt("BigShips") != 0){
            heroCur = Random.Range(2,7);
          }

        if (heroCur >= GameManager.skinShip.Length) heroCur = GameManager.skinShip.Length-1;
        ship.SetShipSkin(heroCur);
        ship.SetCapitanSkin(Random.Range(0,GameManager.skinCapitan.Length));


                if (PlayerPrefs.GetInt("BigDamage") != 0){
                  ship.maxHp *= 3;
                  ship.damage *= 1.2f;
                }

        Destroy(this);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
