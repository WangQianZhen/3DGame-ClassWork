using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Special Ability Reward", fileName = "AbilityReward")]
public sealed class SpecialAbilityReward : UpgradeReward
{
    [SerializeField] private SpecialAbilityData ability;
    public override string Description => ability != null ? ability.Description : "未設定能力";
    public override bool CanApply(PlayerUpgradeStats stats) => base.CanApply(stats) && ability != null && ability.CanApply(stats);
    public override bool TryApply(PlayerUpgradeStats stats) => CanApply(stats) && ability.TryApply(stats);
}
