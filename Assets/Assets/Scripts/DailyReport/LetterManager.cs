using Assets.Scripts.Audio.SFX;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.DailyReport
{
    public class LetterManager : MonoBehaviour, IDataPersistence
    {
        [SerializeField] private TextMeshProUGUI letterText;
        [SerializeField] private StarThresholds starThresholds;
        [SerializeField] private ParticleSystem[] particleEffects;
        
        private int _curStar;
        private bool _playLetterParticles;

        private void Start()
        {
            letterText.text = starThresholds.Stars[_curStar].Letter;
            if (!_playLetterParticles) return;
            
            foreach (ParticleSystem effect in particleEffects)
            {
                effect.Play();
                SFXManager.Instance.Play(SFXId.Confetti);
            }
        }

        public void LoadData(GameData data)
        {
            _curStar = data.CurrentStar;
            _playLetterParticles = data.PlayLetterParticles;
        }

        public void SaveData(ref GameData data)
        {
            data.PlayLetterParticles = false;
        }
    }
}

