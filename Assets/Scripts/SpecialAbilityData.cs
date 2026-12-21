using UnityEngine;

/// <summary>
/// 特殊能力的共用基底，沿用 UpgradeReward 流程。
/// 數值型能力由子類別套用；持續型能力可建立獨立的執行個體。
/// </summary>
public abstract class SpecialAbilityData : UpgradeReward
{
    /// <summary>能力參數是否有效。</summary>
    public abstract bool IsValid { get; }

    public override bool CanApply(PlayerUpgradeStats stats)
    {
        return base.CanApply(stats) && IsValid;
    }

    /// <summary>持續型能力可覆寫此方法建立執行個體；數值型能力不需要。</summary>
    public virtual AbilityRuntime CreateRuntime() => null;
}
