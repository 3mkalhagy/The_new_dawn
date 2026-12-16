using System;
using System.Collections.Generic;
using UnityEngine;

namespace MedievalEmpires.Armies
{
    [Serializable] public class ReligiousCampaignDatabase { public ReligiousCampaignDefinition[] campaigns; public ReligiousTroopFamily[] families; }
    [Serializable] public class ReligiousCampaignDefinition { public string id; public string name; public string[] triggerAnyOf; public string[] unlockFamilies; public int durationDays; public bool requiresFormalProclamation; }
    [Serializable] public class ReligiousTroopFamily { public string id; public string name; public string campaignId; public ReligiousTroopBranch[] branches; }
    [Serializable] public class ReligiousTroopBranch { public string id; public string name; public ReligiousTroopEntry[] troops; }
    [Serializable] public class ReligiousTroopEntry { public string id; public string name; public int tier; }

    /// <summary>Unlocks special troop trees only after an authorized formal campaign call.</summary>
    public class ReligiousCampaignSystem : MonoBehaviour
    {
        public ReligiousCampaignDatabase Database { get; private set; }
        private readonly HashSet<string> unlockedFamilies = new HashSet<string>();
        private void Awake()
        {
            var asset = Resources.Load<TextAsset>("religious_campaigns_1250");
            if (asset == null) { Debug.LogError("Religious campaign data missing."); return; }
            Database = JsonUtility.FromJson<ReligiousCampaignDatabase>(asset.text);
        }
        public bool IssueCall(string campaignId, string issuerRole, bool formallyProclaimed, out string message)
        {
            message = "";
            if (Database == null || Database.campaigns == null) { message = "بيانات الحملات غير متاحة."; return false; }
            var call = Array.Find(Database.campaigns, c => c.id == campaignId);
            if (call == null) { message = "نوع الحملة غير معروف."; return false; }
            if (call.requiresFormalProclamation && !formallyProclaimed) { message = "يلزم إعلان رسمي لفتح قوات الحملة."; return false; }
            if (call.triggerAnyOf == null || Array.IndexOf(call.triggerAnyOf, issuerRole) < 0) { message = "هذه الشخصية لا تملك صلاحية إعلان هذه الحملة."; return false; }
            if (call.unlockFamilies != null) foreach (var id in call.unlockFamilies) unlockedFamilies.Add(id);
            message = "صدرت الدعوة الرسمية، وفُتحت أشجار القوات الخاصة بالحملة.";
            return true;
        }
        public bool IsFamilyUnlocked(string familyId) { return unlockedFamilies.Contains(familyId); }
        public IReadOnlyList<ReligiousTroopFamily> GetUnlockedFamilies()
        {
            var result = new List<ReligiousTroopFamily>();
            if (Database == null || Database.families == null) return result;
            foreach (var family in Database.families) if (unlockedFamilies.Contains(family.id)) result.Add(family);
            return result;
        }
    }
}
