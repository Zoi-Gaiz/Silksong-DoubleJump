using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Reflection;

namespace Silksong.DoubleJump
{
    [BepInPlugin("stebars.silksong.double-jump", "Double jump", "1.0.0")]
    public sealed class DoubleDamagePlugin : BaseUnityPlugin
    {
        internal static ManualLogSource LogSrc;
        //internal static ConfigEntry<float> DamageMult;

        private void Awake()
        {
            LogSrc = Logger;
            //DamageMult = Config.Bind("General", "PlayerDamageMultiplier", 2f, "Multiplier for all hero damage");

            var harmony = new Harmony("stebars.silksong.double-jump");
            harmony.PatchAll();

            //LogSrc.LogInfo($"Double Damage loaded. Multiplier = {DamageMult.Value}");
        }
    }
    [HarmonyPatch(typeof(HeroController), "DoDoubleJump")]
    internal static class Patch_HeroController_DoDoubleJump
    {
        private static void Postfix(HeroController __instance)
        {
            // 获取 doubleJump_steps 字段（假设为私有字段）
            FieldInfo doubleJumpStepsField = AccessTools.Field(typeof(HeroController), "doubleJump_steps");
            if (doubleJumpStepsField != null)
            {
                doubleJumpStepsField.SetValue(__instance, 1); // 设置为 1
            }


            // 获取 doubleJumped 字段（假设为私有字段）
            FieldInfo doubleJumpedField = AccessTools.Field(typeof(HeroController), "doubleJumped");
            if (doubleJumpedField != null)
            {
                doubleJumpedField.SetValue(__instance, false); // 设置为 false 以抵消原始赋值
            }

        }
    }
}


