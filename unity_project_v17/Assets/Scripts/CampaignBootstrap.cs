using UnityEngine;
using MedievalEmpires.World;
using MedievalEmpires.Factions;
using MedievalEmpires.Armies;
using MedievalEmpires.Politics;

namespace MedievalEmpires
{
    public class CampaignBootstrap : MonoBehaviour
    {
        public CampaignWorld World { get; private set; }

        private void Start()
        {
            World = new CampaignWorld();
            SeedPrototypeWorld();
            if (GetComponent<MilitaryCampaignSystem>() == null)
                gameObject.AddComponent<MilitaryCampaignSystem>();
            if (GetComponent<ReligiousCampaignSystem>() == null)
                gameObject.AddComponent<ReligiousCampaignSystem>();
            if (GetComponent<BanditGroupCatalog>() == null)
                gameObject.AddComponent<BanditGroupCatalog>();
            DiplomacySystem diplomacy = GetComponent<DiplomacySystem>();
            if (diplomacy == null) diplomacy = gameObject.AddComponent<DiplomacySystem>();
            diplomacy.SeedPrototypeRelations(World.factions);
            DiplomacyMobileUI diplomacyUI = GetComponent<DiplomacyMobileUI>();
            if (diplomacyUI == null) diplomacyUI = gameObject.AddComponent<DiplomacyMobileUI>();
            diplomacyUI.Initialize(World.factions, diplomacy);
            Debug.Log($"الفجر الجديد: حرب الأباطرة loaded: {World.year}, " +
                      $"{World.factions.Count} factions, {World.regions.Count} regions, " +
                      $"{World.locations.Count} locations.");
        }

        private void SeedPrototypeWorld()
        {
            World.factions.Add(new FactionData {
                id = "castile", displayName = "قشتالة",
                government = GovernmentType.Kingdom, rulerName = "ألفونسو العاشر",
                treasury = 800, militaryStrength = 700, stability = 0.65f
            });
            World.factions.Add(new FactionData {
                id = "granada", displayName = "غرناطة النصرية",
                government = GovernmentType.Sultanate, rulerName = "محمد بن نصر",
                treasury = 500, militaryStrength = 450, stability = 0.55f,
                religiousLegitimacy = 0.65f
            });
            World.factions.Add(new FactionData {
                id = "mamluks", displayName = "سلطنة المماليك",
                government = GovernmentType.Sultanate, rulerName = "شجر الدر",
                treasury = 1000, militaryStrength = 1200, stability = 0.5f
            });
            World.factions.Add(new FactionData {
                id = "byzantine_successor", displayName = "إمبراطورية نيقية",
                government = GovernmentType.Empire, rulerName = "يوحنا الثالث",
                treasury = 900, militaryStrength = 800, stability = 0.6f
            });
            World.factions.Add(new FactionData {
                id = "mongol", displayName = "الإمبراطورية المغولية",
                government = GovernmentType.Empire, rulerName = "منكو خان",
                treasury = 1200, militaryStrength = 1800, stability = 0.7f
            });

            World.regions.Add(new WorldRegion {
                id = "andalusia", displayName = "الأندلس",
                historicalArea = "جنوب أيبيريا", ownerFactionId = "granada",
                mapCenter = new Vector2(-7f, 37f), strategicImportance = 0.8f
            });
            World.regions.Add(new WorldRegion {
                id = "castile_region", displayName = "قشتالة",
                historicalArea = "وسط وشمال أيبيريا", ownerFactionId = "castile",
                mapCenter = new Vector2(-4f, 41f), strategicImportance = 0.8f
            });
            World.regions.Add(new WorldRegion {
                id = "egypt", displayName = "مصر",
                historicalArea = "وادي النيل", ownerFactionId = "mamluks",
                mapCenter = new Vector2(30f, 27f), strategicImportance = 1f,
                religiousImportance = 0.8f
            });

            World.locations.Add(new WorldLocation {
                id = "granada_city", displayName = "غرناطة", type = LocationType.City,
                regionId = "andalusia", ownerFactionId = "granada",
                mapPosition = new Vector2(-3.6f, 37.2f), population = 30000,
                baseIncome = 50, isFortified = true
            });
            World.locations.Add(new WorldLocation {
                id = "toledo", displayName = "طليطلة", type = LocationType.City,
                regionId = "castile_region", ownerFactionId = "castile",
                mapPosition = new Vector2(-4f, 39.9f), population = 25000,
                baseIncome = 55, isFortified = true
            });
            World.locations.Add(new WorldLocation {
                id = "cairo", displayName = "القاهرة", type = LocationType.City,
                regionId = "egypt", ownerFactionId = "mamluks",
                mapPosition = new Vector2(31.2f, 30f), population = 100000,
                baseIncome = 120, isFortified = true
            });

            World.armies.Add(new ArmyData {
                id = "army_granada_01", factionId = "granada",
                displayName = "جيش غرناطة", mapPosition = new Vector2(-3.6f, 37.2f),
                infantry = 250, archers = 100, cavalry = 80
            });
        }
    }
}
