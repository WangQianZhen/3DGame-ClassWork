using System;
using UnityEngine;

public sealed class AbilityContext
{
    public PlayerUnit Player { get; }
    public PlayerUpgradeStats Stats { get; }
    public event Action<float> Tick;
    public event Func<float, float> IncomingDamage;
    public event Action<Projectile> ProjectileSpawned;
    public event Action<EnemyUnit, float, bool> DamageDealt;
    public AbilityContext(PlayerUnit player, PlayerUpgradeStats stats)
    { Player = player; Stats = stats; }
    internal void Advance(float dt) => Tick?.Invoke(dt);
    internal float ModifyDamage(float damage)
    {
        if (IncomingDamage != null)
            foreach (Func<float,float> modifier in IncomingDamage.GetInvocationList())
                damage = Mathf.Max(0f, modifier(damage));
        return damage;
    }
    internal void Spawned(Projectile projectile) => ProjectileSpawned?.Invoke(projectile);
    internal void Hit(EnemyUnit enemy, float damage, bool killed) => DamageDealt?.Invoke(enemy, damage, killed);
}
