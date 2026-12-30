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
            // 联机时由主机统一裁决并广播，保证房间内所有人共享同一份拾取与必需品进度。
            g.RequestPickup(this);
        }

        /// <summary>真正把这份必需品标记为已拾取并播放场景动画（主机裁决后由所有客户端一起执行）。</summary>
        public void MarkTaken()
        {
            if (taken) return;
            taken = true;
            if (lid != null) lid.localEulerAngles = lidOpenEuler;
            if (hideOnPickup != null) for (int i = 0; i < hideOnPickup.Length; i++) if (hideOnPickup[i] != null) hideOnPickup[i].SetActive(false);
            if (showOnPickup != null) for (int i = 0; i < showOnPickup.Length; i++) if (showOnPickup[i] != null) showOnPickup[i].SetActive(true);
            Collider c = GetComponent<Collider>();
            if (c != null) c.enabled = false;
        }
    }
}
