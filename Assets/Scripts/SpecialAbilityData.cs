using UnityEngine;

/// <summary>
/// 被動型特殊能力的共用基底。
/// 沿用既有 UpgradeReward 流程；每次取得時由子類別套用效果。
/// 不記錄是否曾經取得，因此同一能力可以重複取得並累加。
/// </summary>
public abstract class SpecialAbilityData : UpgradeReward
{
    /// <summary>能力參數是否有效。</summary>
    public abstract bool IsValid { get; }
    public virtual AbilityRuntime CreateRuntime() => null;

    public override bool CanApply(PlayerUpgradeStats stats)
    {
        return base.CanApply(stats) && IsValid;
    }
}
