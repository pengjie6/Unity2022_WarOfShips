using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoBar : MonoBehaviour
{
    public GameObject hp;
    public GameObject atkDelay;
    public GameObject t_hp1;
    public GameObject t_hp2;
    public GameObject t_name1;
    public GameObject t_name2;
    public GameObject hpSprite;
    public GameObject slowIco;

    private float MaxHp;
    private bool Bot;

    private float coef;
    private float atkDelayCoef;
    private float atkDelayScl;
    private float atkDelayTime;

    private GameObject parnt;
    private Controll parntCtrl;
    private GameManager gm;
    private bool cooldownHidden;

    private SpriteRenderer hpSr;
    private int appliedTeam = -1;   // -1 未定色，0 自己，1 敌人
    // Start is called before the first frame update
    void Awake()
    {
        parnt = transform.parent.transform.gameObject;
        transform.parent = null;
        parntCtrl = parnt.GetComponent<Controll>();
        parntCtrl.infoBar = gameObject;

        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj != null) gm = gmObj.GetComponent<GameManager>();

        // 敌人是在 Instantiate 之后才被 GameManager 置 Bot = true 的，
        // 所以 Awake 里读到的值一定还是 false，真正判定交给 Update 里的 SyncTeam 持续校正。
        Bot = parntCtrl.Bot;
        if (Bot) HideCooldown();

        ApplyFactionColor();
    }

    // 敌人的血条下面不显示冷却条
    void HideCooldown()
    {
        if (cooldownHidden || atkDelay == null) return;
        atkDelay.transform.parent.transform.localPosition += Vector3.up * 999;
        cooldownHidden = true;
    }

    // 是否敌人：优先跟「玩家正在操控的那条船」直接比对，其次才看 Controll.Bot
    bool IsEnemy()
    {
        if (gm != null && gm.Character != null) return parnt != gm.Character;
        if (parntCtrl != null) return parntCtrl.Bot;
        return false;
    }

    // 每帧确认阵营（Bot / Character 都可能晚于 Awake 才被赋值）
    void SyncTeam()
    {
        int team = IsEnemy() ? 1 : 0;
        if (team == appliedTeam) return;

        Bot = team == 1;
        if (Bot) HideCooldown();
        ApplyFactionColor();

        Debug.Log("[InfoBar] " + (Bot ? "敌人→红色" : "自己→绿色") + " / " + (parnt != null ? parnt.name : "?"));
    }

    // 自己=绿，敌人=红
    void ApplyFactionColor()
    {
        if (hpSr == null && hpSprite != null) hpSr = hpSprite.GetComponent<SpriteRenderer>();
        if (hpSr == null)
        {
            // 兜底：万一 hpSprite 没挂上，直接找填充层
            foreach (Transform tr in GetComponentsInChildren<Transform>(true))
            {
                if (tr.name == "hp_pic")
                {
                    hpSr = tr.GetComponent<SpriteRenderer>();
                    if (hpSr != null) break;
                }
            }
        }
        if (hpSr == null) return;

        if (Bot) hpSr.color = new Color(1, 0.16f, 0.16f);
        else hpSr.color = new Color(0.18f, 1, 0.32f);

        appliedTeam = Bot ? 1 : 0;
    }

    // Update is called once per frame
    void Update()
    {
        // 阵营判定必须读实时值，缓存下来的 Bot 在 Awake 时永远是 false
        SyncTeam();

        if (parnt){
          transform.position = parnt.transform.position;

          if (parnt.GetComponent<Controll>().slowEffectTime > 0){
              slowIco.transform.localPosition = Vector3.zero;
          }else{
            slowIco.transform.localPosition = Vector3.up*999;
          }

        }else{
          Destroy(gameObject);
        }

        if (!Bot){
            if (atkDelayScl < atkDelayTime){
              atkDelayScl += Time.deltaTime;
              if (atkDelayScl > atkDelayTime) atkDelayScl = atkDelayTime;

              atkDelay.transform.localScale = new Vector3(atkDelayCoef * atkDelayScl, atkDelay.transform.localScale.y, atkDelay.transform.localScale.z);
            }
        }
    }



    public void SetHp(float maxHp, float curHp){
      if (coef == 0 || MaxHp != maxHp){
          coef = 1/maxHp;
          MaxHp = maxHp;
      }

      t_hp1.GetComponent<TextMesh>().text = (int)curHp+"";
      t_hp2.GetComponent<TextMesh>().text = (int)curHp+"";

      float scl = curHp * coef;
      hp.transform.localScale = new Vector3(scl, hp.transform.localScale.y, hp.transform.localScale.z);

      // 血条颜色只按阵营区分：自己=绿，敌人=红，不再随血量变色
      ApplyFactionColor();
    }

    public void SetAttackDelay(float Delays){
          atkDelayCoef = 1/Delays;
          atkDelayScl = 0;
          atkDelayTime = Delays;
    }

    public string RandomNickname(){
      string str = "";

      string names = "青汐,白鹭,烟舟,竹影,荷风,远山,浮光,沉璧,柳岸,秋水,空翠,微澜,栖霞,浅碧,听雨,观澜,叠翠,汀兰,寒山,闲云,澄心,疏影,横斜,晚照,归鸿,残荷,菱歌,烟波,钓雪,松风,石泉,幽篁,明月,清辉,素秋,霜华,碧落,流萤,汀洲,孤屿,画桥,曲水,兰亭,南浦,西泠,断桥,苏堤,白堤,孤山,青汐2,白鹭2,烟舟2,竹影2,荷风2,远山2,浮光2,沉璧2,柳岸2,秋水2,空翠2,微澜2,栖霞2,浅碧2,听雨2,观澜2,叠翠2,汀兰2,寒山2,闲云2,澄心2,疏影2,横斜2,晚照2,归鸿2,残荷2,菱歌2,烟波2,钓雪2,松风2,石泉2,幽篁2,明月2,清辉2,素秋2,霜华2,碧落2,流萤2,汀洲2,孤屿2,画桥2,曲水2,兰亭2,南浦2,西泠2,断桥2,苏堤2,白堤2,孤山2,青汐3,白鹭3,烟舟3,竹影3,荷风3,远山3,浮光3,沉璧3,柳岸3,秋水3,空翠3,微澜3,栖霞3,浅碧3,听雨3,观澜3,叠翠3,汀兰3,寒山3,闲云3,澄心3,疏影3,横斜3,晚照3,归鸿3,残荷3,菱歌3,烟波3,钓雪3,松风3,石泉3,幽篁3,明月3,清辉3,素秋3,霜华3,碧落3,流萤3,汀洲3,孤屿3,画桥3,曲水3,兰亭3,南浦3,西泠3,断桥3,苏堤3,白堤3,孤山3,青汐4,白鹭4,烟舟4,竹影4,荷风4,远山4,浮光4,沉璧4,柳岸4,秋水4,空翠4,微澜4,栖霞4,浅碧4,听雨4,观澜4,叠翠4,汀兰4,寒山4,闲云4,澄心4,疏影4,横斜4,晚照4,归鸿4,残荷4,菱歌4,烟波4,钓雪4,松风4,石泉4,幽篁4,明月4,清辉4,素秋4,霜华4,碧落4,流萤4,汀洲4,孤屿4,画桥4,曲水4,兰亭4,南浦4,西泠4,断桥4,苏堤4,白堤4,孤山4,青汐5,白鹭5,烟舟5,竹影5,荷风5,远山5,浮光5,沉璧5,柳岸5,秋水5,空翠5,微澜5,栖霞5,浅碧5,听雨5,观澜5,叠翠5,汀兰5,寒山5,闲云5,澄心5,疏影5,横斜5,晚照5";
  		int rnd = Random.Range(0, 5);
  		string[] selectedName = names.Split(char.Parse(","));

  		if (rnd == 0)
  		{
  			rnd = Random.Range(113111, 983409);
  			str = "Player#"+rnd;
  		}
  		else
  		{
  			str = selectedName[Random.Range(0, selectedName.Length)];
  		}


      //setNick(str);
      return str;
    }

    public void setNick(string str){
          t_name1.GetComponent<TextMesh>().text = str+"";
          t_name2.GetComponent<TextMesh>().text = str+"";

    }


}
