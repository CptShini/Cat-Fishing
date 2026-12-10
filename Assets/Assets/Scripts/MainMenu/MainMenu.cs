using Assets.Scripts.Audio.SFX;
using Assets.Scripts.Data;
using Assets.Scripts.Data.Persistence;
using Assets.Scripts.Management;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.MainMenu
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI playButtonText;

        private void Start()
        {
            Initialize();
            SaveManager.Instance.CurrentSaveChanged.AddListener(Initialize);
        }

        private void Initialize()
        {
            SaveFile currentSave = SaveManager.Instance.CurrentSave;
            playButtonText.text = currentSave == null ? "New Game" : "Continue";
        }

        public void Play()
        {
            if (SaveManager.Instance.CurrentSave == null)
            {
                SaveManager.Instance.StartNew("Default");
                SFXManager.Instance.Play(SFXId.InventoryFull); //different sound
                GameManager.Instance.ChangeScene(Scenes.Letter);
                return;

            }

            SFXManager.Instance.Play(SFXId.OpeningDoor);
            GameManager.Instance.ChangeScene(Scenes.Aquarium, "Going to aquarium...");
        }
        
        public void ButtonClickSound() => SFXManager.Instance.Play(SFXId.ButtonClick);

        public void Quit()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
