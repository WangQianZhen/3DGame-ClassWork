using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class LevelUpRewardController : MonoBehaviour
{
    [Header("系統參照")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerUnit player;
    [SerializeField] private PlayerUpgradeStats upgradeStats;

    [Header("升級面板")]
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField, Tooltip("指定三張 Area_BonusCard 根物件上的卡片元件。")]
    private UpgradeRewardCard[] choiceCards = new UpgradeRewardCard[3];
    [SerializeField] private Text pendingCountText;

    [Header("升級進場動畫")]
    [SerializeField, Min(0.01f)] private float panelFadeDuration = 0.2f;
    [SerializeField, Min(0f)] private float cardStagger = 0.15f;
    [SerializeField, Min(0.01f)] private float cardDuration = 0.3f;
    [SerializeField, Range(0.05f, 1f)] private float cardStartScale = 0.65f;
    [SerializeField] private Ease cardEase = Ease.OutBack;
    private Sequence entrance;
    private bool revealing;
    private CanvasGroup panelGroup;
    private CanvasGroup[] cardGroups;
    private Vector3[] cardScales;

    [Header("獎勵池")]
    [SerializeField] private List<UpgradeReward> rewards = new();

    private readonly List<UpgradeReward> candidates = new();
    private readonly List<UpgradeReward> choices = new();
    private readonly UnityAction[] listeners = new UnityAction[3];
    private int pendingRewards;
    private bool pausedForReward;
    private bool choosing;
    private float previousTimeScale = 1f;

    private void Start()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (player == null && gameManager != null) player = gameManager.GetPlayer();
        if (upgradeStats == null && player != null) upgradeStats = player.GetComponent<PlayerUpgradeStats>();

        if (gameManager == null || player == null || upgradeStats == null ||
            levelUpPanel == null || choiceCards == null || choiceCards.Length != 3)
        {
            Debug.LogError("升級介面缺少必要參照或三個選擇按鈕。", this);
            enabled = false;
            return;
        }

        var uniqueCards = new HashSet<UpgradeRewardCard>();
        for (int i = 0; i < choiceCards.Length; i++)
        {
            UpgradeRewardCard card = choiceCards[i];
            if (card == null || !uniqueCards.Add(card) || !card.IsConfigured)
            {
                Debug.LogError("三張獎勵卡片必須各自設定 Button、Img_Icon 與 Text_Effort。", this);
                enabled = false;
                return;
            }
        }

        for (int i = 0; i < choiceCards.Length; i++)
        {
            if (choiceCards[i].GetComponent<ButtonHoverTween>() == null)
                choiceCards[i].gameObject.AddComponent<ButtonHoverTween>();
            int index = i;
            listeners[i] = () => Choose(index);
            choiceCards[i].ChoiceButton.onClick.AddListener(listeners[i]);
        }
        panelGroup = GetOrAddGroup(levelUpPanel);
        cardGroups = new CanvasGroup[choiceCards.Length];
        cardScales = new Vector3[choiceCards.Length];
        for (int i = 0; i < choiceCards.Length; i++)
        {
            cardGroups[i] = GetOrAddGroup(choiceCards[i].gameObject);
            cardScales[i] = choiceCards[i].transform.localScale;
        }
        levelUpPanel.SetActive(false);
        player.LevelChanged += HandleLevelChanged;
        gameManager.GameOverStarted += HandleGameOver;
    }

    private void OnDestroy()
    {
        StopEntrance();
        if (player != null) player.LevelChanged -= HandleLevelChanged;
        if (gameManager != null) gameManager.GameOverStarted -= HandleGameOver;
        if (choiceCards != null)
        {
            for (int i = 0; i < Mathf.Min(choiceCards.Length, listeners.Length); i++)
            {
                if (choiceCards[i] != null && choiceCards[i].ChoiceButton != null && listeners[i] != null)
                    choiceCards[i].ChoiceButton.onClick.RemoveListener(listeners[i]);
            }
        }
        if (pausedForReward && (gameManager == null || !gameManager.IsGameOver))
            Time.timeScale = previousTimeScale;
    }

    private void HandleLevelChanged(int level)
    {
        if (gameManager.IsGameOver || player.IsDead) return;
        pendingRewards++;
        UpdatePendingCount();
        if (pausedForReward) return;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        pausedForReward = true;
        ShowChoices();
    }

    private void ShowChoices()
    {
        StopEntrance();
        candidates.Clear();
        choices.Clear();
        foreach (UpgradeReward reward in rewards)
        {
            if (reward != null && reward.CanApply(upgradeStats) && !candidates.Contains(reward))
                candidates.Add(reward);
        }

        if (candidates.Count == 0)
        {
            Debug.LogWarning("獎勵池沒有可用選項，本次剩餘升級獎勵略過。", this);
            pendingRewards = 0;
            FinishRewards();
            return;
        }

        int count = Mathf.Min(choiceCards.Length, candidates.Count);
        // Reserve one slot for an eligible offensive stat upgrade.
        var offensive = candidates.FindAll(reward =>
            reward is StatUpgradeReward stat &&
            (stat.Stat == UpgradeStat.Damage || stat.Stat == UpgradeStat.AttackSpeed));
        if (offensive.Count > 0)
        {
            UpgradeReward priority = offensive[Random.Range(0, offensive.Count)];
            choices.Add(priority);
            candidates.Remove(priority);
        }

        for (int i = choices.Count; i < count; i++)
        {
            int index = Random.Range(0, candidates.Count);
            choices.Add(candidates[index]);
            candidates.RemoveAt(index);
        }

        // Shuffle so the guaranteed offensive reward has no fixed card position.
        for (int i = choices.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            UpgradeReward temp = choices[i];
            choices[i] = choices[j];
            choices[j] = temp;
        }

        for (int i = 0; i < choiceCards.Length; i++)
        {
            bool visible = i < choices.Count;
            UpgradeRewardCard card = choiceCards[i];
            card.Bind(visible ? choices[i] : null);
            card.gameObject.SetActive(visible);
        }
        PlayEntrance();
    }

    private static CanvasGroup GetOrAddGroup(GameObject target)
    {
        CanvasGroup group = target.GetComponent<CanvasGroup>();
        return group != null ? group : target.AddComponent<CanvasGroup>();
    }

    private void PlayEntrance()
    {
        revealing = true;
        panelGroup.alpha = 0f;
        panelGroup.interactable = false;
        panelGroup.blocksRaycasts = true;
        var order = new List<int>();
        for (int i = 0; i < choices.Count; i++)
        {
            cardGroups[i].alpha = 0f;
            choiceCards[i].transform.localScale = cardScales[i] * cardStartScale;
            order.Add(i);
        }
        levelUpPanel.SetActive(true);
        Canvas.ForceUpdateCanvases();
        order.Sort((a, b) => choiceCards[a].transform.position.x.CompareTo(choiceCards[b].transform.position.x));
        entrance = DOTween.Sequence().SetUpdate(true).Pause();
        entrance.Append(panelGroup.DOFade(1f, panelFadeDuration).SetEase(Ease.OutQuad));
        for (int slot = 0; slot < order.Count; slot++)
        {
            int i = order[slot];
            float at = panelFadeDuration + slot * cardStagger;
            entrance.Insert(at, cardGroups[i].DOFade(1f, cardDuration).SetEase(Ease.OutQuad));
            entrance.Insert(at, choiceCards[i].transform.DOScale(cardScales[i], cardDuration).SetEase(cardEase));
        }
        entrance.OnComplete(() =>
        {
            revealing = false;
            panelGroup.interactable = true;
            entrance = null;
        });
        entrance.Play();
    }

    private void StopEntrance()
    {
        entrance?.Kill();
        entrance = null;
        revealing = false;
        if (panelGroup != null)
        {
            panelGroup.alpha = 1f;
            panelGroup.interactable = true;
        }
        if (cardGroups == null) return;
        for (int i = 0; i < cardGroups.Length; i++)
        {
            if (cardGroups[i] != null) cardGroups[i].alpha = 1f;
            if (choiceCards[i] != null) choiceCards[i].transform.localScale = cardScales[i];
        }
    }

    private void Choose(int index)
    {
        if (!pausedForReward || revealing || choosing || pendingRewards <= 0 ||
            gameManager.IsGameOver || player == null || player.IsDead ||
            index < 0 || index >= choices.Count) return;

        choosing = true;
        try
        {
            UpgradeReward reward = choices[index];
            if (!reward.TryApply(upgradeStats))
            {
                Debug.LogWarning($"獎勵無法套用：{reward.Title}，重新抽取。", this);
                ShowChoices();
                return;
            }

            Debug.Log($"已取得升級獎勵：{reward.Title}。", this);
            if (gameManager.IsGameOver) return;
            pendingRewards--;
            UpdatePendingCount();
            if (pendingRewards > 0) ShowChoices();
            else FinishRewards();
        }
        finally
        {
            choosing = false;
        }
    }

    private void FinishRewards()
    {
        StopEntrance();
        levelUpPanel.SetActive(false);
        pausedForReward = false;
        UpdatePendingCount();
        if (!gameManager.IsGameOver) Time.timeScale = previousTimeScale;
    }

    private void HandleGameOver()
    {
        StopEntrance();
        pendingRewards = 0;
        pausedForReward = false;
        choices.Clear();
        levelUpPanel.SetActive(false);
        UpdatePendingCount();
    }

    private void UpdatePendingCount()
    {
        if (pendingCountText != null) pendingCountText.text = pendingRewards > 1
            ? $"剩餘 {pendingRewards} 次升級"
            : string.Empty;
    }
}
