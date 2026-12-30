using System;
using UnityEngine;

namespace SchoolEscape
{
    public enum AppState { Menu, Lobby, Playing, Ended }
    public enum NetRole { None, Host, Client }
    public enum PuzzleMode { Quick50 = 50, Full100 = 100 }

    public enum PuzzleKind
    {
        Keypad = 0,
        Simon = 1,
        DialLock = 2,
        LogicGrid = 3,
        SortOrder = 4,
        Caesar = 5,
        Quiz = 6,
        Valve = 7,
        LightsOut = 8,
        WordScramble = 9,
        /// <summary>寻物：搜查抽屉、柜子等藏物点，直接获得物品。</summary>
        Search = 10,
        /// <summary>用物：把背包里的物品用到正确的地方，直接获得新物品。</summary>
        UseItem = 11
    }

    [Serializable]
    public class PuzzleDef
    {
        public int id;
        public int zone;
        public int slot;
        public PuzzleKind kind;
        public string title;
        public string prompt;
        public string hint;
        public string answer;
        public string[] data;
        /// <summary>世界里这件物品/家具的普通名称（不展示谜题标题）。</summary>
        public string objectName;
        /// <summary>使用/开启它之前需要的背包物品；为空表示不需要。</summary>
        public string needItem;
        /// <summary>完成后获得的背包物品；为空表示没有物品奖励。</summary>
        public string rewardItem;
        /// <summary>获得物品时显示的一句话描述（线索也写在里面，并同步到聊天记录）。</summary>
        public string rewardDesc;

        public string ZoneTitle
        {
            get { return ZoneInfo.All[zone].name + " · " + ZoneInfo.All[zone].subtitle; }
        }
    }

    [Serializable]
    public class ZoneInfo
    {
        public string name;
        public string subtitle;
        public string blurb;
        public Color accent;
        public Color wall;
        public Color floor;
        public string floorStyle;

        public static readonly ZoneInfo[] All =
        {
            new ZoneInfo { name = "门厅", subtitle = "入学密令", blurb = "校门在身后合上，电子屏亮起第一道密令。", accent = GameUtil.Hex("F2C14E"), wall = GameUtil.Hex("8E7F72"), floor = GameUtil.Hex("56606E"), floorStyle = "tile" },
            new ZoneInfo { name = "教务处", subtitle = "档案疑云", blurb = "泛黄的档案里，藏着被撕掉的那一页。", accent = GameUtil.Hex("E0A458"), wall = GameUtil.Hex("907762"), floor = GameUtil.Hex("5B4536"), floorStyle = "planks" },
            new ZoneInfo { name = "高一(1)班", subtitle = "黑板暗号", blurb = "粉笔灰还没落下，黑板上留着没有擦净的暗号。", accent = GameUtil.Hex("7FB3D5"), wall = GameUtil.Hex("8A927F"), floor = GameUtil.Hex("6B5A45"), floorStyle = "planks" },
            new ZoneInfo { name = "化学实验室", subtitle = "试剂密码", blurb = "试剂瓶在月光里泛着微光，每一滴都有它的位置。", accent = GameUtil.Hex("58D68D"), wall = GameUtil.Hex("71897F"), floor = GameUtil.Hex("414E52"), floorStyle = "tile" },
            new ZoneInfo { name = "图书馆", subtitle = "古籍书架", blurb = "书页之间夹着线索，安静的空气里像有人在翻书。", accent = GameUtil.Hex("D4A373"), wall = GameUtil.Hex("7B6650"), floor = GameUtil.Hex("4E3626"), floorStyle = "planks" },
            new ZoneInfo { name = "计算机房", subtitle = "数据迷宫", blurb = "屏幕一排排亮着幽蓝的光，防火墙背后还有一道门。", accent = GameUtil.Hex("5DADE2"), wall = GameUtil.Hex("5E7183"), floor = GameUtil.Hex("3A4A57"), floorStyle = "tile" },
            new ZoneInfo { name = "美术教室", subtitle = "调色谜题", blurb = "画架上的颜色还没干，调色盘旁藏着未完成的答案。", accent = GameUtil.Hex("F1948A"), wall = GameUtil.Hex("9C8876"), floor = GameUtil.Hex("75604B"), floorStyle = "planks" },
            new ZoneInfo { name = "音乐教室", subtitle = "琴键乐章", blurb = "空教室里响起最后一个音符，琴键自己轻轻跳了一下。", accent = GameUtil.Hex("BB8FCE"), wall = GameUtil.Hex("857781"), floor = GameUtil.Hex("4A3B33"), floorStyle = "planks" },
            new ZoneInfo { name = "体育馆", subtitle = "器材密码", blurb = "记分牌停在终场前一秒，体育馆里只剩下回声。", accent = GameUtil.Hex("F4D03F"), wall = GameUtil.Hex("8F9279"), floor = GameUtil.Hex("8A6B45"), floorStyle = "planks" },
            new ZoneInfo { name = "天文台", subtitle = "星轨终点", blurb = "望远镜对准夜空，星轨连成离开这里的最后一把钥匙。", accent = GameUtil.Hex("85C1E9"), wall = GameUtil.Hex("3F4B66"), floor = GameUtil.Hex("252C40"), floorStyle = "tile" }
        };
    }

    public static class GameUtil
    {
        public static Color Hex(string hex, float alpha = 1f)
        {
            Color c;
            if (!ColorUtility.TryParseHtmlString("#" + hex.TrimStart('#'), out c)) c = Color.white;
            c.a = alpha;
            return c;
        }

        public static Color WithA(Color c, float a)
        {
            c.a = a;
            return c;
        }

        public static string KindName(PuzzleKind k)
        {
            switch (k)
            {
                case PuzzleKind.Keypad: return "密码门禁";
                case PuzzleKind.Simon: return "记忆灯序";
                case PuzzleKind.DialLock: return "转盘密锁";
                case PuzzleKind.LogicGrid: return "行列推理";
                case PuzzleKind.SortOrder: return "时序排序";
                case PuzzleKind.Caesar: return "凯撒密文";
                case PuzzleKind.Quiz: return "知识问答";
                case PuzzleKind.Valve: return "联动阀门";
                case PuzzleKind.LightsOut: return "熄灯矩阵";
                case PuzzleKind.Search: return "搜寻线索";
                case PuzzleKind.UseItem: return "使用物品";
                default: return "字母重组";
            }
        }

        public static string KindIcon(PuzzleKind k)
        {
            switch (k)
            {
                case PuzzleKind.Keypad: return "⌨";
                case PuzzleKind.Simon: return "◈";
                case PuzzleKind.DialLock: return "◎";
                case PuzzleKind.LogicGrid: return "▦";
                case PuzzleKind.SortOrder: return "⇅";
                case PuzzleKind.Caesar: return "✎";
                case PuzzleKind.Quiz: return "?";
                case PuzzleKind.Valve: return "⚙";
                case PuzzleKind.LightsOut: return "✦";
                case PuzzleKind.Search: return "搜";
                case PuzzleKind.UseItem: return "用";
                default: return "A";
            }
        }

        public static Color KindColor(PuzzleKind k)
        {
            switch (k)
            {
                case PuzzleKind.Keypad: return Hex("F9B04F");
                case PuzzleKind.Simon: return Hex("F26D6D");
                case PuzzleKind.DialLock: return Hex("E3C567");
                case PuzzleKind.LogicGrid: return Hex("77C8E8");
                case PuzzleKind.SortOrder: return Hex("F58FB0");
                case PuzzleKind.Caesar: return Hex("B79CF0");
                case PuzzleKind.Quiz: return Hex("6FD6A8");
                case PuzzleKind.Valve: return Hex("F0A35E");
                case PuzzleKind.LightsOut: return Hex("7B9CF5");
                case PuzzleKind.Search: return Hex("F4D58D");
                case PuzzleKind.UseItem: return Hex("F5A25D");
                default: return Hex("E88BD0");
            }
        }

        public static string Normalize(string s)
        {
            if (s == null) return "";
            return s.Trim().ToUpperInvariant().Replace(" ", "");
        }

        public static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return string.Format("{0:00}:{1:00}", total / 60, total % 60);
        }

        public static string FormatDuration(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int m = total / 60;
            int s = total % 60;
            return m > 0 ? m + " 分 " + s + " 秒" : s + " 秒";
        }

        public static Color Shade(Color c, float mul)
        {
            return new Color(Mathf.Clamp01(c.r * mul), Mathf.Clamp01(c.g * mul), Mathf.Clamp01(c.b * mul), c.a);
        }
    }
}
