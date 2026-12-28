using System.Collections.Generic;
using UnityEngine;

public static class RewardWeightedPicker
{
    public static int PickIndex(IReadOnlyList<UpgradeReward> candidates)
    {
        if (candidates == null || candidates.Count == 0) return -1;
        double total = 0;
        foreach (UpgradeReward reward in candidates)
            if (reward != null) total += reward.Weight;

        if (total <= 0) return -1;

        double roll = Random.value * total;
        int lastValid = -1;
        for (int i = 0; i < candidates.Count; i++)
        {
            int weight = candidates[i] != null ? candidates[i].Weight : 0;
            if (weight <= 0) continue;
            lastValid = i;
            roll -= weight;
            if (roll < 0) return i;
        }
        // Random.value 可能等於 1，回傳最後一個有效項目。
        return lastValid;
    }
}
