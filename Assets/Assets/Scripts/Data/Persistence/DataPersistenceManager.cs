using System.Collections.Generic;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence.DataIO;
using UnityEngine;

namespace Assets.Scripts.Data.Persistence
{
    public class DataPersistenceManager : MonoBehaviour
    {
        private GameData _gameData = new();
        private DataIOHandler _dataIOHandler;

        private readonly HashSet<IDataPersistence> _DPOs = new();
        private readonly Queue<IDataPersistence> _loadQueue = new();
        private readonly HashSet<IDataPersistence> _queuedForLoad = new();

        private bool _isLoading;
        
        private void Awake()
        {
            _dataIOHandler = GetComponent<DataIOHandler>();
            if (_dataIOHandler == null)
                throw new MissingComponentException("No data IO handler attached.");
        }
        
        public SaveFile[] GetSaves() => _dataIOHandler.GetSaves();

        public SaveFile StartNewSaveFile(string saveName)
        {
            _gameData = new();
            return _dataIOHandler.Create(saveName);
        }
        public void LoadFromSaveFile(SaveFile saveFile) => _gameData = _dataIOHandler.Load(saveFile) ?? new();
        public void SaveToSaveFile(SaveFile saveFile) => _dataIOHandler.Save(_gameData, saveFile);
        public void DeleteSaveFile(SaveFile saveFile) => _dataIOHandler.Delete(saveFile);
        
        public void SaveGameToData()
        {
            foreach (var dpo in _DPOs)
            {
                if (!dpo.Loaded) continue;
                
                dpo.SaveData(ref _gameData);
            }
        }
        
        public void LoadDataToGame()
        {
            _loadQueue.Clear();
            _queuedForLoad.Clear();

            _isLoading = true;

            try
            {
                foreach (var dpo in _DPOs)
                    QueueForLoad(dpo);

                const int MAX_ITERATIONS = 500;
                int n = 0;
                
                while (_loadQueue.Count > 0)
                {
                    if (n++ >= MAX_ITERATIONS)
                    {
                        Debug.LogError("DataPersistenceManager experienced too many iterations while loading/saving. Something is wrong!");
                        break;
                    }
                    
                    var dpo = _loadQueue.Dequeue();
                    _queuedForLoad.Remove(dpo);
                    
                    if (dpo is not MonoBehaviour { isActiveAndEnabled: true } || dpo.Loaded)
                        continue;
                    
                    dpo.LoadData(_gameData);
                }
            }
            finally
            {
                _isLoading = false;
                _loadQueue.Clear();
                _queuedForLoad.Clear();
            }
        }
        
        private void OnEnable()
        {
            DataPersistenceObject.Registered += RegisterDPO;
            DataPersistenceObject.Unregistered += UnregisterDPO;

            RefreshDPOs();
        }

        private void OnDisable()
        {
            DataPersistenceObject.Registered -= RegisterDPO;
            DataPersistenceObject.Unregistered -= UnregisterDPO;
        }

        private void RefreshDPOs()
        {
            foreach (var behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (behaviour is not IDataPersistence dpo) continue;
                
                RegisterDPO(dpo);
            }
        }

        private void RegisterDPO(IDataPersistence dpo)
        {
            if (!_DPOs.Add(dpo) || !_isLoading) return;
            
            QueueForLoad(dpo);
        }

        private void UnregisterDPO(IDataPersistence dpo)
        {
            _DPOs.Remove(dpo);
            _queuedForLoad.Remove(dpo);
        }

        private void QueueForLoad(IDataPersistence dpo)
        {
            if (dpo.Loaded || !_queuedForLoad.Add(dpo)) return;
            
            _loadQueue.Enqueue(dpo);
        }
    }
}