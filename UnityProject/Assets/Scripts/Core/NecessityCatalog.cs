using System.Collections.Generic;
using UnityEngine;

namespace SchoolEscape
{
    /// <summary>一件「必需品」：来源、用途、可开启的房间（-1 表示不是房门，而是室外柜子等机关）。</summary>
    public class NecessityDef
    {
        public string item;
        public int gateZone;
        public string source;
        public string useText;
        public string desc;
        public string hex;
    }

    /// <summary>
    /// 必需品图鉴的数据源。开放校园里只有少数门锁着，每一把锁的必需品都能从其他区域获得，
    /// 并且所有必需品只增不消耗，保证不会出现「用完钥匙进不去」的死局。
    /// </summary>
    public static class NecessityCatalog
    {
        public static readonly NecessityDef[] All =
        {
            new NecessityDef
            {
                item = "教务处金钥匙", gateZone = 3,
                source = "教务处 · 解开本区全部谜题后从公文箱获得",
                useText = "打开【化学实验室】的门",
                desc = "沉甸甸的金钥匙，柄上刻着『实验室重地』。",
                hex = "F2C14E"
            },
            new NecessityDef
            {
                item = "门厅纪念章", gateZone = 4,
                source = "门厅 · 解开本区全部谜题后从照片墙木箱获得",
                useText = "打开【图书馆】旧阅览区的门",
                desc = "纪念章背面压着一枚旧图书馆的借阅徽记，门禁还能识别它。",
                hex = "D9A441"
            },
            new NecessityDef
            {
                item = "美术教室徽章", gateZone = 7,
                source = "美术教室 · 解开本区全部谜题后从画框修复箱获得",
                useText = "打开【音乐教室】的门",
                desc = "艺术组共用的铜质徽章，两间艺术教室的门锁通用。",
                hex = "E07A5F"
            },
            new NecessityDef
            {
                item = "体育馆门禁卡", gateZone = 8,
                source = "操场 · 看台最后一排的座椅上",
                useText = "打开【体育馆】的门",
                desc = "一张磨得发白的门禁卡，照片已经看不清了。",
                hex = "4CC9F0"
            },
            new NecessityDef
            {
                item = "停车棚钥匙", gateZone = -1,
                source = "食堂 · 打饭窗口旁的挂钩上",
                useText = "打开【停车棚】里上锁的工具柜",
                desc = "钥匙牌上写着『停车棚工具柜』。",
                hex = "A7C957"
            },
            new NecessityDef
            {
                item = "天文台铜钥匙", gateZone = 9,
                source = "停车棚 · 用【停车棚钥匙】打开工具柜后获得",
                useText = "打开【天文台】的门",
                desc = "一把很旧的铜钥匙，钥匙柄是星形的。",
                hex = "F4A261"
            }
        };

        public static NecessityDef Find(string item)
        {
            if (string.IsNullOrEmpty(item)) return null;
            for (int i = 0; i < All.Length; i++) if (All[i].item == item) return All[i];
            return null;
        }

        /// <summary>打开某间房需要的必需品；返回空字符串表示该房间不需要钥匙。</summary>
        public static string GateItem(int zone)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].gateZone == zone) return All[i].item;
            return "";
        }

        public static string SourceOf(string item)
        {
            NecessityDef d = Find(item);
            return d == null ? "来源未知" : d.source;
        }

        public static string UseOf(string item)
        {
            NecessityDef d = Find(item);
            return d == null ? "用途未知" : d.useText;
        }

        public static string HexOf(string item)
        {
            NecessityDef d = Find(item);
            return d == null ? "F2C14E" : d.hex;
        }

        public static bool IsGateItem(string item)
        {
            NecessityDef d = Find(item);
            return d != null;
        }

        public static int UnlockedCount(GameManager g)
        {
            int n = 0;
            for (int i = 0; i < All.Length; i++)
            {
                if (g != null && g.HasItem(All[i].item)) n++;
            }
            return n;
        }
    }
}
