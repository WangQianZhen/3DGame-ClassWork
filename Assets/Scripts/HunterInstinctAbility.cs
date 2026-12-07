using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class HunterInstinctAbility : MonoBehaviour
{
    [Header("Hunter Instinct")]
    [SerializeField, Min(0.1f)] private float activeDuration = 5f;
    [SerializeField, Min(0f)] private float cooldown = 15f;
    [SerializeField, Min(1f)] private float detectionRadius = 30f;
    [SerializeField, Min(0.1f)] private float markerHeight = 2f;
    [SerializeField, Min(0.05f)] private float markerSize = 0.35f;

    private readonly Dictionary<EnemyUnit, GameObject> markers = new();
    private Material markerMaterial;
    private float activeTimer;
    private float cooldownTimer;
    private bool unlocked;

    public bool IsUnlocked => unlocked;
    public bool IsActive => activeTimer > 0f;
    public float CooldownRemaining => Mathf.Max(0f, cooldownTimer);

    public void Configure(float duration, float cooldownSeconds, float radius)
    {
        activeDuration = Mathf.Max(0.1f, duration);
        cooldown = Mathf.Max(0f, cooldownSeconds);
        detectionRadius = Mathf.Max(1f, radius);
    }

    public void Unlock()
    {
        unlocked = true;
        Debug.Log("已解鎖 Hunter Instinct。按 Q 啟動獵人直覺。", this);
    }

    private void Update()
    {
        if (!unlocked)
            return;

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Q) && activeTimer <= 0f && cooldownTimer <= 0f)
        {
            activeTimer = activeDuration;
            cooldownTimer = cooldown;
            Debug.Log("Hunter Instinct 啟動！", this);
        }

        if (activeTimer > 0f)
        {
            activeTimer -= Time.deltaTime;
            UpdateEnemyMarkers();
        }
        else
        {
            HideAllMarkers();
        }
    }

    private void UpdateEnemyMarkers()
    {
        EnemyUnit[] enemies = FindObjectsByType<EnemyUnit>(FindObjectsSortMode.None);
        HashSet<EnemyUnit> found = new();

        foreach (EnemyUnit enemy in enemies)
        {
            if (enemy == null || !enemy.gameObject.activeInHierarchy || enemy.IsDead)
                continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance > detectionRadius)
                continue;

            found.Add(enemy);

            if (!markers.TryGetValue(enemy, out GameObject marker) || marker == null)
            {
                marker = CreateMarker(enemy);
                markers[enemy] = marker;
            }

            marker.SetActive(true);
            marker.transform.position = enemy.transform.position + Vector3.up * markerHeight;
            marker.transform.localScale = Vector3.one * markerSize;
        }

        List<EnemyUnit> stale = new();
        foreach (KeyValuePair<EnemyUnit, GameObject> entry in markers)
        {
            if (entry.Key == null || !found.Contains(entry.Key))
            {
                if (entry.Value != null)
                    entry.Value.SetActive(false);

                if (entry.Key == null)
                    stale.Add(entry.Key);
            }
        }

        foreach (EnemyUnit enemy in stale)
            markers.Remove(enemy);
    }

    private GameObject CreateMarker(EnemyUnit enemy)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        marker.name = "HunterInstinct_Marker_" + enemy.name;
        marker.transform.localScale = Vector3.one * markerSize;

        Collider markerCollider = marker.GetComponent<Collider>();
        if (markerCollider != null)
            Destroy(markerCollider);

        Renderer markerRenderer = marker.GetComponent<Renderer>();
        if (markerMaterial == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");
            if (shader == null)
                shader = Shader.Find("Standard");

            markerMaterial = new Material(shader);
            markerMaterial.color = new Color(0.1f, 1f, 1f, 1f);
        }

        markerRenderer.material = markerMaterial;
        return marker;
    }

    private void HideAllMarkers()
    {
        foreach (GameObject marker in markers.Values)
        {
            if (marker != null)
                marker.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        foreach (GameObject marker in markers.Values)
        {
            if (marker != null)
                Destroy(marker);
        }

        markers.Clear();

        if (markerMaterial != null)
            Destroy(markerMaterial);
    }
}
