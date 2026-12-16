using System;
using System.Collections.Generic;

namespace MedievalEmpires.Titles
{
    [Serializable]
    public class TitleDefinition
    {
        public string id;
        public string displayName;
        public string requiredAreaId;
        public float minimumRegionalControl;
        public float minimumReligiousLegitimacy;
        public bool requiresHolySite;
        public string requiredHolySiteId;
        public int minimumRecognitions;
        public string description;
    }

    [Serializable]
    public class TitleClaimResult
    {
        public bool eligible;
        public List<string> unmetConditions = new List<string>();
    }
}
