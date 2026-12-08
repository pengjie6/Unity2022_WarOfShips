using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetShipSettings : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        var ship = GetComponent<Controll>();

        ship.maxHp += PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + "maxHp");
        ship.speed += PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + "speed");
        ship.mobility = ship.speed;
        ship.cannons += PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + "cannons");
        if (PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + "cnippel") > 0){
           ship.cnippel = true;
           ship.cnippelCount += PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + "cannons");
         }
        if (PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + "backMine") > 0){
           ship.backMine = true;
           ship.backMineCount += PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + "backMine");
         }
        //ship.accuracy = 4;
        //ship.attackRange = 15;
        ship.damage += PlayerPrefs.GetInt("Ship" + PlayerPrefs.GetInt("CurShips") + "damage");
        //ship.attackDelay = 4;
        //ship.accuracy = 10;
        ship.bulletSpeed += (ship.speed/10f);
        if (ship.bulletSpeed < 0.9f) ship.bulletSpeed = 0.9f;

        ship.SetShipSkin(PlayerPrefs.GetInt("CurShips"));
        ship.SetCapitanSkin(PlayerPrefs.GetInt("CurCapitan"));


        Destroy(this);
    }

    /*    PREFS
        Cannons
        Cnippel
        BackMine


    */

    // Update is called once per frame
    void Update()
    {

    }
}
