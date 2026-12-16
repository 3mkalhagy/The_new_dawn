using System;
using UnityEngine;

namespace MedievalEmpires.World
{
    [Serializable] public class BanditGroupDatabase { public BanditGroupDefinition[] groups; }
    [Serializable] public class BanditGroupDefinition { public string id; public string regionId; public string name; public string type; public string behavior; }
    public class BanditGroupCatalog : MonoBehaviour
    {
        public BanditGroupDatabase Database { get; private set; }
        private void Awake()
        {
            var asset = Resources.Load<TextAsset>("bandit_groups_1250");
            if (asset == null) { Debug.LogError("Bandit group data missing."); return; }
            Database = JsonUtility.FromJson<BanditGroupDatabase>(asset.text);
            Debug.Log("Regional bandit archetypes loaded: " + (Database?.groups?.Length ?? 0));
        }
    }
}
