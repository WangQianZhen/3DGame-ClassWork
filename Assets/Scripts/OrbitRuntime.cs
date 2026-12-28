using UnityEngine;

public sealed class OrbitRuntime : AbilityRuntime
{
    private readonly int additionalSlots;
    private readonly float radius;
    private readonly float angularSpeed;
    private AbilityContext context;

    public OrbitRuntime(int additionalSlots, float radius, float angularSpeed, bool clockwise)
    {
        this.additionalSlots = additionalSlots;
        this.radius = radius;
        this.angularSpeed = clockwise ? angularSpeed : -angularSpeed;
    }

    public override void Enable(AbilityContext abilityContext)
    {
        Disable();
        context = abilityContext;
        context.ProjectileSpawned += HandleProjectileSpawned;

        PlayerUpgradeStats stats = context.Stats;
        int added = 0;
        if (stats != null)
        {
            while (added < additionalSlots && stats.TryAddWeaponSlot())
            {
                added++;
            }
        }

        Debug.Log($"環繞能力已啟用，新增武器槽位 {added}/{additionalSlots}。", context.Player);
    }

    public override void Disable()
    {
        if (context != null)
        {
            context.ProjectileSpawned -= HandleProjectileSpawned;
            context = null;
        }
    }

    private void HandleProjectileSpawned(Projectile projectile)
    {
        projectile.SetMovement(new OrbitProjectileMovement(
            context.Player.Transform, radius, angularSpeed * (context.Stats != null ? context.Stats.ProjectileSpeedMultiplier : 1f)));
    }
}
