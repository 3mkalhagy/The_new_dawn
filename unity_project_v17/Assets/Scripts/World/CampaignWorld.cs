using System.Collections.Generic;
using MedievalEmpires.Factions;
using MedievalEmpires.Armies;
using UnityEngine;

namespace MedievalEmpires.World
{
    public class CampaignWorld
    {
        public int year = 1250;
        public int month = 1;
        public List<WorldRegion> regions = new List<WorldRegion>();
        public List<WorldLocation> locations = new List<WorldLocation>();
        public List<FactionData> factions = new List<FactionData>();
        public List<ArmyData> armies = new List<ArmyData>();

        public FactionData FindFaction(string id) => factions.Find(x => x.id == id);
        public WorldRegion FindRegion(string id) => regions.Find(x => x.id == id);
        public WorldLocation FindLocation(string id) => locations.Find(x => x.id == id);

        public void AdvanceMonth()
        {
            month++;
            if (month > 12) { month = 1; year++; }
        }
    }
}
