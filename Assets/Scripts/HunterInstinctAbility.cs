using UnityEngine;

[CreateAssetMenu(
    menuName = "Survivor/Special Abilities/Hunter Instinct",
    fileName = "HunterInstinct"
)]
public sealed class HunterInstinctAbility : SpecialAbilityData
{
    [Header("能力效果")]
    [SerializeField, Min(0f), Tooltip("所有武器的攻擊索敵範圍增加量。")]
    private float rangeBonus = 2f;

    [SerializeField, Min(0f), Tooltip("投射物速度增加百分比，例如 15 代表 15%。")]
    private float projectileSpeedBonusPercent = 15f;

    public override string Description =>
        $"攻擊索敵範圍 +{rangeBonus:0.##}，投射物速度 +{projectileSpeedBonusPercent:0.##}%";

    public override bool IsValid =>
        rangeBonus > 0f && projectileSpeedBonusPercent > 0f;

    public override bool TryApply(PlayerUpgradeStats stats)
    {
        if (!CanApply(stats)) return false;

        stats.IncreaseRange(rangeBonus);
        stats.IncreaseProjectileSpeed(projectileSpeedBonusPercent);
        return true;
    }
}
