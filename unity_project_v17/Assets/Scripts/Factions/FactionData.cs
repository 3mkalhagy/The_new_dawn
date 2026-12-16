using System;
using UnityEngine;

namespace MedievalEmpires.Factions
{
    public enum GovernmentType { Kingdom, Sultanate, Empire, Principality, Republic, PapalState }

    [Serializable]
    public class FactionData
    {
        public string id;
        public string displayName;
        public GovernmentType government;
        public string rulerName;
        public int treasury;
        public int militaryStrength;
        [Range(0f, 1f)] public float stability = 0.6f;
        [Range(0f, 1f)] public float religiousLegitimacy = 0.3f;
        public bool isPlayable = true;
    }
}
