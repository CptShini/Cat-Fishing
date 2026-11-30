using UnityEngine;

namespace Assets.Scripts.Letter
{
    public class LetterParticleEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] particleEffects;

        private void Start()
        {
            bool shouldPlay = PlayerPrefs.GetInt("PlayLetterParticles", 0) == 1;

            foreach (ParticleSystem effect in particleEffects)
            {
                if (shouldPlay)
                {
                    effect.Play();
                }
                else
                {
                    effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }

            PlayerPrefs.SetInt("PlayLetterParticles", 0);
        }
    }
}
