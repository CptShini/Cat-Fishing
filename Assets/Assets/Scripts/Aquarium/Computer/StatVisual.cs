using Assets.Scripts.Data.Domain.Upgrades;
using TMPro;
using UnityEngine;

public class StatVisual : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _levelText;
    private ShopStatsData stats;
    [SerializeField] private LevelUpgrade type;

    void Start()
    {
        stats = FindFirstObjectByType<ShopStatsData>();
        UpdateText(stats.GetUpgradeLevel(type));
        stats.OnStatUpgrade.AddListener(() => UpdateText(stats.GetUpgradeLevel(type)));
    }

    private void UpdateText(int level)
    {
        _levelText.text = $"LVL {level}";
    }
}
