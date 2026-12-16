using System;
using System.Collections.Generic;

namespace MedievalEmpires.Armies
{
    [Serializable]
    public class MilitaryRosterDatabase
    {
        public int schemaVersion;
        public int year;
        public MilitaryRegionRoster[] regions;
    }

    [Serializable]
    public class MilitaryRegionRoster
    {
        public string id;
        public string name;
        public string treeTheme;
        public string[] troopIds;
        public TroopDefinition[] troops;
    }

    [Serializable]
    public class TroopDefinition
    {
        public string id;
        public string name;
        public string branch;
        public string combatRole;
        public int tier;
        public int cost;
        public int upkeepPerDay;
        public int attack;
        public int defense;
        public int morale;
        public bool mounted;
        public bool elite;
        public string nextTierId;
    }
}
