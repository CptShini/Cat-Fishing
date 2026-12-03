using Assets.Scripts.Data.Domain;

namespace Assets.Scripts.Data.Persistence
{
    public interface IDataPersistence
    {
        bool Loaded { get; }
        void LoadData(GameData data);
        void SaveData(ref GameData data);
    }
}