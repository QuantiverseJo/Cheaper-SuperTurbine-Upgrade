using System;
using UnityEngine;

namespace CheaperSuperTurbineUpgrade
{
	internal static class UpgradeRules
	{
		private static readonly Func<GameItem, GameItem, bool> MayDelegate = MayTarget;
		private static readonly Func<GameItem, GameItem, bool> CanDelegate = CanTarget;
		private static readonly Action<GameItem, GameItem> OnDelegate = OnTarget;

		private static bool enabled = true;

		internal static bool IsEnabled
		{
			get
			{
				return enabled;
			}
		}

		internal static void SetEnabled(bool value)
		{
			enabled = value;
		}

		internal static void Attach(GameItem item)
		{
			if (item == null || !IsEnabled)
			{
				return;
			}

			if (!Contains(item.mayThisTargetItemFunc, MayDelegate))
			{
				item.mayThisTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(item.mayThisTargetItemFunc, MayDelegate);
			}

			if (!Contains(item.canThisTargetItemFunc, CanDelegate))
			{
				item.canThisTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(item.canThisTargetItemFunc, CanDelegate);
			}

			if (!Contains(item.onThisTargetItemFunc, OnDelegate))
			{
				item.onThisTargetItemFunc = (Action<GameItem, GameItem>)Delegate.Combine(item.onThisTargetItemFunc, OnDelegate);
			}
		}

		internal static bool MayTarget(GameItem source, GameItem target)
		{
			return IsEnabled && IsValidPair(source, target);
		}

		internal static bool CanTarget(GameItem source, GameItem target)
		{
			return IsEnabled && IsValidPair(source, target);
		}

		internal static void OnTarget(GameItem source, GameItem target)
		{
			if (!IsEnabled)
			{
				return;
			}

			if (!IsSupportedMaterial(source) || !CanUpgradeTarget(target))
			{
				return;
			}

			try
			{
				MachineTurboBoosterAdv.UpgradeHypertech(target);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[CheaperSuperTurbineUpgrade] 升级执行失败：" + ex);
				return;
			}

			try
			{
				if (AudioManager.Instance != null)
				{
					AudioManager.Instance.Play2("turbo");
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[CheaperSuperTurbineUpgrade] 升级音效播放失败：" + ex);
			}

			try
			{
				StartingPerkContent.ConsumeUpgradeMaterial(source);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[CheaperSuperTurbineUpgrade] 消耗材料失败：" + ex);
			}
		}

		private static bool IsValidPair(GameItem source, GameItem target)
		{
			if (source == null || target == null)
			{
				return false;
			}

			return GeneralHelper.IsItemOwned(source) && GeneralHelper.IsItemOwned(target) && IsSupportedMaterial(source) && CanUpgradeTarget(target);
		}

		private static bool IsSupportedMaterial(GameItem source)
		{
			if (source == null)
			{
				return false;
			}

			return source.IsID("common_electronic") || source.IsID("metal_ingot");
		}

		private static bool CanUpgradeTarget(GameItem target)
		{
			if (target == null)
			{
				return false;
			}

			return MachineTurboBoosterAdv.CanUpgradeHypertech(target);
		}

		private static bool Contains(Delegate current, Delegate candidate)
		{
			if (current == null || candidate == null)
			{
				return false;
			}

			Delegate[] invocationList = current.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				if (invocationList[i].Method == candidate.Method && invocationList[i].Target == candidate.Target)
				{
					return true;
				}
			}

			return false;
		}
	}
}
