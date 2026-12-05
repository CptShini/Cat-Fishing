using Assets.Scripts.Audio.SFX;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.DailyReport
{
    public class LetterManager : DataPersistenceObject
    {
        [SerializeField] private TextMeshProUGUI letterText;
        [SerializeField] private StarThresholds starThresholds;
        [SerializeField] private ParticleSystem[] particleEffects;
        [SerializeField] private Image thresholdImage;

        private int _curStar;
        private bool _playLetterParticles;

        private void Start()
        {
            StarThreshold currentThreshold = starThresholds.Stars[_curStar];
            letterText.text = currentThreshold.Letter;
            thresholdImage.sprite = currentThreshold.Sprite;

            if (!_playLetterParticles) return;
            
            foreach (ParticleSystem effect in particleEffects)
            {
                Debug.Log("AAAAHHHH");
                effect.Play();
                SFXManager.Instance.Play(SFXId.Confetti);
            }
        }

        protected override void Load(GameData data)
        {
            _curStar = data.CurrentStar;
            _playLetterParticles = data.PlayLetterParticles;
        }

        protected override void Save(ref GameData data)
        {
            data.PlayLetterParticles = false;
        }
    }
}