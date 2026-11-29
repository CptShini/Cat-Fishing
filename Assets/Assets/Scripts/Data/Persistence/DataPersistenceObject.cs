using System;
using Assets.Scripts.Data.Domain;
using UnityEngine;

namespace Assets.Scripts.Data.Persistence
{
    public abstract class DataPersistenceObject : MonoBehaviour, IDataPersistence
    {
        public static event Action<IDataPersistence> Registered, Unregistered;
        
        public bool Loaded { get; private set; }

        protected virtual void OnEnable() => Registered?.Invoke(this);
        protected virtual void OnDisable() => Unregistered?.Invoke(this);

        public void LoadData(GameData data)
        {
            try { Load(data); }
            catch (Exception e)
            {
                Debug.LogError($"An error occured while trying to load data for {name}: {e.Message}", this);
            }
            
            Loaded = true;
        }
        
        public void SaveData(ref GameData data)
        {
            try { Save(ref data); }
            catch (Exception e)
            {
                Debug.LogError($"An error occured while trying to save data for {name}: {e.Message}", this);
            }
        }

        protected virtual void Load(GameData data) { }
        protected virtual void Save(ref GameData data) { }
    }
}