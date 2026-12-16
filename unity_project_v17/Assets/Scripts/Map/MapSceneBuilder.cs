using System;
using System.Collections.Generic;
using UnityEngine;

namespace MedievalEmpires.Map
{
    [Serializable] public class MapFactionData { public string id; public string name; public string mapColor; }
    [Serializable] public class MapLocationData { public string id; public string name; public string type; public string region; public string owner; public string parentId; public float longitude; public float latitude; public int population; public float mapScale; }
    [Serializable] public class MapBoundaryPoint { public float longitude; public float latitude; }
    [Serializable] public class MapTerritoryData { public string id; public string name; public string owner; public string lineColor; public MapBoundaryPoint[] boundary; }
    [Serializable] public class WorldMapData { public int year; public string mapProjection; public string coordinateNote; public string territoryColorsNote; public MapFactionData[] factions; public MapLocationData[] locations; public MapTerritoryData[] territories; }

    public class MapSceneBuilder : MonoBehaviour
    {
        [SerializeField] private TextAsset mapJson;
        [SerializeField] private float coordinateScale = 0.1f;
        [SerializeField] private bool showVillageLabels = false;
        private readonly Dictionary<string, Color> factionColors = new Dictionary<string, Color>();
        private static Sprite markerSprite;

        private void Start()
        {
            if (mapJson == null) { Debug.LogError("Assign world_map_1250.json in the Inspector."); return; }
            var data = JsonUtility.FromJson<WorldMapData>(mapJson.text);
            if (data == null || data.locations == null) { Debug.LogError("Invalid world map JSON."); return; }
            foreach (var f in data.factions)
                if (ColorUtility.TryParseHtmlString(f.mapColor, out var c)) factionColors[f.id] = c;
            if (markerSprite == null) markerSprite = CreateCircleSprite();
            if (data.territories != null)
                foreach (var territory in data.territories) CreateTerritoryBoundary(territory);
            foreach (var location in data.locations) CreateMarker(location);
            Debug.Log($"Medieval Empires map loaded: {data.year}; {data.locations.Length} locations.");
        }


        private void CreateTerritoryBoundary(MapTerritoryData territory)
        {
            if (territory == null || territory.boundary == null || territory.boundary.Length < 3) return;
            var go = new GameObject("TerritoryBoundary_" + territory.id);
            go.transform.SetParent(transform, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.loop = true;
            line.positionCount = territory.boundary.Length;
            line.widthMultiplier = 0.075f;
            line.material = new Material(Shader.Find("Sprites/Default"));
            if (ColorUtility.TryParseHtmlString(territory.lineColor, out var boundaryColor))
                line.startColor = line.endColor = boundaryColor;
            else
                line.startColor = line.endColor = Color.yellow;
            line.sortingOrder = -2;
            for (int i = 0; i < territory.boundary.Length; i++)
            {
                var point = territory.boundary[i];
                line.SetPosition(i, new Vector3(point.longitude * coordinateScale,
                    point.latitude * coordinateScale, 0.15f));
            }
        }

        private void CreateMarker(MapLocationData location)
        {
            Vector3 p = new Vector3(location.longitude * coordinateScale, location.latitude * coordinateScale, 0);
            var go = new GameObject("Map_" + location.id);
            go.transform.SetParent(transform, false);
            go.transform.position = p;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = markerSprite;
            sr.color = factionColors.TryGetValue(location.owner, out var c) ? c : Color.gray;
            float size = location.type == "City" ? 0.22f : location.type == "Castle" ? 0.14f : location.type == "Port" ? 0.12f : 0.075f;
            if (location.type == "Port") sr.color = new Color(0.10f, 0.72f, 0.92f);
            go.transform.localScale = new Vector3(size, size, 1);
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.8f;
            var click = go.AddComponent<MapMarkerClick>();
            click.Initialize(location.name, location.type, location.owner, location.parentId);
            if (location.type != "Village" || showVillageLabels) AddLabel(go.transform, location.name, location.type == "City" ? 0.22f : 0.13f);
        }

        private void AddLabel(Transform parent, string value, float offset)
        {
            var label = new GameObject("Label");
            label.transform.SetParent(parent, false);
            label.transform.localPosition = new Vector3(offset, offset, -0.1f);
            var tm = label.AddComponent<TextMesh>();
            tm.text = value; tm.characterSize = 0.12f; tm.fontSize = 36;
            tm.anchor = TextAnchor.MiddleLeft; tm.alignment = TextAlignment.Left;
            tm.color = new Color(0.12f, 0.10f, 0.08f);
        }

        private Sprite CreateCircleSprite()
        {
            const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            for (int y=0;y<n;y++) for (int x=0;x<n;x++)
            { float dx=(x+0.5f-n/2f)/(n/2f), dy=(y+0.5f-n/2f)/(n/2f); tex.SetPixel(x,y,dx*dx+dy*dy<=1?Color.white:Color.clear); }
            tex.Apply(); return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(0.5f,0.5f),n);
        }
    }

    public class MapMarkerClick : MonoBehaviour
    {
        private string locationName, locationType, owner, parentId;
        public void Initialize(string n, string t, string o, string p) { locationName=n; locationType=t; owner=o; parentId=p; }
        private void OnMouseDown() { Debug.Log($"Selected: {locationName} | {locationType} | Owner: {owner} | Parent: {parentId}"); }
    }
}
