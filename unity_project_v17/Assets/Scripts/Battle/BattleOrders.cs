namespace MedievalEmpires.Battle
{
    public enum BattleFormation { Line, ShieldWall, SpearWall, Loose, Wedge, Square, Circle }
    public enum BattleCommand { Hold, Advance, Charge, FallBack, FollowMe, FireAtWill, CeaseFire, Brace, Retreat }
    public enum BattleUnitType { Infantry, Ranged, Cavalry, HorseArcher, Siege }

    [System.Serializable]
    public class BattleOrder
    {
        public BattleUnitType unitType;
        public BattleCommand command;
        public BattleFormation formation;
        public float spacing = 1f;
        public bool useShields = true;
    }
}
