using UnityEngine;

// Preserve this script's existing GUID and radius field while applying the
// teacher's orbit runtime, configurable direction and additional weapon slots.
[CreateAssetMenu(menuName = "Survivor/Special Abilities/Orbit", fileName = "Orbit")]
public sealed class OrbitAbilityData : SpecialAbilityData
{
    [SerializeField, Min(0)] private int additionalSlots = 4;
    [SerializeField, Min(0.01f)] private float radius = 3f;
    [SerializeField, Min(0.01f)] private float angularSpeed = 180f;
    [SerializeField] private bool clockwise = true;

    public int AdditionalSlots => additionalSlots;

    public override string Description => $"武器槽 +{additionalSlots}（受上限限制），新投射物環繞玩家。";
    public override bool IsValid => additionalSlots >= 0
        && radius > 0f && !float.IsNaN(radius) && !float.IsInfinity(radius)
        && angularSpeed > 0f && !float.IsNaN(angularSpeed) && !float.IsInfinity(angularSpeed);
    public override bool CanApply(PlayerUpgradeStats stats) =>
        base.CanApply(stats) && stats.Abilities != null && stats.Abilities.CanAcquire(this);
    public override bool TryApply(PlayerUpgradeStats stats) =>
        CanApply(stats) && stats.TryAcquireAbility(this);
    public override AbilityRuntime CreateRuntime() =>
        IsValid ? new OrbitRuntime(additionalSlots, radius, angularSpeed, clockwise) : null;
}
