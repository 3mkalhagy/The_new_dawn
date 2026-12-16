using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MedievalEmpires.Factions;

namespace MedievalEmpires.Politics
{
    /// <summary>Lightweight, touch-first diplomacy screen. Add to the campaign object and call Initialize.</summary>
    public class DiplomacyMobileUI : MonoBehaviour
    {
        public Color background = new Color(0.075f, 0.09f, 0.10f, 0.98f);
        public Color panel = new Color(0.13f, 0.16f, 0.16f, 1f);
        public Color gold = new Color(0.78f, 0.62f, 0.32f, 1f);
        public Color muted = new Color(0.70f, 0.73f, 0.70f, 1f);
        private DiplomacySystem diplomacy;
        private List<FactionData> factions;
        private FactionData selected;
        private Canvas canvas;
        private Text details;
        private Transform listRoot;
        private Text status;

        public void Initialize(List<FactionData> factionList, DiplomacySystem system)
        {
            factions = factionList; diplomacy = system;
            if (factions == null || diplomacy == null) return;
            Build();
            if (factions.Count > 0) Select(factions[0]);
        }

        private void Build()
        {
            GameObject root = new GameObject("DiplomacyCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 30;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(720, 1280); scaler.matchWidthOrHeight = 0.5f;
            RectTransform page = Rect(root.transform, "Page", new Vector2(0,0), new Vector2(1,1), Vector2.zero, Vector2.zero);
            Image pageBg = page.gameObject.AddComponent<Image>(); pageBg.color = background;
            VerticalLayoutGroup layout = page.gameObject.AddComponent<VerticalLayoutGroup>(); layout.padding = new RectOffset(22,22,24,20); layout.spacing = 14; layout.childControlHeight = false; layout.childForceExpandHeight = false; layout.childControlWidth = true; layout.childForceExpandWidth = true;

            Text heading = Label(page, "الدبلوماسية", 34, gold, 64, TextAnchor.MiddleCenter);
            Label(page, "العلاقات • التحالفات • الأسر الحاكمة", 19, muted, 34, TextAnchor.MiddleCenter);
            RectTransform content = Rect(page, "Content", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            LayoutElement contentLE = content.gameObject.AddComponent<LayoutElement>(); contentLE.flexibleHeight = 1;
            HorizontalLayoutGroup columns = content.gameObject.AddComponent<HorizontalLayoutGroup>(); columns.spacing = 12; columns.childControlHeight = true; columns.childControlWidth = true; columns.childForceExpandHeight = true; columns.childForceExpandWidth = true;
            GameObject left = Panel(content, "الممالك", 0.42f); GameObject right = Panel(content, "التفاصيل", 0.58f);
            listRoot = left.transform.Find("Body");
            details = Label(right.transform.Find("Body"), "اختر مملكة", 22, Color.white, 100, TextAnchor.UpperRight);
            status = Label(page, "اختر مملكة لعرض علاقتك بها", 18, gold, 38, TextAnchor.MiddleCenter);
            RefreshFactionList();
        }

        private GameObject Panel(Transform parent, string title, float width)
        {
            GameObject go = new GameObject(title, typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement)); go.transform.SetParent(parent,false); go.GetComponent<Image>().color = panel;
            LayoutElement le = go.GetComponent<LayoutElement>(); le.flexibleWidth = width; le.minWidth = 0;
            VerticalLayoutGroup v = go.GetComponent<VerticalLayoutGroup>(); v.padding = new RectOffset(12,12,12,12); v.spacing = 10; v.childControlHeight = false; v.childForceExpandHeight = false;
            Label(go.transform,title,22,gold,42,TextAnchor.MiddleCenter);
            GameObject body = new GameObject("Body", typeof(RectTransform), typeof(VerticalLayoutGroup)); body.transform.SetParent(go.transform,false);
            LayoutElement bodyLE = body.AddComponent<LayoutElement>(); bodyLE.flexibleHeight = 1;
            VerticalLayoutGroup b = body.GetComponent<VerticalLayoutGroup>(); b.spacing=9; b.childControlHeight=false; b.childForceExpandHeight=false; b.childControlWidth=true; b.childForceExpandWidth=true;
            return go;
        }

        private void RefreshFactionList()
        {
            if (listRoot == null) return;
            for (int i=listRoot.childCount-1;i>=0;i--) Destroy(listRoot.GetChild(i).gameObject);
            foreach (FactionData faction in factions)
            {
                FactionData item=faction;
                Button b=MakeButton(listRoot, item.displayName, 54, item==selected ? gold : muted, () => Select(item));
                b.GetComponentInChildren<Text>().fontSize=20;
            }
        }

        private void Select(FactionData faction)
        {
            selected=faction; RefreshFactionList();
            Transform actionBody = details.transform.parent;
            for (int i = actionBody.childCount - 1; i >= 0; i--)
                if (actionBody.GetChild(i) != details.transform) Destroy(actionBody.GetChild(i).gameObject);
            KingdomRelation relation=diplomacy.GetRelation("player", selected.id);
            int score=relation==null?0:relation.score; int trust=relation==null?50:relation.trust;
            bool ally=diplomacy.HasTreaty("player",selected.id,TreatyType.DefensivePact);
            details.text = selected.displayName+"\nالحاكم: "+selected.rulerName+"\nالقوة العسكرية: "+selected.militaryStrength;
            AddMetric("العلاقة الدبلوماسية", score, -100, 100);
            AddMetric("الثقة", trust, 0, 100);
            int maxStrength = 1;
            foreach (FactionData f in factions) if (f != null && f.militaryStrength > maxStrength) maxStrength = f.militaryStrength;
            AddMetric("القوة العسكرية", selected.militaryStrength, 0, maxStrength);
            AddMetric("التحالف الدفاعي", ally ? 100 : 0, 0, 100, ally ? "قائم" : "غير موجود");
            AddAction("إرسال هدية", () => { diplomacy.ApplyAction("player",selected.id,DiplomaticAction.Gift,8,"هدية ملكية"); Select(selected); Notice("أُرسلت الهدية وتحسنت العلاقة."); });
            AddAction("تحسين العلاقات", () => { diplomacy.ApplyAction("player",selected.id,DiplomaticAction.ImproveRelations,5,"محادثات دبلوماسية"); Select(selected); Notice("تحسنت العلاقات قليلاً."); });
            AddAction("اتفاق تجاري", () => { diplomacy.SignTreaty("player",selected.id,TreatyType.TradeAgreement,12); Select(selected); Notice("تم تسجيل الاتفاق التجاري."); });
            AddAction("حلف دفاعي", () => { bool ok=diplomacy.SignTreaty("player",selected.id,TreatyType.DefensivePact,12); Select(selected); Notice(ok?"تم توقيع الحلف الدفاعي.":"تعذر توقيع الحلف حالياً."); });
            AddAction("اقتراح زواج ملكي", () => { bool ok=diplomacy.ArrangeRoyalMarriage("player",selected.id,"ولي العهد","أميرة من الأسرة الحاكمة",true); Select(selected); Notice(ok?"تم توثيق الزواج الملكي المقترح.":"تعذر إتمام الزواج؛ قد تكون هناك رابطة قائمة أو حرب."); });
            AddAction("إرسال إهانة", () => { diplomacy.ApplyAction("player",selected.id,DiplomaticAction.Insult,-12,"إهانة دبلوماسية"); Select(selected); Notice("ساءت العلاقة مع هذه المملكة."); });
        }

        // Compact red-to-green indicators designed for narrow mobile screens.
        private void AddMetric(string title, int value, int min, int max, string valueLabel = null)
        {
            Transform body = details.transform.parent;
            float normalized = Mathf.InverseLerp(min, Mathf.Max(min + 1, max), value);
            Color barColor = Color.Lerp(new Color(0.78f, 0.20f, 0.17f, 1f),
                                        new Color(0.20f, 0.68f, 0.34f, 1f), normalized);
            Label(body, title + "  " + (valueLabel ?? value.ToString()), 16, muted, 26, TextAnchor.MiddleRight);
            GameObject track = new GameObject(title + "_Bar", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(body, false);
            track.GetComponent<Image>().color = new Color(0.20f, 0.21f, 0.20f, 1f);
            LayoutElement trackLayout = track.GetComponent<LayoutElement>();
            trackLayout.minHeight = 13; trackLayout.preferredHeight = 13; trackLayout.flexibleWidth = 1;
            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = new Vector2(normalized, 1f);
            fillRect.offsetMin = Vector2.zero; fillRect.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().color = barColor;
        }

        private void AddAction(string title, System.Action action)
        {
            Transform body=details.transform.parent;
            Button button=MakeButton(body,title,48,Color.white,action); button.transform.SetAsLastSibling();
        }
        private void Notice(string message) { if(status!=null) status.text=message; }
        private string RelationName(int value) { if(value>=60)return "ودية جداً"; if(value>=25)return "ودية"; if(value<=-60)return "عدائية جداً"; if(value<=-25)return "متوترة"; return "محايدة"; }

        private Button MakeButton(Transform parent,string title,int height,Color textColor,System.Action action)
        {
            GameObject go=new GameObject(title,typeof(Image),typeof(Button),typeof(LayoutElement)); go.transform.SetParent(parent,false);
            go.GetComponent<Image>().color=new Color(0.22f,0.25f,0.23f,1f); go.GetComponent<LayoutElement>().minHeight=height;
            Button button=go.GetComponent<Button>(); button.onClick.AddListener(()=>action());
            Text label=Label(go.transform,title,18,textColor,height,TextAnchor.MiddleCenter); label.raycastTarget=false;
            return button;
        }
        private GameObject PanelRoot(Transform parent) { return parent.gameObject; }
        private Text Label(Transform parent,string value,int size,Color color,int height,TextAnchor anchor)
        {
            GameObject go=new GameObject("Text",typeof(RectTransform),typeof(Text),typeof(LayoutElement)); go.transform.SetParent(parent,false);
            Text t=go.GetComponent<Text>(); t.text=value; t.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize=size; t.color=color; t.alignment=anchor; t.horizontalOverflow=HorizontalWrapMode.Wrap; t.verticalOverflow=VerticalWrapMode.Overflow;
            go.GetComponent<LayoutElement>().minHeight=height; return t;
        }
        private RectTransform Rect(Transform parent,string name,Vector2 amin,Vector2 amax,Vector2 min,Vector2 max)
        { GameObject go=new GameObject(name,typeof(RectTransform)); go.transform.SetParent(parent,false); RectTransform r=go.GetComponent<RectTransform>(); r.anchorMin=amin;r.anchorMax=amax;r.offsetMin=min;r.offsetMax=max;return r; }
    }
}
