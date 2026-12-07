using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Special Abilities/Orbit", fileName = "Orbit")]
public sealed class OrbitAbilityData : SpecialAbilityData
{
    [SerializeField, Min(0.1f)] private float radius = 3f;
    [SerializeField, Min(1f)] private float angularSpeed = 180f;
    public override string Description => $"投射物以半徑 {radius:0.#} 環繞玩家";
    public override bool IsValid => radius > 0f && angularSpeed > 0f;
    public override bool CanApply(PlayerUpgradeStats stats) => base.CanApply(stats) && stats.Abilities != null && stats.Abilities.CanAcquire(this);
    public override bool TryApply(PlayerUpgradeStats stats) => CanApply(stats) && stats.TryAcquireAbility(this);
    public override AbilityRuntime CreateRuntime() => new OrbitRuntime(radius, angularSpeed);

    private sealed class OrbitRuntime : AbilityRuntime
    {
        private readonly float radius, speed;
        private AbilityContext context;
        public OrbitRuntime(float radius, float speed) { this.radius = radius; this.speed = speed; }
        public override void Enable(AbilityContext value) { context = value; context.ProjectileSpawned += OnSpawn; }
        public override void Disable() { if (context != null) context.ProjectileSpawned -= OnSpawn; context = null; }
        private void OnSpawn(Projectile projectile) => projectile.SetMovement(new OrbitMovement(context.Player.transform, radius, speed));
    }

    private sealed class OrbitMovement : IProjectileMovement
    {
        private readonly Transform center;
        private readonly float radius, speed;
        private float angle, height;
        private bool originalGravity;
        public OrbitMovement(Transform center, float radius, float speed) { this.center = center; this.radius = radius; this.speed = speed; }
        public void Begin(Rigidbody body)
        {
            originalGravity = body.useGravity;
            body.useGravity = false;
            Vector3 offset = body.position - center.position;
            height = offset.y;
            angle = Mathf.Atan2(offset.z, offset.x);
            body.linearVelocity = Vector3.zero;
        }
        public void Step(Rigidbody body, float dt)
        {
            if (center == null) { body.linearVelocity = Vector3.zero; return; }
            angle += speed * Mathf.Deg2Rad * dt;
            Vector3 target = center.position + new Vector3(Mathf.Cos(angle)*radius, height, Mathf.Sin(angle)*radius);
            body.linearVelocity = (target - body.position) / dt;
        }
        public void End(Rigidbody body)
        {
            if (body == null) return;
            body.useGravity = originalGravity;
            body.linearVelocity = Vector3.zero;
        }
    }
}
