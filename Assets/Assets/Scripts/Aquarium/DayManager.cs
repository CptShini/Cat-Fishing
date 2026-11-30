using System.Linq;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using UnityEngine;

namespace Assets.Scripts.Aquarium
{
    [DefaultExecutionOrder(100)]
    public class DayManager : DataPersistenceObject
    {
        private bool _dayStarted;
        
        private void Start() => DayStarted();

        private void DayStarted()
        {
            if (_dayStarted) return;
            
            var dayAwares =
                FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                    .OfType<IDayAware>();

            foreach (IDayAware dayAware in dayAwares)
            {
                dayAware.DayStarted();
            }

            _dayStarted = true;
        }

        protected override void Load(GameData data) => _dayStarted = data.DayStarted;
        protected override void Save(ref GameData data) => data.DayStarted = _dayStarted;
    }
}