using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using TTSDK;
#endif

/// <summary>
/// 抖音小游戏埋点封装。
/// 用来替代原来的 AppMetrica（已从工程中移除），统一走抖音的 TT.ReportAnalytics。
///
/// 使用前需要在「抖音小程序管理后台 -> 数据分析 -> 事件管理」里新建同名事件，
/// 并把字段名（level_name / level_count / result 等）配置进去，否则上报的数据看不到。
/// </summary>
public static class TTAnalytics
{
    /// <summary>
    /// 通用事件上报。
    /// </summary>
    /// <param name="eventName">事件名（后台要先建好）</param>
    /// <param name="parameters">事件参数，null 表示只报事件本身</param>
    public static void Report(string eventName, Dictionary<string, object> parameters = null)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            TT.ReportAnalytics(eventName, parameters);
            Debug.Log($"[抖音埋点] {eventName} 已上报");
        }
        catch (Exception e)
        {
            // 埋点失败绝不能影响游戏流程
            Debug.LogWarning($"[抖音埋点] {eventName} 上报失败：{e.Message}");
        }
#else
        // 编辑器下只打日志，方便核对埋点时机
        Debug.Log($"[抖音埋点-编辑器] {eventName}");
#endif
    }

    /// <summary>关卡开始</summary>
    public static void LevelStart(int levelNumber, string levelName, int levelCount)
    {
        Report("level_start", new Dictionary<string, object>
        {
            { "level_number", levelNumber },
            { "level_name", levelName },
            { "level_count", levelCount },
        });
    }

    /// <summary>关卡结束</summary>
    public static void LevelFinish(int levelNumber, string levelName, int levelCount,
                                   string winlose, int progress, int timer, int continues)
    {
        Report("level_finish", new Dictionary<string, object>
        {
            { "level_number", levelNumber },
            { "level_name", levelName },
            { "level_count", levelCount },
            { "result", winlose },
            { "progress", progress },
            { "time", timer },
            { "continue", continues },
        });
    }

    /// <summary>皮肤解锁</summary>
    public static void SkinUnlock(string skinType, string skinName, string skinRarity, string unlockType)
    {
        Report("skin_unlock", new Dictionary<string, object>
        {
            { "skin_type", skinType },
            { "skin_name", skinName },
            { "skin_rarity", skinRarity },
            { "unlock_type", unlockType },
        });
    }

    /// <summary>新手引导步骤</summary>
    public static void Tutorial(string stepName)
    {
        Report("tutorial", new Dictionary<string, object>
        {
            { "step_name", stepName },
        });
    }
}
