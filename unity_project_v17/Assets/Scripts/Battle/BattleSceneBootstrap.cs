using UnityEngine;

namespace MedievalEmpires.Battle
{
    /// <summary>Entry point for the tactical battle scene. Visual unit spawning is supplied by scene prefabs.</summary>
    public class BattleSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private int prototypeSoldierCount = 20;
        [SerializeField] private bool logCombatRulesOnStart = true;

        private void Start()
        {
            Debug.Log("الفجر الجديد: حرب الأباطرة — Battle scene initialized. Unit slots: " + prototypeSoldierCount);
            if (logCombatRulesOnStart)
                Debug.Log("Combat matrix ready: Cavalry > Archers > Infantry; Swordsmen > Spearmen > Cavalry. Tier, formation and terrain modifiers enabled.");
        }

        public BattleRoundResult ResolveTacticalRound(BattleArmyState attackers, BattleArmyState defenders,
            BattleEnvironment environment, int seed)
        {
            return BattleRoundResolver.Resolve(attackers, defenders, environment, seed);
        }
    }
}
