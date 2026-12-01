namespace LingZhouOptimizer
{
    /// <summary>
    /// 原版 LingZhouPinJie 数值（1~6 品），来源：
    /// Res/Effect/json/d_EndlessSea.py.lingzhoupingjiebiao.json
    ///
    /// 这里只放游戏原版数据，不要塞本 Mod 的默认值——本 Mod 的默认值在 ModConfig 里，
    /// 统一带 Default 前缀。改表时以本类为基准做「原版 × 配置」的换算。
    /// </summary>
    public static class Vanilla
    {
        /// <summary>品阶数量：一品~六品。</summary>
        public const int TierCount = 6;

        /// <summary>品阶名，对应表键 "1"~"6"。</summary>
        public static readonly string[] Names = ["一品", "二品", "三品", "四品", "五品", "六品"];

        /// <summary>耐久上限：10/20/50/90/140/200。</summary>
        public static readonly int[] Naijiu = [10, 20, 50, 90, 140, 200];

        /// <summary>速度：1/2/5/10/16/22，对应每格 29/28/25/20/14/8 天。</summary>
        public static readonly int[] Speed = [1, 2, 5, 10, 16, 22];

        /// <summary>防御：1/2/5/9/14/20。</summary>
        public static readonly int[] Defense = [1, 2, 5, 9, 14, 20];

        /// <summary>修理单价（灵石/点）：100/120/140/160/180/200。</summary>
        public static readonly int[] Xiuli = [100, 120, 140, 160, 180, 200];
    }
}
