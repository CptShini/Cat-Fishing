using Assets.Scripts.Aquarium;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AquariumOverlayUI : DataPersistenceObject
{
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI evText;
    [SerializeField] private Image stars;

    private float _ev;
    private int _stars;
    private GoldManager goldManager;

    private static string FloatValueToString(float value) =>
            value switch
            {
                >= 1_000_000  => $"{value / 1_000_000f:N0}M",
                >= 1_000     => $"{value / 1_000f:N0}K",
                >= 10       => $"{value:N0}",
                _           => $"{value:F1}"
            };

    private static string IntValueToString(int value) =>
        value switch
        {
            >= 1_000_000  => $"{value / 1_000_000}M",
            >= 1_000     => $"{value / 1_000}K",
            _           => $"{value:N0}"
        };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        goldManager = GoldManager.Instance;
        goldManager.GoldChanged.AddListener(SetGoldText);
        SetStars(_stars);
        SetEV(_ev);
    }
    private void SetStars(int value)
    {
        _stars = value;
        stars.fillAmount = _stars / 5.0f;
    }
    private void SetEV(float value)
    {
        _ev = value;
        evText.text = FloatValueToString(_ev);
    }
    private void SetGoldText()
    {
        goldText.text = IntValueToString(goldManager.Gold);
    }

    
    protected override void Load(GameData data)
    {
        _ev = data.EV;
        _stars = data.CurrentStar;
    }

    protected override void Save(ref GameData data)
    {
        // Nothing to save..
    }

}
