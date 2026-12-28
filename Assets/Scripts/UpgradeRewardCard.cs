using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class UpgradeRewardCard : MonoBehaviour
{
    [Header("卡片顯示")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Text effortText;
    [SerializeField] private Text titleText;
    [SerializeField] private Text valueText;
    [SerializeField] private Text categoryText;
    [SerializeField] private Image accentImage;

    private Button choiceButton;
    public Button ChoiceButton => choiceButton != null ? choiceButton : (choiceButton = GetComponent<Button>());

    public bool IsConfigured => ChoiceButton != null && iconImage != null && effortText != null;

    public void Bind(UpgradeReward reward)
    {
        if (!IsConfigured)
        {
            Debug.LogError("升級卡片缺少必要的 UI 元件。", this);
            return;
        }

        Sprite sprite = reward != null ? reward.Icon : null;
        iconImage.sprite = sprite;
        iconImage.enabled = sprite != null;
        iconImage.preserveAspect = true;
        ChoiceButton.interactable = reward != null;

        if (titleText != null) titleText.text = reward != null ? reward.Title : string.Empty;
        effortText.text = reward == null ? string.Empty : titleText != null
            ? reward.Description
            : $"{reward.Title}\n{reward.Description}";

        string category = reward != null ? "特殊能力" : string.Empty;
        string value = reward != null ? "能力強化" : string.Empty;
        Color accent = new Color(0.65f, 0.58f, 0.96f);
        if (reward is StatUpgradeReward stat)
        {
            switch (stat.Stat)
            {
                case UpgradeStat.MaxHealth: category = "生命上限"; accent = new Color(0.36f, 0.88f, 0.70f); break;
                case UpgradeStat.Heal: category = "生命恢復"; accent = new Color(0.36f, 0.88f, 0.70f); break;
                case UpgradeStat.Damage: category = "攻擊傷害"; accent = new Color(1f, 0.66f, 0.37f); break;
                case UpgradeStat.MoveSpeed: category = "移動速度"; accent = new Color(0.40f, 0.77f, 1f); break;
                case UpgradeStat.AttackSpeed: category = "攻擊速度"; accent = new Color(1f, 0.66f, 0.37f); break;
                case UpgradeStat.AttackRange: category = "攻擊射程"; accent = new Color(0.40f, 0.77f, 1f); break;
                case UpgradeStat.ProjectileSpeed: category = "投射物速度"; accent = new Color(0.40f, 0.77f, 1f); break;
                case UpgradeStat.ProjectileLifetime: category = "投射物持續"; accent = new Color(0.65f, 0.58f, 0.96f); break;
            }
            bool percent = stat.Stat == UpgradeStat.AttackSpeed ||
                stat.Stat == UpgradeStat.ProjectileSpeed || stat.Stat == UpgradeStat.ProjectileLifetime;
            value = $"{(stat.Stat == UpgradeStat.AttackSpeed ? "-" : "+")}{stat.Delta:0.##}{(percent ? "%" : "")}";
        }

        else if (reward is AutoRecoveryData recovery)
        {
            category = "持續恢復";
            value = $"+{recovery.RecoveryPercent:0.##}%";
            accent = new Color(0.36f, 0.88f, 0.70f);
        }
        else if (reward is OrbitAbilityData orbit)
        {
            category = "環繞攻擊";
            value = $"+{orbit.AdditionalSlots} 槽";
            accent = new Color(0.65f, 0.58f, 0.96f);
        }

        if (categoryText != null) { categoryText.text = category; categoryText.color = accent; }
        if (valueText != null) { valueText.text = value; valueText.color = accent; }
        if (accentImage != null) accentImage.color = accent;
    }
}
