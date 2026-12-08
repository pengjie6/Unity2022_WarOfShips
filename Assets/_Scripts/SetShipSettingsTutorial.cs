using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetShipSettingsTutorial : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        var ship = GetComponent<Controll>();

        ship.maxHp = 65;

        ship.cannons = 0;
        ship.cnippel = false;
        ship.backMine = false;
        ship.accuracy = 10;
        ship.damage = 0;
        ship.attackDelay = 9999f;
        //ship.speed = hero.speed + Random.Range(-hero.speed/6, hero.speed/6);
        ship.speed = 1.5f;
        ship.mobility = 6f;
        ship.attackRange = 15;

        ship.SetShipSkin(2);
        ship.SetCapitanSkin(Random.Range(0,GameObject.Find("GameManager").GetComponent<GameManager>().skinCapitan.Length));

        Destroy(this);

    }
}
