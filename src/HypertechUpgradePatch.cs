using System;
using HarmonyLib;
using UnityEngine;

namespace CheaperSuperTurbineUpgrade
{
	[HarmonyPatch(typeof(MaterialDirectory), "MetalIngot")]
	internal static class MetalIngotFactoryPatch
	{
		[HarmonyPostfix]
		private static void Postfix(GameItem __result)
		{
			try
			{
				UpgradeRules.Attach(__result);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[CheaperSuperTurbineUpgrade] 挂载失败：" + ex);
			}
		}
	}

	[HarmonyPatch(typeof(MaterialDirectory), "Electronic")]
	internal static class ElectronicFactoryPatch
	{
		[HarmonyPostfix]
		private static void Postfix(GameItem __result)
		{
			try
			{
				UpgradeRules.Attach(__result);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[CheaperSuperTurbineUpgrade] 挂载失败：" + ex);
			}
		}
	}
}
