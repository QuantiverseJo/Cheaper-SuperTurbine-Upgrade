using System;
using UnityEngine;

namespace CheaperSuperTurbineUpgrade
{
	public class ModEntry : IMod
	{
		private ModLog log;
		private string modId;

		public void Init(ModManifest manifest)
		{
			modId = manifest.ID;
			log = new ModLog(manifest);
			log.Log("初始化完成，id=" + modId);
		}

		public void OnEnable()
		{
			UpgradeRules.SetEnabled(true);
			ModHook.OnCreateTooltipLate += OnTooltipLate;
			if (log != null)
			{
				log.Log("已启用");
			}
		}

		public void OnDisable()
		{
			UpgradeRules.SetEnabled(false);
			ModHook.OnCreateTooltipLate -= OnTooltipLate;
			if (log != null)
			{
				log.Log("已停用");
			}
		}

		private void OnTooltipLate(RichTextBuilder builder, GameItem item)
		{
			if (builder == null || item == null || !UpgradeRules.IsEnabled)
			{
				return;
			}

			try
			{
				if (!item.IsTag(MachineTurboBoosterAdv.TURBO_BOOST_HYPERTECH))
				{
					return;
				}

				string text = ModHelper.GetLocalized(modId, "cheaper_superturbine_upgrade_hint", MachineTurboBoosterAdv.HYPERTECH_UPGRADE_RATE);
				builder.AddLine(text, ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[CheaperSuperTurbineUpgrade] tooltip 追加失败：" + ex);
			}
		}
	}
}
