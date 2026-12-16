using UnityEngine;

namespace MedievalEmpires.Armies
{
    /// <summary>Attach to the campaign bootstrap object to load regional troop trees.</summary>
    public class MilitaryCampaignSystem : MonoBehaviour
    {
        public MilitaryRecruitmentService Service { get; private set; }
        public MilitaryRosterDatabase Database { get; private set; }

        private void Awake()
        {
            TextAsset data = Resources.Load<TextAsset>("military_rosters_1250");
            if (data == null)
            {
                Debug.LogError("Military roster data missing: Assets/Resources/military_rosters_1250.json");
                return;
            }
            Database = JsonUtility.FromJson<MilitaryRosterDatabase>(data.text);
            if (Database == null || Database.regions == null)
            {
                Debug.LogError("Military roster data could not be parsed.");
                return;
            }
            Service = new MilitaryRecruitmentService(Database);
            Debug.Log("Military system loaded: " + Database.regions.Length + " regional troop trees.");
        }
    }
}
