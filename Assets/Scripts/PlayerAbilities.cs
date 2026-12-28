using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerUnit))]
public sealed class PlayerAbilities : MonoBehaviour
{
    private readonly Dictionary<System.Type, AbilityRuntime> active = new();
    private AbilityContext context;
    public AbilityContext Context => context ??= new AbilityContext(GetComponent<PlayerUnit>(), GetComponent<PlayerUpgradeStats>());
    public bool CanAcquire(SpecialAbilityData data) => isActiveAndEnabled && !Context.Player.IsDead && data != null && data.IsValid && !active.ContainsKey(data.GetType());
    public bool TryAcquire(SpecialAbilityData data)
    {
        if (!CanAcquire(data)) return false;
        var runtime = data.CreateRuntime();
        if (runtime == null) return false;
        runtime.Enable(Context);
        active.Add(data.GetType(), runtime);
        return true;
    }
    private void OnEnable() => Context.Player.Died += OnDeath;
    private void OnDisable()
    {
        Context.Player.Died -= OnDeath;
        Clear();
    }
    private void OnDeath(PlayerUnit player) => Clear();
    private void Clear()
    {
        foreach (var runtime in active.Values) runtime.Disable();
        active.Clear();
    }
    private void Update()
    {
        if (!Context.Player.IsDead && Time.deltaTime > 0f) Context.Advance(Time.deltaTime);
    }
}
