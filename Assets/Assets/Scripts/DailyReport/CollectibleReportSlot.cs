using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectibleReportSlot : MonoBehaviour
{
    private float _weight;
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI text;

    private void Start()
    {
        text.text = $"{_weight:F1} KG";
    }

    public void Setup(float weight, Sprite icon)
    {
        this._weight = weight;
        image.sprite = icon;
    }
}
