using System;
using System.Collections.Generic;
using System.Linq;

namespace MedievalEmpires.Armies
{
    /// <summary>Region-locked recruiting and troop progression for the campaign layer.</summary>
    public class MilitaryRecruitmentService
    {
        private readonly MilitaryRosterDatabase database;
        private readonly Dictionary<string, MilitaryRegionRoster> regions;
        private readonly Dictionary<string, TroopDefinition> troops;

        public MilitaryRecruitmentService(MilitaryRosterDatabase source)
        {
            database = source ?? throw new ArgumentNullException(nameof(source));
            regions = new Dictionary<string, MilitaryRegionRoster>();
            troops = new Dictionary<string, TroopDefinition>();
            if (database.regions == null) return;
            foreach (var region in database.regions)
            {
                if (region == null || string.IsNullOrEmpty(region.id)) continue;
                regions[region.id] = region;
                if (!string.IsNullOrEmpty(region.name)) regions[region.name] = region;
                if (region.troops == null) continue;
                foreach (var troop in region.troops)
                    if (troop != null && !string.IsNullOrEmpty(troop.id)) troops[troop.id] = troop;
            }
        }

        public IReadOnlyList<TroopDefinition> GetRecruitableTroops(string regionId)
        {
            if (!regions.TryGetValue(regionId, out var region) || region.troops == null)
                return Array.Empty<TroopDefinition>();
            return region.troops.Where(t => t != null && t.tier <= 2).ToList();
        }

        public bool Recruit(ArmyData army, string recruitingRegionId, string troopId,
            int count, ref int treasury, out string message)
        {
            message = string.Empty;
            if (army == null || count <= 0) { message = "عدد التجنيد غير صالح."; return false; }
            if (!regions.TryGetValue(recruitingRegionId, out var region) ||
                region.troopIds == null || Array.IndexOf(region.troopIds, troopId) < 0 ||
                !troops.TryGetValue(troopId, out var troop) || troop.tier > 2)
            { message = "هذه الوحدة غير متاحة للتجنيد في هذا الإقليم."; return false; }

            int totalCost = troop.cost * count;
            if (treasury < totalCost) { message = "الخزينة لا تكفي لتجنيد هذه القوة."; return false; }
            if (army.stacks == null) army.stacks = new List<TroopStack>();
            var stack = army.stacks.Find(s => s.troopId == troopId);
            if (stack == null) { stack = new TroopStack { troopId = troopId }; army.stacks.Add(stack); }
            stack.count += count;
            treasury -= totalCost;
            message = "تم تجنيد " + count + " من " + troop.name + ".";
            return true;
        }

        public bool Upgrade(ArmyData army, string troopId, int count,
            ref int treasury, out string message)
        {
            message = string.Empty;
            if (army == null || army.stacks == null || count <= 0 || !troops.TryGetValue(troopId, out var current))
            { message = "تعذر العثور على الوحدة أو العدد المطلوب."; return false; }
            if (string.IsNullOrEmpty(current.nextTierId) || !troops.TryGetValue(current.nextTierId, out var next))
            { message = "هذه الوحدة وصلت إلى آخر مستوى تطوير."; return false; }
            var source = army.stacks.Find(s => s.troopId == troopId);
            if (source == null || source.count < count)
            { message = "لا تملك عدداً كافياً من هذه الوحدة."; return false; }
            int cost = Math.Max(0, next.cost - current.cost) * count;
            if (treasury < cost) { message = "الخزينة لا تكفي لتطوير الوحدة."; return false; }
            source.count -= count;
            if (source.count == 0) army.stacks.Remove(source);
            var target = army.stacks.Find(s => s.troopId == next.id);
            if (target == null) { target = new TroopStack { troopId = next.id }; army.stacks.Add(target); }
            target.count += count;
            treasury -= cost;
            message = "تم تطوير " + count + " إلى " + next.name + ".";
            return true;
        }

        public int GetDailyUpkeep(ArmyData army)
        {
            if (army == null || army.stacks == null) return 0;
            int total = 0;
            foreach (var stack in army.stacks)
                if (stack != null && troops.TryGetValue(stack.troopId, out var troop))
                    total += troop.upkeepPerDay * Math.Max(0, stack.count);
            return total;
        }

        public TroopDefinition GetTroop(string troopId)
        {
            troops.TryGetValue(troopId, out var troop);
            return troop;
        }
    }
}
