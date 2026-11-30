using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using TMPro;
using UnityEngine;


namespace Assets.Scripts.Letter
{
    public class LetterManager : MonoBehaviour, IDataPersistence
    {
        [SerializeField] private TextMeshProUGUI letterText;
        [SerializeField] private StarThresholds starThresholds;
        private int _curStar;
        
        void Start()
        {
            SetText();
        }

        private void SetText()
        {
            letterText.text = starThresholds.letterTexts[_curStar];
        }

        public void LoadData(GameData data)
        {
            _curStar = data.CurrentStar;
        }

        public void SaveData(ref GameData data)
        {
            // NOTHING GETS SAVED
        }
    }
}

