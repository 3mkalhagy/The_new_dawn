using System;
using UnityEngine;
using System.Collections.Generic;

namespace MedievalEmpires.Armies
{
    [Serializable]
    public class ArmyData
    {
        public string id;
        public string factionId;
        public string displayName;
        public Vector2 mapPosition;
        public string targetLocationId;
        public int infantry;
        public int archers;
        public int cavalry;
        public int siege;
        public bool isMoving;
        public List<TroopStack> stacks = new List<TroopStack>();

        public int TotalTroops
        {
            get
            {
                if (stacks != null && stacks.Count > 0)
                {
                    int total = 0;
                    foreach (var stack in stacks) if (stack != null) total += stack.count;
                    return total;
                }
                return infantry + archers + cavalry + siege;
            }
        }
    }
}
