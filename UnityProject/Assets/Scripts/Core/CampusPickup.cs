using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// 校园里可以直接拾取的必需品，或需要另一件必需品才能打开的柜子。
    /// 不参与解谜计数，只负责让某些上锁房间的必需品来自校园各处。
    /// </summary>
    public class CampusPickup : Interactable
    {
        public string item;
        public string needItem;
        public string label = "物品";
        public string lockedToast = "锁着，需要另一件必需品。";
        public Transform lid;
        public Vector3 lidOpenEuler;
        public GameObject[] hideOnPickup;
        public GameObject[] showOnPickup;
        public bool taken;

        public override string GetPrompt()
        {
            if (taken || string.IsNullOrEmpty(item)) return "";
            GameManager g = GameManager.I;
            if (!string.IsNullOrEmpty(needItem) && g != null && !g.HasItem(needItem))
                return "开锁 · " + label + "（需要 " + needItem + "）";
            if (!string.IsNullOrEmpty(needItem)) return "F  打开 · " + label;
            return "F  拾取 · " + label;
        }

        public override void Interact()
        {
            if (taken || string.IsNullOrEmpty(item)) return;
            GameManager g = GameManager.I;
            if (g == null) return;
            if (!string.IsNullOrEmpty(needItem) && !g.HasItem(needItem))
            {
                g.UI.ShowToast(lockedToast, GameUtil.Hex("FF8C69"));
                g.Audio.PlayError();
                return;
            }
            taken = true;
            bool wasNew = !g.HasItem(item);
            g.AddItem(item);
            if (g.Audio != null) g.Audio.PlaySolveChime(transform.position);
            NecessityDef d = NecessityCatalog.Find(item);
            string tail = d != null ? " · " + d.useText : "";
            if (wasNew && g.UI != null)
                g.UI.ShowToast("获得必需品：" + item + tail, GameUtil.Hex(NecessityCatalog.HexOf(item)));
            if (lid != null) lid.localEulerAngles = lidOpenEuler;
            if (hideOnPickup != null) for (int i = 0; i < hideOnPickup.Length; i++) if (hideOnPickup[i] != null) hideOnPickup[i].SetActive(false);
            if (showOnPickup != null) for (int i = 0; i < showOnPickup.Length; i++) if (showOnPickup[i] != null) showOnPickup[i].SetActive(true);
            Collider c = GetComponent<Collider>();
            if (c != null) c.enabled = false;
        }
    }
}
