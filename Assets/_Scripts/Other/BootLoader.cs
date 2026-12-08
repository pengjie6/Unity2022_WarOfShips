using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 启动引导（独立脚本，不依赖场景里挂任何东西）。
///
/// 背景：firstScene 是纯 SDK 初始化场景，里面只有 AdManager 和一个空相机，
/// 既没有 Canvas 也没有任何代码把流程推进到主菜单，直接运行会永远停在相机的清屏色上。
///
/// 这个脚本通过 RuntimeInitializeOnLoadMethod 自动生效：
/// 只在「游戏启动时的第一个场景」是 firstScene 的情况下，等 AdManager 初始化完成后加载 Menu。
/// 之后任何场景里主动 LoadLevel("firstScene") 都不会被它拦截，不会造成来回跳场景。
///
/// 想临时关掉引导：把 Enable 改成 false 即可（或直接删掉本文件）。
/// </summary>
[DisallowMultipleComponent]
public class BootLoader : MonoBehaviour
{
    /// <summary>引导场景名（只在这个场景生效）</summary>
    public const string BootSceneName = "firstScene";

    /// <summary>引导完成后要进入的场景名</summary>
    public const string TargetSceneName = "Menu";

    /// <summary>总开关</summary>
    public static bool Enable = true;

    /// <summary>等待 AdManager 就绪的最长时间（秒），超时也会继续进主菜单</summary>
    private const float WaitAdManagerTimeout = 3f;

    // 防止同一次运行里重复引导（例如场景被重复加载）
    private static bool hasBooted;

    /// <summary>
    /// 关闭「进入 Play 模式不重载域」时静态变量残留的问题，
    /// 保证每次运行都能重新判断一次。
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        hasBooted = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoBoot()
    {
        if (!Enable || hasBooted)
        {
            return;
        }

        Scene active = SceneManager.GetActiveScene();
        if (!active.IsValid() || active.name != BootSceneName)
        {
            // 不是从 firstScene 启动（比如直接在编辑器里播放 Menu），什么都不做
            return;
        }

        hasBooted = true;

        GameObject runner = new GameObject("[BootLoader]");
        DontDestroyOnLoad(runner);
        runner.AddComponent<BootLoader>();
    }

    private IEnumerator Start()
    {
        Debug.Log($"[启动引导] 检测到启动场景 {BootSceneName}，等待 AdManager 就绪…");

        // 等 AdManager.Instance 可用（它在自己的 Awake 里赋值）
        float waited = 0f;
        while (AdManager.Instance == null && waited < WaitAdManagerTimeout)
        {
            waited += Time.unscaledDeltaTime;
            yield return null;
        }

        if (AdManager.Instance == null)
        {
            Debug.LogWarning($"[启动引导] 等待 AdManager 超时（{WaitAdManagerTimeout}s），仍然进入 {TargetSceneName}");
        }

        // 再等一帧，确保 AdManager.Start 里创建广告平台的动作已经执行完
        yield return null;

        if (!Application.CanStreamedLevelBeLoaded(TargetSceneName))
        {
            Debug.LogError($"[启动引导] 场景「{TargetSceneName}」没有加入 Build Settings，无法加载。" +
                           "请在 File > Build Settings 里把 Scenes/Menu.unity 勾选上。");
            yield break;
        }

        Debug.Log($"[启动引导] 加载场景 {TargetSceneName}");
        SceneManager.LoadScene(TargetSceneName);
    }
}
