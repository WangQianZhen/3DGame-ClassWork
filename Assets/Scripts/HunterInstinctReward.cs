using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Special Abilities/Hunter Instinct", fileName = "HunterInstinct")]
public sealed class HunterInstinctReward : UpgradeReward
{
    [SerializeField, Min(0.1f)] private float activeDuration = 5f;
    [SerializeField, Min(0f)] private float cooldown = 15f;
    [SerializeField, Min(1f)] private float detectionRadius = 30f;

    public override string Description =>
        $"按 Q 啟動 {activeDuration:0.#} 秒，標記 {detectionRadius:0.#} 公尺內敵人（冷卻 {cooldown:0.#} 秒）";

    public override bool CanApply(PlayerUpgradeStats stats)
    {
        return base.CanApply(stats) &&
               stats.GetComponent<HunterInstinctAbility>() == null;
    }

    public override bool TryApply(PlayerUpgradeStats stats)
    {
        if (!CanApply(stats))
            return false;

        HunterInstinctAbility ability =
            stats.gameObject.AddComponent<HunterInstinctAbility>();

        ability.Configure(activeDuration, cooldown, detectionRadius);
        ability.Unlock();
        return true;
    }
}
