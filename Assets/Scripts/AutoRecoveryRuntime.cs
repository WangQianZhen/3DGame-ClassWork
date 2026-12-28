using UnityEngine;

public sealed class AutoRecoveryRuntime : AbilityRuntime
{
    private readonly float intervalSeconds;
    private readonly float recoveryRatio;
    private AbilityContext context;
    private float elapsedSeconds;

    public AutoRecoveryRuntime(float intervalSeconds, float recoveryPercent)
    {
        this.intervalSeconds = intervalSeconds;
        recoveryRatio = recoveryPercent / 100f;
    }

    public override void Enable(AbilityContext abilityContext)
    {
        Disable();
        context = abilityContext;
        elapsedSeconds = 0f;
        context.Tick += HandleTick;
    }

    public override void Disable()
    {
        if (context != null)
        {
            context.Tick -= HandleTick;
            context = null;
        }

        elapsedSeconds = 0f;
    }

    private void HandleTick(float deltaTime)
    {
        if (context == null || context.Player.IsDead)
        {
            return;
        }

        elapsedSeconds += deltaTime;
        while (elapsedSeconds >= intervalSeconds)
        {
            elapsedSeconds -= intervalSeconds;
            float healing = context.Player.MaxHealth * recoveryRatio;
            context.Player.Heal(healing);
        }
    }
}
