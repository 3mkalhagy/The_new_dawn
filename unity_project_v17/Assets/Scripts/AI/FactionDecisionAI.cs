using UnityEngine;
using MedievalEmpires.Factions;

namespace MedievalEmpires.AI
{
    public enum FactionDecision { DevelopEconomy, RecruitArmy, SeekAlliance, PrepareWar }

    public static class FactionDecisionAI
    {
        // Simple deterministic prototype scoring. Replace with diplomacy, threat and pathfinding systems.
        public static FactionDecision Choose(FactionData faction, int nearbyThreat, int incomePerTurn)
        {
            if (nearbyThreat > faction.militaryStrength)
                return FactionDecision.RecruitArmy;

            if (faction.treasury < 100)
                return FactionDecision.DevelopEconomy;

            if (faction.stability < 0.35f)
                return FactionDecision.SeekAlliance;

            if (incomePerTurn > 0 && faction.militaryStrength > 500)
                return FactionDecision.PrepareWar;

            return FactionDecision.DevelopEconomy;
        }
    }
}
