using System;
using System.Collections.Generic;
using UnityEngine;
using MedievalEmpires.Factions;

namespace MedievalEmpires.Politics
{
    public enum TreatyType { NonAggression, DefensivePact, OffensivePact, TradeAgreement, MilitaryAccess, Truce }
    public enum VassalageType { None, Scutage, March, SacredLand }
    public enum DiplomaticAction { Gift, ImproveRelations, Insult, DeclareWar, BreakTreaty, AidInWar, SignTrade }

    [Serializable]
    public class KingdomRelation
    {
        public string factionA;
        public string factionB;
        [Range(-100, 100)] public int score;
        [Range(0, 100)] public int trust = 50;
        public int grievances;
        public int sharedWars;
        public int betrayals;
        public bool atWar;
    }

    [Serializable]
    public class TreatyRecord
    {
        public string factionA;
        public string factionB;
        public TreatyType type;
        public int turnsRemaining = -1; // -1 means permanent until broken
        public bool active = true;
    }

    [Serializable]
    public class RoyalMarriage
    {
        public string factionA;
        public string factionB;
        public string spouseA;
        public string spouseB;
        public int turnsRemaining = -1;
        public bool successionClaimEnabled;
        public bool active = true;
    }

    [Serializable]
    public class VassalContract
    {
        public string sovereignFactionId;
        public string vassalFactionId;
        public VassalageType type;
        [Range(0, 100)] public int autonomy = 50;
        public bool active = true;
    }

    [Serializable]
    public class DiplomaticMemory
    {
        public string actorFactionId;
        public string targetFactionId;
        public DiplomaticAction action;
        public int relationChange;
        public string note;
    }

    [Serializable]
    public class AllianceSupportAssessment
    {
        public string allyFactionId;
        public int supportChance;
        public string explanation;
    }

    public class DiplomacySystem : MonoBehaviour
    {
        public List<KingdomRelation> relations = new List<KingdomRelation>();
        public List<TreatyRecord> treaties = new List<TreatyRecord>();
        public List<RoyalMarriage> royalMarriages = new List<RoyalMarriage>();
        public List<VassalContract> vassalContracts = new List<VassalContract>();
        public List<DiplomaticMemory> history = new List<DiplomaticMemory>();

        public void SeedPrototypeRelations(List<FactionData> factions)
        {
            if (factions == null) return;
            for (int i = 0; i < factions.Count; i++)
            for (int j = i + 1; j < factions.Count; j++)
            {
                if (GetRelation(factions[i].id, factions[j].id) == null)
                    relations.Add(new KingdomRelation { factionA = factions[i].id, factionB = factions[j].id, score = 0, trust = 50 });
            }
        }

        public KingdomRelation GetRelation(string a, string b)
        {
            return relations.Find(r => PairMatches(r.factionA, r.factionB, a, b));
        }

        public int GetRelationScore(string a, string b)
        {
            KingdomRelation r = GetRelation(a, b);
            return r == null ? 0 : r.score;
        }

        public bool HasTreaty(string a, string b, TreatyType type)
        {
            return treaties.Exists(t => t.active && t.type == type && PairMatches(t.factionA, t.factionB, a, b));
        }

        public bool SignTreaty(string a, string b, TreatyType type, int durationTurns = -1)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b) || a == b) return false;
            KingdomRelation relation = EnsureRelation(a, b);
            if (relation.atWar && (type == TreatyType.NonAggression || type == TreatyType.DefensivePact || type == TreatyType.OffensivePact)) return false;
            TreatyRecord existing = treaties.Find(t => t.active && t.type == type && PairMatches(t.factionA, t.factionB, a, b));
            if (existing != null) { existing.turnsRemaining = durationTurns; return true; }
            treaties.Add(new TreatyRecord { factionA = a, factionB = b, type = type, turnsRemaining = durationTurns });
            ApplyAction(a, b, DiplomaticAction.ImproveRelations, type == TreatyType.DefensivePact ? 12 : 6, "توقيع معاهدة");
            return true;
        }

        public bool BreakTreaty(string actor, string other, TreatyType type)
        {
            TreatyRecord treaty = treaties.Find(t => t.active && t.type == type && PairMatches(t.factionA, t.factionB, actor, other));
            if (treaty == null) return false;
            treaty.active = false;
            KingdomRelation relation = EnsureRelation(actor, other);
            relation.trust = Mathf.Max(0, relation.trust - 25);
            relation.grievances += 1;
            ApplyAction(actor, other, DiplomaticAction.BreakTreaty, -18, "نقض معاهدة");
            return true;
        }

        public void ApplyAction(string actor, string target, DiplomaticAction action, int change, string note = "")
        {
            KingdomRelation relation = EnsureRelation(actor, target);
            relation.score = Mathf.Clamp(relation.score + change, -100, 100);
            if (action == DiplomaticAction.Gift || action == DiplomaticAction.AidInWar || action == DiplomaticAction.ImproveRelations)
                relation.trust = Mathf.Clamp(relation.trust + Mathf.Max(1, change / 3), 0, 100);
            if (action == DiplomaticAction.Insult || action == DiplomaticAction.BreakTreaty || action == DiplomaticAction.DeclareWar)
            {
                relation.trust = Mathf.Clamp(relation.trust - Mathf.Abs(change), 0, 100);
                relation.grievances++;
            }
            if (action == DiplomaticAction.DeclareWar) relation.atWar = true;
            history.Add(new DiplomaticMemory { actorFactionId = actor, targetFactionId = target, action = action, relationChange = change, note = note });
        }

        public bool EndWar(string a, string b, int truceTurns)
        {
            KingdomRelation r = EnsureRelation(a, b);
            if (!r.atWar) return false;
            r.atWar = false;
            SignTreaty(a, b, TreatyType.Truce, truceTurns);
            return true;
        }

        public bool ArrangeRoyalMarriage(string factionA, string factionB, string spouseA, string spouseB, bool successionClaimEnabled)
        {
            if (string.IsNullOrEmpty(factionA) || string.IsNullOrEmpty(factionB) || factionA == factionB ||
                string.IsNullOrEmpty(spouseA) || string.IsNullOrEmpty(spouseB)) return false;
            if (EnsureRelation(factionA, factionB).atWar) return false;
            if (royalMarriages.Exists(m => m.active && (m.spouseA == spouseA || m.spouseB == spouseA || m.spouseA == spouseB || m.spouseB == spouseB))) return false;
            royalMarriages.Add(new RoyalMarriage { factionA = factionA, factionB = factionB, spouseA = spouseA, spouseB = spouseB, successionClaimEnabled = successionClaimEnabled });
            ApplyAction(factionA, factionB, DiplomaticAction.ImproveRelations, 22, "زواج ملكي بين الأسرتين");
            return true;
        }

        public bool CreateVassalage(string sovereign, string vassal, VassalageType type, int autonomy = 50)
        {
            if (string.IsNullOrEmpty(sovereign) || string.IsNullOrEmpty(vassal) || sovereign == vassal || type == VassalageType.None) return false;
            if (vassalContracts.Exists(v => v.active && v.vassalFactionId == vassal)) return false;
            vassalContracts.Add(new VassalContract { sovereignFactionId = sovereign, vassalFactionId = vassal, type = type, autonomy = Mathf.Clamp(autonomy, 0, 100) });
            ApplyAction(sovereign, vassal, DiplomaticAction.ImproveRelations, 8, "إقرار تبعية سياسية");
            return true;
        }

        // The chance is an AI decision weight, not a guaranteed outcome.
        public AllianceSupportAssessment AssessAllySupport(string ally, string caller, bool defensiveWar, int distancePenalty = 0, int competingWarPenalty = 0)
        {
            KingdomRelation r = EnsureRelation(ally, caller);
            int chance = 20 + r.score / 2 + r.trust / 4;
            if (HasTreaty(ally, caller, TreatyType.DefensivePact) && defensiveWar) chance += 38;
            if (HasTreaty(ally, caller, TreatyType.OffensivePact) && !defensiveWar) chance += 30;
            if (HasTreaty(ally, caller, TreatyType.NonAggression)) chance += 5;
            RoyalMarriage marriage = royalMarriages.Find(m => m.active && PairMatches(m.factionA, m.factionB, ally, caller));
            if (marriage != null) chance += 18;
            if (r.betrayals > 0) chance -= r.betrayals * 18;
            chance -= r.grievances * 3;
            chance -= Mathf.Max(0, distancePenalty) + Mathf.Max(0, competingWarPenalty);
            if (r.atWar) chance = 0;
            chance = Mathf.Clamp(chance, 0, 95);
            return new AllianceSupportAssessment { allyFactionId = ally, supportChance = chance, explanation = BuildSupportExplanation(r, chance, HasTreaty(ally, caller, TreatyType.DefensivePact), marriage != null) };
        }

        public void RecordAllyBetrayal(string ally, string caller)
        {
            KingdomRelation r = EnsureRelation(ally, caller);
            r.betrayals++;
            r.trust = Mathf.Max(0, r.trust - 20);
            r.score = Mathf.Clamp(r.score - 15, -100, 100);
        }

        public void RecordAllianceAid(string ally, string caller)
        {
            KingdomRelation r = EnsureRelation(ally, caller);
            r.sharedWars++;
            ApplyAction(ally, caller, DiplomaticAction.AidInWar, 10, "تقديم المساعدة في الحرب");
        }

        public float GetTradeIncomeMultiplier(string a, string b)
        {
            if (HasTreaty(a, b, TreatyType.TradeAgreement)) return 1.2f;
            return 1f;
        }

        public float GetVassalTributeMultiplier(string vassal)
        {
            VassalContract c = vassalContracts.Find(v => v.active && v.vassalFactionId == vassal);
            if (c == null) return 0f;
            switch (c.type)
            {
                case VassalageType.Scutage: return 2f;
                case VassalageType.March: return 0f;
                case VassalageType.SacredLand: return 0f;
                default: return 0f;
            }
        }

        private KingdomRelation EnsureRelation(string a, string b)
        {
            KingdomRelation r = GetRelation(a, b);
            if (r == null) { r = new KingdomRelation { factionA = a, factionB = b, score = 0, trust = 50 }; relations.Add(r); }
            return r;
        }

        private static bool PairMatches(string x1, string x2, string a, string b)
        {
            return (x1 == a && x2 == b) || (x1 == b && x2 == a);
        }

        private static string BuildSupportExplanation(KingdomRelation r, int chance, bool defensivePact, bool marriage)
        {
            if (r.atWar) return "الحليف في حالة حرب مع المملكة صاحبة الطلب.";
            if (chance >= 75) return "العلاقات والثقة والروابط السياسية تجعل المساعدة مرجحة.";
            if (chance >= 45) return defensivePact || marriage ? "توجد روابط سياسية، لكن قرار التدخل ليس مضموناً." : "العلاقة متوسطة؛ قد يتدخل الحليف بحسب مصالحه.";
            return "العلاقة أو الثقة ضعيفة، وقد يرفض الحليف التدخل.";
        }
    }
}
