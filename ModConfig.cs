using BepInEx.Configuration;

namespace LingZhouOptimizer
{
    /// <summary>
    /// 配置定义。原版数值在 <see cref="Vanilla"/>，本 Mod 自己的默认值统一带 Default 前缀，
    /// 与下面的 ConfigEntry 字段区分开：Default* 是「出厂设置」，不带前缀的是玩家可改的配置项。
    ///
    /// 速度用滑条（0~30，原生控件就是滑条最好用），防御用填空 int（要精确卡 2/6/16/28 断点），
    /// 耐久用倍率（填空 float）。说明文字按品阶写具体原版值，不堆一整串数字。
    /// </summary>
    public static class ModConfig
    {
        /// <summary>默认速度（本 Mod 的默认值，不是原版；原版见 Vanilla.Speed）：3/8/15/20/26/29。</summary>
        public static readonly int[] DefaultSpeeds = [3, 8, 15, 20, 26, 29];

        /// <summary>默认耐久倍率（原版 = 1.0）。</summary>
        public const float DefaultDurabilityMultiplier = 4f;

        /// <summary>1~6 品速度，滑条 0~30。每格耗时 = 30 - 速度。</summary>
        public static ConfigEntry<int>[] Speeds;

        /// <summary>1~6 品防御，填空 int，对海上雷云伤害按绝对值减伤。默认值取原版。</summary>
        public static ConfigEntry<int>[] Defenses;

        /// <summary>耐久上限倍率，作用于原版 Naijiu。1.0 = 原版（10/20/50/90/140/200）。</summary>
        public static ConfigEntry<float> DurabilityMultiplier;

        public static void Init(ConfigFile config)
        {
            Speeds = new ConfigEntry<int>[Vanilla.TierCount];
            Defenses = new ConfigEntry<int>[Vanilla.TierCount];

            for (int i = 0; i < Vanilla.TierCount; i++)
            {
                string tier = Vanilla.Names[i];

                // ---------- 速度：滑条 ----------
                Speeds[i] = config.Bind(
                    "1.灵舟速度", KeyName(i), DefaultSpeeds[i],
                    new ConfigDescription(
                        $"原版{tier}速度{Vanilla.Speed[i]}，每格{30 - Vanilla.Speed[i]}天。" +
                        "每格耗时=30-速度，30即不耗时间。",
                        new AcceptableValueRange<int>(0, 30)
                    )
                );

                // ---------- 防御：填空 ----------
                Defenses[i] = config.Bind(
                    "2.灵舟防御", KeyName(i), Vanilla.Defense[i],
                    $"原版{tier}防御 {Vanilla.Defense[i]}。" +
                    "对海上雷云伤害按数值减伤：1~4级雷云伤害参考2/6/16/28，" +
                    "防御力大于对应值即可免疫对应强度雷云。"
                );
            }

            // ---------- 耐久：倍率 ----------
            // 上限 10000 写死在补丁的合法性检查里，超过按 1.0 处理（防止修理费 int 溢出）
            DurabilityMultiplier = config.Bind(
                "3.灵舟耐久", "耐久倍率", DefaultDurabilityMultiplier,
                $"作用于原版耐久上限（{string.Join("/", Vanilla.Naijiu)}）的倍率，" +
                "超过10000会回退为1，防止修理费溢出。" +
                "默认倍率为4，注意对已有存档调整此项时，可能会多出一笔高额修理费用"
            );
        }

        /// <summary>
        /// 配置管理器按键名的序数（UTF-16 码点）排序，中文数字的码点顺序是 一三二五六四，
        /// 会给键名加数字前缀强制出正确次序。
        /// </summary>
        private static string KeyName(int index)
        {
            return $"{index + 1}.{Vanilla.Names[index]}";
        }
    }
}
