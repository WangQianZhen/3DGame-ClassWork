using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(EnemyUnit))]
public sealed class EnemyHitFeedback : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Transform visualRoot;
    [SerializeField] private DamageNumber damageNumberPrefab;
    [SerializeField] private DeathVisual deathVisualPrefab;
    [SerializeField] private Vector3 numberOffset = Vector3.up * 1.5f;
    [SerializeField, Min(0.01f)] private float flashDuration = 0.12f;
    [SerializeField] private string colorProperty = "_BaseColor";

    private EnemyUnit enemy;
    private Material material;
    private Color originalColor;
    private Color originalEmission;
    private bool useEmissionFlash;
    private bool emissionWasEnabled;
    private const string EmissionProperty = "_EmissionColor";
    private Tween flash;
    private readonly System.Collections.Generic.List<DamageNumber> followingNumbers = new();

    private void Awake()
    {
        enemy = GetComponent<EnemyUnit>();
        if (targetRenderer == null || targetRenderer.sharedMaterial == null || !targetRenderer.sharedMaterial.HasProperty(colorProperty))
        {
            Debug.LogWarning("請指定支援色彩屬性的敵人 Renderer。", this);
            return;
        }

        material = targetRenderer.material;
        originalColor = material.GetColor(colorProperty);
        // The current textured enemy uses a white base tint. Emission makes the flash visible.
        useEmissionFlash = originalColor.r > 0.9f && originalColor.g > 0.9f &&
            originalColor.b > 0.9f && material.HasProperty(EmissionProperty);
        if (useEmissionFlash)
        {
            originalEmission = material.GetColor(EmissionProperty);
            emissionWasEnabled = material.IsKeywordEnabled("_EMISSION");
        }
    }

    private void OnEnable() => enemy.Damaged += HandleDamage;

    private void OnDisable()
    {
        enemy.Damaged -= HandleDamage;
        ResetFlash();
        // Do not let an old number follow a recycled enemy to its next spawn point.
        foreach (DamageNumber number in followingNumbers)
        {
            if (number == null) continue;
            number.gameObject.SetActive(false);
            Destroy(number.gameObject);
        }
        followingNumbers.Clear();
    }

    private void OnDestroy()
    {
        if (material != null) Destroy(material);
    }

    private void HandleDamage(float amount, bool lethal)
    {
        followingNumbers.RemoveAll(number => number == null);
        if (damageNumberPrefab != null)
        {
            DamageNumber number = Instantiate(damageNumberPrefab, transform.position + numberOffset, Quaternion.identity);
            number.Play(amount, lethal ? null : transform);
            if (!lethal) followingNumbers.Add(number);
        }

        if (lethal)
        {
            if (deathVisualPrefab != null)
                Instantiate(deathVisualPrefab, transform.position,
                    visualRoot != null ? visualRoot.rotation : transform.rotation).Play(visualRoot);
            return;
        }

        ResetFlash();
        if (material == null) return;
        if (useEmissionFlash)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor(EmissionProperty, Color.white * 0.85f);
            flash = material.DOColor(originalEmission, EmissionProperty, flashDuration)
                .OnComplete(RestoreMaterial);
        }
        else
        {
            material.SetColor(colorProperty, Color.white);
            flash = material.DOColor(originalColor, colorProperty, flashDuration);
        }
    }

    private void ResetFlash()
    {
        flash?.Kill();
        flash = null;
        RestoreMaterial();
    }

    private void RestoreMaterial()
    {
        if (material == null) return;
        material.SetColor(colorProperty, originalColor);
        if (useEmissionFlash)
        {
            material.SetColor(EmissionProperty, originalEmission);
            if (!emissionWasEnabled) material.DisableKeyword("_EMISSION");
        }
    }
}
