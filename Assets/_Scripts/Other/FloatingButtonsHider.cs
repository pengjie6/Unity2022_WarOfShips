using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 浮动按钮遮挡治理：jiliBtn（激励按钮）和 cebianBtn（侧边栏按钮）
/// 只在主菜单时显示，打开子界面（画舫/舟子/火炮）或弹窗时自动隐藏。
///
/// 判定依据（与 MenuManager 的真实实现一致）：
/// 1. MenuManager.curMode == "Main" 才算主菜单。注意 Ships / Capitan 面板是常驻激活的，
///    只是打开时被移动位置、关闭时上移 9999，所以不能按 activeInHierarchy 判断；
/// 2. 弹窗类（cebianPanel / AdConfirm / MiniTutor / Tutorial）确实是 SetActive 切换，
///    按激活状态判断。
///
/// 通过 RuntimeInitializeOnLoadMethod 自动创建，不需要手动挂到场景里的任何物体上；
/// 目标按钮按名字查找，找不到（比如对局场景）就什么都不做，不影响任何现有逻辑。
/// </summary>
public class FloatingButtonsHider : MonoBehaviour
{
    /// <summary>需要被管理的浮动按钮名字（前缀匹配）</summary>
    static readonly string[] ButtonNames = new string[] { "jiliBtn", "cebianBtn" };

    /// <summary>SetActive 切换的弹窗，显示时浮动按钮让位（名字前缀匹配）</summary>
    static readonly string[] PanelPrefixes = new string[]
    {
        "cebianPanel", "AdConfirm",          // 半透明弹窗
        "MiniTutor",                         // 过场引导弹窗（运行时实例化，名字带 (Clone)）
    };

    /// <summary>全屏引导根物体；其下任一步骤激活时按钮让位</summary>
    const string TutorialRootName = "Tutorial";

    GameObject[] buttons;
    MenuManager menuManager;
    GameObject tutorialRoot;
    float nextFindTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        // 已有实例（DontDestroyOnLoad 跨场景存活）就不重复创建
        if (Object.FindObjectOfType<FloatingButtonsHider>() != null) return;

        var go = new GameObject("FloatingButtonsHider");
        DontDestroyOnLoad(go);
        go.AddComponent<FloatingButtonsHider>();
    }

    void Update()
    {
        // 目标可能晚于本物体出现（场景加载顺序、AdSDK 运行时实例化按钮），低频补找
        if ((buttons == null || menuManager == null) && Time.unscaledTime >= nextFindTime)
        {
            nextFindTime = Time.unscaledTime + 1f;
            FindTargets();
        }

        if (buttons == null) return;

        bool show = ShouldShow();
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == null) continue;   // 场景切换后引用失效，等补找
            if (buttons[i].activeSelf != show)
                buttons[i].SetActive(show);
        }
    }

    void FindTargets()
    {
        bool anyNew = false;
        if (buttons == null) buttons = new GameObject[ButtonNames.Length];

        for (int i = 0; i < ButtonNames.Length; i++)
        {
            if (buttons[i] != null) continue;
            var t = GameObject.Find(ButtonNames[i]);   // 只找得到激活的，失活后靠缓存引用
            if (t != null)
            {
                buttons[i] = t;
                anyNew = true;
            }
        }

        if (menuManager == null)
            menuManager = Object.FindObjectOfType<MenuManager>();

        if (tutorialRoot == null && !string.IsNullOrEmpty(TutorialRootName))
            tutorialRoot = GameObject.Find(TutorialRootName);
    }

    bool ShouldShow()
    {
        // 对局等没有 MenuManager 的场景：保持原样显示，不干扰游戏
        if (menuManager == null) return true;

        // 主菜单判定以 MenuManager.curMode 为准（Ships/Capitan 面板常驻激活，不能看 active）
        if (menuManager.curMode != "Main") return false;

        return !AnyPopupShowing();
    }

    /// <summary>SetActive 切换的弹窗是否正在显示</summary>
    bool AnyPopupShowing()
    {
        // 引导根物体是常驻容器，真正显示的是它下面被点亮的步骤
        if (tutorialRoot != null && tutorialRoot.activeInHierarchy)
        {
            var tr = tutorialRoot.transform;
            for (int i = 0; i < tr.childCount; i++)
                if (tr.GetChild(i).gameObject.activeSelf) return true;
        }

        // 扫场景根物体（AdConfirm / MiniTutor 运行时 Instantiate 到根节点，名字带 (Clone)）
        var scene = gameObject.scene;
        var roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i] == gameObject) continue;
            if (!roots[i].activeInHierarchy) continue;
            if (NameMatchesPopup(roots[i].name)) return true;
        }

        // 扫按钮所在 Canvas 的子物体（嵌套在 Canvas 下的面板）
        var canvasRoot = canvasRootOfButtons();
        if (canvasRoot != null)
        {
            for (int i = 0; i < canvasRoot.childCount; i++)
            {
                var child = canvasRoot.GetChild(i);
                if (!child.gameObject.activeInHierarchy) continue;
                if (IsManagedButton(child.name)) continue;
                if (NameMatchesPopup(child.name)) return true;
            }
        }
        return false;
    }

    static bool NameMatchesPopup(string name)
    {
        for (int j = 0; j < PanelPrefixes.Length; j++)
            if (!string.IsNullOrEmpty(PanelPrefixes[j])
                && name.StartsWith(PanelPrefixes[j])) return true;
        return false;
    }

    Transform canvasRootOfButtons()
    {
        for (int i = 0; i < buttons.Length; i++)
            if (buttons[i] != null && buttons[i].transform.parent != null)
                return buttons[i].transform.parent;
        return null;
    }

    static bool IsManagedButton(string name)
    {
        for (int i = 0; i < ButtonNames.Length; i++)
            if (name.StartsWith(ButtonNames[i])) return true;
        return false;
    }
}
