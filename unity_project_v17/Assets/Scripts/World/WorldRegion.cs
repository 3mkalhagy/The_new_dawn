using System;
using System.Collections.Generic;
using UnityEngine;

namespace MedievalEmpires.World
{
    [Serializable]
    public class WorldRegion
    {
        public string id;
        public string displayName;
        public string historicalArea;
        public string ownerFactionId;
        public List<string> locationIds = new List<string>();
        public Vector2 mapCenter;
        [Range(0f, 1f)] public float strategicImportance = 0.5f;
        [Range(0f, 1f)] public float religiousImportance = 0f;
    }
}
