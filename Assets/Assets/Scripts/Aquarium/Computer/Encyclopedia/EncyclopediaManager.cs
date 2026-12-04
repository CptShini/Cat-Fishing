using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using Assets.Scripts.Fishies.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Aquarium.Computer.Encyclopedia
{
    public class EncyclopediaManager : DataPersistenceObject
    {
        public static EncyclopediaManager Instance { get; private set; }
        
        [SerializeField] private EncyclopediaSlot slotPrefab;   
        [SerializeField] private Transform grid;
        [SerializeField] private FishSpeciesDatabase speciesDb;

        [SerializeField] private Image fishImage;
        [SerializeField] private TextMeshProUGUI catchHighscore;
        [SerializeField] private TextMeshProUGUI nameText, latinNameText;
        [SerializeField] private TextMeshProUGUI weightRange;
        [SerializeField] private TextMeshProUGUI description;
        [SerializeField] private TextMeshProUGUI collection;

        [Header("Stat Stars")]
        [SerializeField] private Image rarity;
        [SerializeField] private Image strength;
        [SerializeField] private Image speed;
        [SerializeField] private Image reaction;
        [SerializeField] private Image perception;
        [SerializeField] private Image sight;


        private Dictionary<Guid, Fish> _discoveries = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
        
            Instance = this;
        }

        private void Init()
        {
            bool pageSet = false;
            foreach (FishSpecies species in speciesDb.Species.OrderBy(s => s.Rarity).ThenBy(s => s.Weight.Average))
            {
                EncyclopediaSlot slot = Instantiate(slotPrefab, grid, false);
                slot.Setup(species);

                foreach (Fish discovery in _discoveries.Values.Where(discovery => discovery.Species.Id == species.Id))
                {
                    slot.Setup(species, discovery, true);
                    if (!pageSet)
                    {
                        SetPageToFish(discovery);
                        pageSet = true;
                    }
                    break;
                }

                if (pageSet) continue;
            
                SetPageToUnknownFish(species);
                pageSet = true;
            }
        
            collection.text = $"{_discoveries.Count} / {speciesDb.Species.Count} Fish Collected";
        }

        public void SetPageToUnknownFish(FishSpecies species)
        {
            fishImage.sprite = species.Icon;
            fishImage.color = Color.black;
            nameText.text = "???";
            latinNameText.text = "???";
            description.text = "???";
            description.alignment = TextAlignmentOptions.Center;
            weightRange.text = "??? - ??? KG";
            catchHighscore.text = "???";
            {
                rarity.fillAmount = 0;
                strength.fillAmount = 0;
                speed.fillAmount = 0;
                reaction.fillAmount = 0;
                perception.fillAmount = 0;
                sight.fillAmount = 0;
            }
        }

        public void SetPageToFish(Fish fish)
        {
            fishImage.sprite = fish.Species.Icon;
            fishImage.color = Color.white;
            nameText.text = fish.Species.Name;
            latinNameText.text = $"({fish.Species.LatinName})";
            description.text = fish.Species.Description;
            description.alignment = TextAlignmentOptions.TopLeft;

            weightRange.text = $"{fish.Species.Weight} KG";

            catchHighscore.text = $"{fish.Weight:F1} KG";

            {
                rarity.fillAmount = StatToFillAmount(fish.Species.Rarity);
                strength.fillAmount = StatToFillAmount(fish.Species.Strength);
                speed.fillAmount = StatToFillAmount(fish.Species.Speed);
                reaction.fillAmount = StatToFillAmount(fish.Species.Reaction);
                perception.fillAmount = StatToFillAmount(fish.Species.Perception);
                sight.fillAmount = StatToFillAmount(fish.Species.Sight);
            }

        }

        private static float StatToFillAmount(float value) =>
            value / 10;

        protected override void Load(GameData data)
        {
            _discoveries = data.Discoveries.ToDictionary(dto => new Fish(dto, speciesDb));
            Init();
        }

        protected override void Save(ref GameData data)
        {
            data.Discoveries = _discoveries.ToSerializableDictionary(f => new FishDTO(f));
        }
    }
}
