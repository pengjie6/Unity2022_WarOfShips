using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnModelShip : MonoBehaviour
{

      public int maxCannons;
      public int maxCnippel;
      public int maxBackMine;
  	[Space]
    public Sprite Icon;
    public int Price;
  	[Space]
    public GameObject CannonsPos;
    public Transform Capitan;
    public Transform cnippelCannon;
    public Transform cnippelCannon2;
    public Transform cnippelCannon3;
    public Transform cnippelCannon4;
    public Transform cnippelCannon5;
    public Transform mineCannon;
    public Transform mineCannon2;
    public Transform mineCannon3;
    public Transform mineCannon4;
    public Transform mineCannon5;
    public Transform c1;
    public Transform c2;
    public Transform c3;
    public Transform c4;
    public Transform c5;
    public Transform c6;
    public Transform c7;
    public Transform c8;
    public Transform c9;
    public Transform c10;
    // Start is called before the first frame update
    public void SetCannonsPos()
    {
        var contr = transform.parent.transform.parent.transform.GetComponent<Controll>();
        contr.maxCannons = maxCannons;
        contr.maxCnippel = maxCnippel;
        contr.maxBackMine = maxBackMine;

        contr.Capitan.transform.position = Capitan.transform.position;

        foreach (Transform tr in contr.Cannons.transform){
          if (tr.name == "cnippelCannon") tr.position = cnippelCannon.position;
          if (tr.name == "cnippelCannon2" && cnippelCannon2) tr.position = cnippelCannon2.position;
          if (tr.name == "cnippelCannon3" && cnippelCannon3) tr.position = cnippelCannon3.position;
          if (tr.name == "cnippelCannon4" && cnippelCannon4) tr.position = cnippelCannon4.position;
          if (tr.name == "cnippelCannon5" && cnippelCannon5) tr.position = cnippelCannon5.position;

          if (tr.name == "mineCannon") tr.position = mineCannon.position;
          if (tr.name == "mineCannon2" && mineCannon2) tr.position = mineCannon2.position;
          if (tr.name == "mineCannon3" && mineCannon3) tr.position = mineCannon3.position;
          if (tr.name == "mineCannon4" && mineCannon4) tr.position = mineCannon4.position;
          if (tr.name == "mineCannon5" && mineCannon5) tr.position = mineCannon5.position;

          if (tr.name == "1") tr.position = c1.position;
          if (tr.name == "2" && c2) tr.position = c2.position;
          if (tr.name == "3" && c3) tr.position = c3.position;
          if (tr.name == "4" && c4) tr.position = c4.position;
          if (tr.name == "5" && c5) tr.position = c5.position;
          if (tr.name == "6" && c6) tr.position = c6.position;
          if (tr.name == "7" && c7) tr.position = c7.position;
          if (tr.name == "8" && c8) tr.position = c8.position;
          if (tr.name == "9" && c9) tr.position = c9.position;
          if (tr.name == "10" && c10) tr.position = c10.position;
        }

        contr.Model = gameObject;

        Destroy(CannonsPos.gameObject);
        Destroy(Capitan.gameObject);
    }
}
