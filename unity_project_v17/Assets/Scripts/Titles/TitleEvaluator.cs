using MedievalEmpires.Factions;
using MedievalEmpires.World;

namespace MedievalEmpires.Titles
{
    // Prototype evaluator. Regional control and recognition are supplied by game systems later.
    public static class TitleEvaluator
    {
        public static TitleClaimResult Evaluate(
            TitleDefinition title,
            float regionalControl,
            FactionData claimant,
            bool controlsRequiredHolySite,
            int recognitions)
        {
            var result = new TitleClaimResult();

            if (regionalControl < title.minimumRegionalControl)
                result.unmetConditions.Add("السيطرة الإقليمية غير كافية");

            if (claimant.religiousLegitimacy < title.minimumReligiousLegitimacy)
                result.unmetConditions.Add("الشرعية الدينية غير كافية");

            if (title.requiresHolySite && !controlsRequiredHolySite)
                result.unmetConditions.Add("الموقع المقدس المطلوب غير خاضع للسيطرة");

            if (recognitions < title.minimumRecognitions)
                result.unmetConditions.Add("الاعتراف السياسي والديني غير كافٍ");

            result.eligible = result.unmetConditions.Count == 0;
            return result;
        }
    }
}
