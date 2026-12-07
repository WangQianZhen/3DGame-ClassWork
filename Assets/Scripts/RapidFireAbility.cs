using UnityEngine;

[CreateAssetMenu(
    menuName = "Survivor/Special Abilities/Rapid Fire",
    fileName = "RapidFire"
)]
public sealed class RapidFireAbility : SpecialAbilityData
{
    [Header("能力效果")]
    [SerializeField, Min(0f), Tooltip("投射物傷害固定增加量。")]
    private float damageBonus = 2f;

    [SerializeField, Min(0f), Tooltip("攻擊間隔縮短百分比，例如 10 代表縮短 10%。必須小於 100%。")]
    private float attackIntervalReductionPercent = 10f;

    public override string Description =>
        $"投射物傷害 +{damageBonus:0.##}，攻擊間隔 -{attackIntervalReductionPercent:0.##}%";

    public override bool IsValid =>
        damageBonus > 0f &&
        attackIntervalReductionPercent > 0f &&
        attackIntervalReductionPercent < 100f;

    public override bool CanApply(PlayerUpgradeStats stats)
    {
        return base.CanApply(stats) &&
               stats.CanIncreaseAttackSpeed;
    }

    public override bool TryApply(PlayerUpgradeStats stats)
    {
        if (!CanApply(stats)) return false;

        stats.IncreaseDamage(damageBonus);
        stats.IncreaseAttackSpeed(attackIntervalReductionPercent);
        return true;
    }
}
