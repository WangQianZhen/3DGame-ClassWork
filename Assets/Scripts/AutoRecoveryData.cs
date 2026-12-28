using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Abilities/Auto Recovery")]
public sealed class AutoRecoveryData : SpecialAbilityData
{
    [SerializeField, Min(0.01f)]
    private float intervalSeconds = 5f;

    [SerializeField, Range(0f, 100f)]
    private float recoveryPercent = 5f;

    public float RecoveryPercent => recoveryPercent;

    public override string Description =>
        $"每 {intervalSeconds:0.##} 秒恢復最大生命值的 {recoveryPercent:0.##}%";

    public override bool IsValid =>
        intervalSeconds >= 0.01f && !float.IsNaN(intervalSeconds) && !float.IsInfinity(intervalSeconds)
        && recoveryPercent > 0f && recoveryPercent <= 100f && !float.IsNaN(recoveryPercent) && !float.IsInfinity(recoveryPercent);

    public override bool CanApply(PlayerUpgradeStats stats) =>
        base.CanApply(stats) && stats.Abilities != null && stats.Abilities.CanAcquire(this);

    public override bool TryApply(PlayerUpgradeStats stats) =>
        CanApply(stats) && stats.TryAcquireAbility(this);

    public override AbilityRuntime CreateRuntime() =>
        IsValid ? new AutoRecoveryRuntime(intervalSeconds, recoveryPercent) : null;
}
