using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 激励广告弹窗
/// </summary>
public class AdConfirm : MonoBehaviour
{
    private static AdConfirm instance;

    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnConfirm;
    [Tooltip("没有指定回调时（例如直接点 jiliBtn 打开本弹窗），看完激励视频默认奖励的铜钱数量")]
    [SerializeField] private int defaultRewardGold = 100;
    private Action onCompleted;

    public static void Show(Action callBack)
    {
        if (instance == null)
        {
            // 加载 AdConfirm 预制体
            GameObject prefab = Resources.Load<GameObject>("AdConfirm");
            if (prefab == null)
            {
                Debug.LogError("AdConfirm 预制体未找到，请确保其位于 Resources 文件夹中。");
                return;
            }

            // 实例化 AdConfirm
            GameObject adConfirmInstance = Instantiate(prefab);
            instance = adConfirmInstance.GetComponent<AdConfirm>();

            if (instance == null)
            {
                Debug.LogError("AdConfirm 脚本未附加到预制体上，请检查预制体设置。");
                Destroy(adConfirmInstance);
                return;
            }
        }

        // 设置回调并显示弹窗
        instance.onCompleted = callBack;
        instance.gameObject.SetActive(true);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        if (defaultRewardGold <= 0) defaultRewardGold = 100;
        //gameObject.SetActive(false);
        btnClose?.onClick.AddListener(this.OnClose);
        btnConfirm?.onClick.AddListener(this.OnConfirm);
    }


    private void OnClose()
    {
        this.gameObject.SetActive(false);
    }

    void OnConfirm()
    {
#if UNITY_EDITOR
        HandleCompleted();
        this.OnClose();
#else
        if (AdManager.Instance == null)
        {
            Debug.LogError("[广告] 场景里没有 AdManager，无法播放广告");
            OnAdError("广告服务未初始化");
            return;
        }
        AdManager.Instance.ShowRewardedVideoAd(OnAdWatched, OnAdError);
#endif
    }

    private void OnAdWatched()
    {
        Debug.Log("广告观看完成");
        HandleCompleted();
        OnClose();
    }

    /// <summary>
    /// 广告看完后的统一出口：有业务回调就交给业务，没有（例如从 jiliBtn 直接打开）
    /// 就发默认铜钱奖励，保证玩家看完广告一定拿得到东西。
    /// </summary>
    private void HandleCompleted()
    {
        if (onCompleted != null)
        {
            onCompleted.Invoke();
            return;
        }

        GrantDefaultGoldReward();
    }

    private void GrantDefaultGoldReward()
    {
        int gold = defaultRewardGold > 0 ? defaultRewardGold : 100;
        int total = PlayerPrefs.GetInt("Gold") + gold;
        PlayerPrefs.SetInt("Gold", total);
        PlayerPrefs.Save();

        Debug.Log($"[广告] 激励视频完成，发放铜钱 {gold}，当前共 {total}");

        // 刷新主菜单右上角的铜钱数字
        GameObject tGold = GameObject.Find("t_gold");
        if (tGold != null)
        {
            UnityEngine.UI.Text txt = tGold.GetComponent<UnityEngine.UI.Text>();
            if (txt != null) txt.text = total.ToString();
        }

        // 飘字提示
        GameObject info = GameObject.Find("InfoText");
        if (info != null)
        {
            InfoPlane plane = info.GetComponent<InfoPlane>();
            if (plane != null && plane.ColorTemplate != null && plane.ColorTemplate.Length > 0)
            {
                plane.ShowText("获得 " + gold + " 铜钱", 0);
            }
        }
    }

    private void OnAdError(string errorMessage)
    {
        Debug.LogError($"广告播放失败: {errorMessage}");
        // 加载 AdError 预制体
        GameObject adErrorPrefab = Resources.Load<GameObject>("AdError");
        if (adErrorPrefab != null)
        {
            // 实例化 AdError
            GameObject adErrorInstance = Instantiate(adErrorPrefab, transform.position, Quaternion.identity);
            // 1 秒后销毁实例
            Destroy(adErrorInstance, 1.5f);
        }
        else
        {
            Debug.LogError("AdError 预制体未找到，请确保其位于 Resources 文件夹中。");
        }
    }
}
