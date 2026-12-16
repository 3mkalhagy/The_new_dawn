using System;
using System.Collections.Generic;
using MedievalEmpires.Armies;

namespace MedievalEmpires.Battle
{
    // Combat roles are deliberately separate from roster branches: infantry can be
    // swordsmen, spearmen or general foot troops without changing recruitment data.
    public enum CombatRole { Infantry, Swordsmen, Spearmen, Archers, Cavalry, HorseArchers, Siege }

    [Serializable]
    public class BattleUnitProfile
    {
        public string troopId;
        public string displayName;
        public CombatRole role;
        public int tier;
        public int attack;
        public int defense;
        public int morale;
        public bool elite;

        public static BattleUnitProfile FromTroop(TroopDefinition troop)
        {
            if (troop == null) throw new ArgumentNullException("troop");
            string explicitRole = (troop.combatRole ?? "").ToLowerInvariant();
            string branch = (troop.branch ?? "").ToLowerInvariant();
            string id = (troop.id ?? "").ToLowerInvariant();
            string name = troop.name ?? "";
            bool mounted = troop.mounted;
            CombatRole role;
            if (explicitRole == "spearmen") role = CombatRole.Spearmen;
            else if (explicitRole == "swordsmen") role = CombatRole.Swordsmen;
            else if (explicitRole == "horse_archers") role = CombatRole.HorseArchers;
            else if (explicitRole == "archers") role = CombatRole.Archers;
            else if (explicitRole == "cavalry") role = CombatRole.Cavalry;
            else if (explicitRole == "siege") role = CombatRole.Siege;
            else if (branch == "siege") role = CombatRole.Siege;
            else if ((mounted && branch == "ranged") || ContainsAny(id + " " + name, "horse_archer", "mounted_archer", "رماة الخيالة", "رماة خيالة")) role = CombatRole.HorseArchers;
            else if (mounted || branch == "cavalry" || ContainsAny(id + " " + name, "فرسان", "خيالة", "cavalry")) role = CombatRole.Cavalry;
            else if (branch == "ranged" || ContainsAny(id + " " + name, "رماة", "archer", "shooter")) role = CombatRole.Archers;
            else if (ContainsAny(id + " " + name, "spear", "pike", "lance", "رمح", "رماح")) role = CombatRole.Spearmen;
            else if (ContainsAny(id + " " + name, "sword", "sabre", "blade", "سيف", "سيوف")) role = CombatRole.Swordsmen;
            else role = CombatRole.Infantry;

            return new BattleUnitProfile {
                troopId = troop.id, displayName = troop.name, role = role,
                tier = Math.Max(1, troop.tier), attack = troop.attack,
                defense = troop.defense, morale = troop.morale, elite = troop.elite
            };
        }

        private static bool ContainsAny(string value, params string[] terms)
        {
            for (int i = 0; i < terms.Length; i++)
                if (value.IndexOf(terms[i], StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }
    }

    [Serializable]
    public class BattleUnitGroup
    {
        public BattleUnitProfile unit;
        public int soldiers;
        public BattleFormation formation = BattleFormation.Line;
        public BattleCommand command = BattleCommand.Hold;
        public float experienceBonus; // 0..0.25, supplied by campaign progression
        public float currentMorale = -1f; // -1 uses troop's starting morale
        public float Morale { get { return currentMorale < 0f ? (unit == null ? 50f : unit.morale) : currentMorale; } }

        public int Alive { get { return Math.Max(0, soldiers); } }
    }

    [Serializable]
    public class BattleEnvironment
    {
        public bool attackerHasHighGround;
        public bool defenderHasHighGround;
        public bool muddyGround;
        public bool forest;
        public bool fortified;
    }

    public class BattleExchangeResult
    {
        public int attackerLosses;
        public int defenderLosses;
        public float attackerMoraleLoss;
        public float defenderMoraleLoss;
        public float matchupMultiplier;
        public string explanation;
    }

    /// <summary>Deterministic tactical combat calculations; presentation/animation is handled by the 3D scene.</summary>
    public static class BattleCombatSystem
    {
        public static float GetMatchupMultiplier(CombatRole attacker, CombatRole defender)
        {
            if (attacker == CombatRole.Cavalry && defender == CombatRole.Archers) return 1.38f;
            if (attacker == CombatRole.Spearmen && defender == CombatRole.Cavalry) return 1.42f;
            if (attacker == CombatRole.Archers && IsFoot(defender)) return 1.22f;
            if (attacker == CombatRole.Swordsmen && defender == CombatRole.Spearmen) return 1.30f;
            if (attacker == CombatRole.Spearmen && defender == CombatRole.Swordsmen) return 0.84f;
            if (attacker == CombatRole.HorseArchers && defender == CombatRole.Infantry) return 1.12f;
            if (attacker == CombatRole.Cavalry && defender == CombatRole.Infantry) return 1.12f;
            if (attacker == CombatRole.Archers && defender == CombatRole.Cavalry) return 0.78f;
            if (attacker == CombatRole.Siege) return 1.0f;
            return 1.0f;
        }

        public static BattleExchangeResult ResolveExchange(BattleUnitGroup attacker, BattleUnitGroup defender,
            BattleEnvironment environment, int simulationSeed)
        {
            if (attacker == null || defender == null || attacker.unit == null || defender.unit == null)
                throw new ArgumentException("Both groups must have unit profiles.");
            if (attacker.Alive == 0 || defender.Alive == 0) return new BattleExchangeResult();
            if (environment == null) environment = new BattleEnvironment();

            float matchup = GetMatchupMultiplier(attacker.unit.role, defender.unit.role);
            float tierAttack = TierPower(attacker.unit.tier);
            float tierDefense = TierPower(defender.unit.tier);
            float formationAttack = FormationAttack(attacker);
            float formationDefense = FormationDefense(defender);
            float terrainAttack = environment.attackerHasHighGround ? 1.10f : 1f;
            float terrainDefense = environment.defenderHasHighGround ? 1.10f : 1f;
            if (environment.muddyGround && (attacker.unit.role == CombatRole.Cavalry || attacker.unit.role == CombatRole.HorseArchers)) terrainAttack *= 0.78f;
            if (environment.forest && attacker.unit.role == CombatRole.Cavalry) terrainAttack *= 0.82f;
            if (environment.forest && attacker.unit.role == CombatRole.Archers) terrainAttack *= 0.90f;
            if (environment.fortified && attacker.unit.role != CombatRole.Siege) terrainAttack *= 0.78f;

            float expA = 1f + Clamp(attacker.experienceBonus, 0f, 0.25f);
            float expD = 1f + Clamp(defender.experienceBonus, 0f, 0.25f);
            float moraleA = 0.80f + Clamp(attacker.Morale, 0f, 100f) / 500f;
            float moraleD = 0.80f + Clamp(defender.Morale, 0f, 100f) / 500f;
            float attackPower = Math.Max(1, attacker.unit.attack) * tierAttack * matchup * formationAttack * terrainAttack * expA * moraleA;
            float defensePower = Math.Max(1, defender.unit.defense) * tierDefense * formationDefense * terrainDefense * expD * moraleD;
            // A small deterministic variance keeps repeated battles from feeling identical.
            float variance = 0.94f + (Math.Abs(simulationSeed % 13) / 100f);
            float pressure = (attackPower / Math.Max(1f, defensePower)) * variance;
            float baseRate = 0.045f + Clamp((pressure - 0.65f) * 0.035f, 0f, 0.055f);
            int defenderLosses = Math.Min(defender.Alive, Math.Max(0, (int)Math.Round(attacker.Alive * baseRate)));
            float counter = GetMatchupMultiplier(defender.unit.role, attacker.unit.role);
            float counterPressure = (defender.unit.attack * tierAttackFor(defender.unit.tier) * counter) /
                                    Math.Max(1f, attacker.unit.defense * TierPower(attacker.unit.tier));
            int attackerLosses = Math.Min(attacker.Alive, Math.Max(0, (int)Math.Round(defender.Alive * (0.025f + Clamp((counterPressure - 0.7f) * 0.025f, 0f, 0.04f)))));

            return new BattleExchangeResult {
                attackerLosses = attackerLosses,
                defenderLosses = defenderLosses,
                matchupMultiplier = matchup,
                attackerMoraleLoss = MoraleShock(attackerLosses, attacker.Alive),
                defenderMoraleLoss = MoraleShock(defenderLosses, defender.Alive),
                explanation = MatchupText(attacker.unit.role, defender.unit.role, matchup)
            };
        }

        private static float MoraleShock(int losses, int startingCount)
        {
            if (startingCount <= 0 || losses <= 0) return 0f;
            return Clamp((float)losses / startingCount * 28f, 0.5f, 12f);
        }
        private static float tierAttackFor(int tier) { return TierPower(tier); }
        private static float TierPower(int tier) { return 1f + (Math.Max(1, tier) - 1) * 0.105f; }
        private static bool IsFoot(CombatRole role) { return role == CombatRole.Infantry || role == CombatRole.Swordsmen || role == CombatRole.Spearmen; }
        private static float FormationAttack(BattleUnitGroup group)
        {
            if (group.command == BattleCommand.Charge && group.unit.role == CombatRole.Cavalry) return 1.24f;
            if (group.formation == BattleFormation.Wedge && group.unit.role == CombatRole.Cavalry) return 1.16f;
            if (group.command == BattleCommand.Brace && group.unit.role == CombatRole.Spearmen) return 1.12f;
            if (group.formation == BattleFormation.Loose && (group.unit.role == CombatRole.Archers || group.unit.role == CombatRole.HorseArchers)) return 1.08f;
            return 1f;
        }
        private static float FormationDefense(BattleUnitGroup group)
        {
            if (group.formation == BattleFormation.ShieldWall && IsFoot(group.unit.role)) return 1.22f;
            if (group.formation == BattleFormation.SpearWall && group.unit.role == CombatRole.Spearmen) return 1.38f;
            if (group.formation == BattleFormation.Square && group.unit.role == CombatRole.Spearmen) return 1.30f;
            if (group.formation == BattleFormation.Circle) return 1.10f;
            if (group.formation == BattleFormation.Loose && group.unit.role == CombatRole.Archers) return 1.12f;
            return 1f;
        }
        private static string MatchupText(CombatRole a, CombatRole d, float m)
        {
            if (m > 1.2f) return "أفضلية نوعية للمهاجم";
            if (m < 0.9f) return "المهاجم في وضع غير ملائم";
            return "اشتباك متقارب؛ المستوى والتشكيل والتضاريس عوامل حاسمة";
        }
        private static float Clamp(float value, float min, float max) { return Math.Max(min, Math.Min(max, value)); }
    }

    [Serializable]
    public class BattleArmyState
    {
        public string armyName;
        public List<BattleUnitGroup> groups = new List<BattleUnitGroup>();
        public int TotalAlive { get { int n = 0; foreach (BattleUnitGroup g in groups) if (g != null) n += g.Alive; return n; } }
    }

    public class BattleRoundResult
    {
        public int attackerLosses;
        public int defenderLosses;
        public bool attackerRouted;
        public bool defenderRouted;
    }

    /// <summary>Resolves a round between assigned formations. The Unity scene can call this after each tactical phase.</summary>
    public static class BattleRoundResolver
    {
        private static bool IsArmyBroken(BattleArmyState army)
        {
            int alive = 0; float morale = 0f;
            foreach (BattleUnitGroup group in army.groups)
            {
                if (group == null || group.Alive <= 0) continue;
                alive += group.Alive; morale += group.Morale * group.Alive;
            }
            return alive > 0 && morale / alive < 12f;
        }

        public static BattleRoundResult Resolve(BattleArmyState attackers, BattleArmyState defenders,
            BattleEnvironment environment, int seed)
        {
            if (attackers == null || defenders == null) throw new ArgumentNullException("Armies cannot be null.");
            BattleRoundResult result = new BattleRoundResult();
            int count = Math.Min(attackers.groups.Count, defenders.groups.Count);
            for (int i = 0; i < count; i++)
            {
                BattleExchangeResult exchange = BattleCombatSystem.ResolveExchange(attackers.groups[i], defenders.groups[i], environment, seed + i * 17);
                attackers.groups[i].soldiers = Math.Max(0, attackers.groups[i].soldiers - exchange.attackerLosses);
                defenders.groups[i].soldiers = Math.Max(0, defenders.groups[i].soldiers - exchange.defenderLosses);
                attackers.groups[i].currentMorale = Math.Max(0f, attackers.groups[i].Morale - exchange.attackerMoraleLoss);
                defenders.groups[i].currentMorale = Math.Max(0f, defenders.groups[i].Morale - exchange.defenderMoraleLoss);
                result.attackerLosses += exchange.attackerLosses;
                result.defenderLosses += exchange.defenderLosses;
            }
            result.attackerRouted = attackers.TotalAlive == 0 || IsArmyBroken(attackers);
            result.defenderRouted = defenders.TotalAlive == 0 || IsArmyBroken(defenders);
            return result;
        }
    }
}
