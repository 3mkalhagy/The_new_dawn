using System;
using UnityEngine;

namespace MedievalEmpires.World
{
    public enum LocationType { City, Village, Castle, Port, HolySite }

    [Serializable]
    public class WorldLocation
    {
        public string id;
        public string displayName;
        public LocationType type;
        public string regionId;
        public string ownerFactionId;
        public Vector2 mapPosition;
        public int population;
        public int baseIncome;
        public bool isFortified;
    }
}
