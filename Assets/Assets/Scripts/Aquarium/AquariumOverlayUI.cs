using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using Assets.Scripts.Helpers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AquariumOverlayUI : DataPersistenceObject
{
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private Image stars;
    
    private int _stars;
    private GoldManager goldManager;
    
    private void Start()
    {
        goldManager = GoldManager.Instance;
        goldManager.GoldChanged.AddListener(SetGoldText);
        SetStars(_stars);
    }
    
    private void SetStars(int value)
    {
        _stars = value;
        stars.fillAmount = _stars / 5.0f;
    }
    
    private void SetGoldText()
    {
        goldText.text = goldManager.Gold.ToEVString();
    }
    
    protected override void Load(GameData data) => 
        _stars = data.CurrentStar;
}
