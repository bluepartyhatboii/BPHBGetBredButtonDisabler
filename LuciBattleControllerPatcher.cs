using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UI;

namespace BPHBGetBredButtonDisabler
{
    [HarmonyPatch]
    public class LuciBattleControllerPatcher
    {
        static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(LuciBattleController), "RefreshGetBredButtons");
        }
        static bool Prefix(LuciBattleController __instance)
        {
            Button[] array = (Button[])typeof(LuciBattleController).GetField("getBredButtons", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(__instance);

            for (int i = 0; i < array.Length; i++)
            {
                array[i].gameObject.SetActive(false);
            }

            return false;
        }
    }
}
