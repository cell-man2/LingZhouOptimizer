using System;
using HarmonyLib;
using Newtonsoft.Json.Linq;

namespace LingZhouOptimizer.Patches
{
    /// <summary>
    /// 在 YSJSONHelper.InitJSONClassData 之后把配置写进 LingZhouPinJie。
    ///
    /// 时序：LingZhouPinJie 在 jsonData.InitLogic() 读取（jsonData.cs:1019，InitJObject），
    /// InitJSONClassData 在其之后执行，此时表已就绪；运行时的消费方（MapSeaCompent、
    /// UIMapSea、EquipItem、UIXiuChuanPanel）都从这个 JObject 现取，不需要重建字典。
    ///
    /// 日志不写插件名前缀：BepInEx 已在行首加了 [Cell的灵舟优化]。
    /// </summary>
    [HarmonyPatch(typeof(YSJSONHelper), "InitJSONClassData")]
    public static class InitJSONPatch
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            if (jsonData.instance == null)
            {
                Main.Log.LogWarning("jsonData 尚未就绪，跳过灵舟数值应用。");
                return;
            }

            JObject table = jsonData.instance.LingZhouPinJie;
            if (table == null || table.Count == 0)
            {
                Main.Log.LogWarning("jsonData.instance.LingZhouPinJie 为空，无法应用灵舟数值。");
                return;
            }

            // 10000 倍以上会让修理费突破 int 上限、溢出成负数（反而倒贴灵石），
            // 超出范围一律回退到 1.0，不夹到边界，避免玩家以为自己改成功了
            float mul = ModConfig.DurabilityMultiplier.Value;
            if (float.IsNaN(mul) || float.IsInfinity(mul) || mul < 0f || mul > 10000f)
            {
                Main.Log.LogWarning($"耐久倍率{mul}超出有效范围（0~10000），按1.0处理。");
                mul = 1f;
            }

            int success = 0;

            for (int i = 0; i < Vanilla.TierCount; i++)
            {
                string key = (i + 1).ToString();

                if (table[key] is not JObject item)
                {
                    Main.Log.LogWarning($"LingZhouPinJie 缺少 \"{key}\" 条目，已跳过。");
                    continue;
                }

                int speed = Math.Min(30, Math.Max(0, ModConfig.Speeds[i].Value));
                int defense = Math.Max(0, ModConfig.Defenses[i].Value);

                // 倍率已在上面夹过上限，这里再保一层 int 边界
                double raw = Vanilla.Naijiu[i] * (double)mul;
                int naijiu = raw >= int.MaxValue
                    ? int.MaxValue
                    : Math.Max(1, (int)Math.Round(raw, MidpointRounding.AwayFromZero));

                item["speed"] = speed;
                item["Defense"] = defense;
                item["Naijiu"] = naijiu;
                item["xiuli"] = Vanilla.Xiuli[i];

                Main.Log.LogInfo(
                    $"已设置{i + 1}品灵舟属性：" +
                    $"速度 {speed}（{30 - speed} 天/格）|" +
                    $"防御 {defense}｜" +
                    $"耐久 {naijiu}"
                );

                success++;
            }

            Main.Log.LogInfo($"灵舟数值应用完成：成功 {success} 项。");
        }
    }
}
