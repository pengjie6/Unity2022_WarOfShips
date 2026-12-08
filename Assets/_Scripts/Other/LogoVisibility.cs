using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 让主菜单 Logo 只在主菜单（MainScene 面板）显示。
/// 打开画舫 / 舟子 / 火炮等子界面、首次引导（Tutorial 下任一步骤激活）、
/// 以及关卡过场弹窗（MiniTutor）时自动隐藏，避免 Logo 压在其他界面上面。
/// 只切换 Image.enabled，不改变物体激活状态，不会影响任何现有逻辑。
/// </summary>
[DisallowMultipleComponent]
public class LogoVisibility : MonoBehaviour
{
    [Tooltip("主菜单根面板（Menu 场景里的 MainScene），留空则按名字自动查找")]
    public GameObject mainPanel;

    [Tooltip("主菜单面板名称，mainPanel 为空时使用")]
    public string mainPanelName = "MainScene";

    [Tooltip("全屏引导根物体名称；其下任一步骤激活时同样隐藏 Logo；留空则忽略")]
    public string tutorialRootName = "Tutorial";

    [Tooltip("过场弹窗名称前缀（SceneManager 切换前短暂显示），命中即隐藏 Logo")]
    public string overlayNamePrefix = "MiniTutor";

    [Tooltip("这些面板显示时隐藏 Logo（名字前缀匹配）。侧边栏、广告确认框等半透明弹窗")]
    public string[] hideWhenActive = new string[] { "cebianPanel", "AdConfirm" };

    Image logoImage;
    GameObject tutorialRoot;
    Transform canvasRoot;
    float nextFindTime;

    void Awake()
    {
        logoImage = GetComponent<Image>();
        canvasRoot = transform.parent;

        if (hideWhenActive == null || hideWhenActive.Length == 0)
            hideWhenActive = new string[] { "cebianPanel", "AdConfirm" };

        if (mainPanel == null && !string.IsNullOrEmpty(mainPanelName))
            mainPanel = GameObject.Find(mainPanelName);
        if (!string.IsNullOrEmpty(tutorialRootName))
            tutorialRoot = GameObject.Find(tutorialRootName);
    }

    void LateUpdate()
    {
        // 引导根物体可能延迟创建，低频补找一次
        if (tutorialRoot == null && !string.IsNullOrEmpty(tutorialRootName)
            && Time.unscaledTime >= nextFindTime)
        {
            nextFindTime = Time.unscaledTime + 1f;
            tutorialRoot = GameObject.Find(tutorialRootName);
        }

        bool show;
        if (mainPanel == null)
        {
            // 场景里找不到主菜单面板时，保持 Logo 原样显示，不干扰原有表现
            show = true;
        }
        else
        {
            show = mainPanel.activeInHierarchy && !TutorialRunning() && !OverlayShowing() && !NamedPanelShowing();
        }

        if (logoImage != null && logoImage.enabled != show)
            logoImage.enabled = show;
    }

    /// <summary>Tutorial 容器常驻激活，真正显示的是它下面被点亮的步骤对象。</summary>
    bool TutorialRunning()
    {
        if (tutorialRoot == null || !tutorialRoot.activeInHierarchy) return false;
        var tr = tutorialRoot.transform;
        for (int i = 0; i < tr.childCount; i++)
            if (tr.GetChild(i).gameObject.activeSelf) return true;
        return false;
    }

    /// <summary>侧边栏、广告确认框等弹窗显示时，Logo 也要让位（它们带半透明遮罩，只靠层级会让 Logo 透出来）。</summary>
    bool NamedPanelShowing()
    {
        if (canvasRoot == null || hideWhenActive == null) return false;

        for (int i = 0; i < canvasRoot.childCount; i++)
        {
            var child = canvasRoot.GetChild(i);
            if (!child.gameObject.activeInHierarchy) continue;

            for (int j = 0; j < hideWhenActive.Length; j++)
            {
                string n = hideWhenActive[j];
                if (string.IsNullOrEmpty(n)) continue;
                if (child.name.StartsWith(n)) return true;
            }
        }
        return false;
    }

    /// <summary>过场弹窗在运行时实例化到 Canvas 下，名字带 (Clone)。</summary>
    bool OverlayShowing()
    {
        if (canvasRoot == null || string.IsNullOrEmpty(overlayNamePrefix)) return false;
        for (int i = 0; i < canvasRoot.childCount; i++)
        {
            var child = canvasRoot.GetChild(i);
            if (child == transform) continue;
            if (child.gameObject.activeInHierarchy && child.name.StartsWith(overlayNamePrefix))
                return true;
        }
        return false;
    }
}
