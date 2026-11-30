using System;
using Assets.Scripts.Data.Domain.TankDecor;

namespace Assets.Scripts.Aquarium.Domain
{
    [Serializable]
    public class PlacedTankDecorationDTO
    {
        public TankDecorationDTO tankDecoration;
        public int PlacementIndex;

        public PlacedTankDecorationDTO(PlacedTankDecoration placedTankDecoration)
        {
            tankDecoration = new(placedTankDecoration.TankDecoration);
            PlacementIndex = placedTankDecoration.PlacementIndex;
        }
    }
}