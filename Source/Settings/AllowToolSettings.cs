using System;
using System.Collections.Generic;
using AllowTool.Context;
using AllowTool.Settings;
using UnityEngine;
using Verse;

namespace AllowTool {
	/// <summary>
	/// Stores and draws vanilla ModSettings for all configurable Allow Tool features.
	/// </summary>
	public class AllowToolSettings : ModSettings {
		private const string DesignatorKeyPrefix = "show";
		private const string ReverseDesignatorKeyPrefix = "showrev";
		private const int SelectionLimitMin = 50;
		private const int SelectionLimitMax = 100000;
		private const int SelectionLimitStep = 50;

		public int SelectionLimitSetting = 200;
		public bool GlobalHotkeysSetting = true;
		public bool ContextOverlaySetting = true;
		public bool ContextWatermarkSetting = true;
		public bool ReplaceIconsSetting;
		public bool HaulWorktypeSetting = true;
		public bool FinishOffWorktypeSetting;
		public bool ExtendedContextActionSetting = true;
		public bool ReverseDesignatorPickSetting = true;
		public bool FinishOffSkillRequirement = true;
		public bool FinishOffUnforbidsSetting = true;
		public bool PartyHuntSetting = true;
		public bool StorageSpaceAlertSetting = true;

		public StripMineGlobalSettings StripMineSettings = new StripMineGlobalSettings();

		private Dictionary<string, bool> designatorToggles = new Dictionary<string, bool>();
		private Dictionary<string, bool> contextMenuToggles = new Dictionary<string, bool>();
		private Dictionary<string, bool> reverseDesignatorToggles = new Dictionary<string, bool>();

		private bool expandToolSettings;
		private bool expandProviderSettings;
		private bool expandReverseToolSettings;
		private Vector2 scrollPosition;
		private float lastContentHeight = 600f;
		private string selectionLimitBuffer;

		public override void ExposeData() {
			base.ExposeData();
			Scribe_Values.Look(ref GlobalHotkeysSetting, "globalHotkeys", true);
			Scribe_Values.Look(ref ContextOverlaySetting, "contextOverlay", true);
			Scribe_Values.Look(ref ContextWatermarkSetting, "contextWatermark", true);
			Scribe_Values.Look(ref ReplaceIconsSetting, "replaceIcons", false);
			Scribe_Values.Look(ref HaulWorktypeSetting, "haulUrgentlyWorktype", true);
			Scribe_Values.Look(ref FinishOffWorktypeSetting, "finishOffWorktype", false);
			Scribe_Values.Look(ref ExtendedContextActionSetting, "extendedContextActionKey", true);
			Scribe_Values.Look(ref ReverseDesignatorPickSetting, "reverseDesignatorPick", true);
			Scribe_Values.Look(ref FinishOffUnforbidsSetting, "finishOffUnforbids", true);
			Scribe_Values.Look(ref PartyHuntSetting, "partyHunt", true);
			Scribe_Values.Look(ref StorageSpaceAlertSetting, "storageSpaceAlert", true);
			Scribe_Values.Look(ref SelectionLimitSetting, "selectionLimit", 200);
			Scribe_Values.Look(ref FinishOffSkillRequirement, "finishOffSkill", true);

			Scribe_Collections.Look(ref designatorToggles, "designatorToggles", LookMode.Value, LookMode.Value);
			Scribe_Collections.Look(ref contextMenuToggles, "contextMenuToggles", LookMode.Value, LookMode.Value);
			Scribe_Collections.Look(ref reverseDesignatorToggles, "reverseDesignatorToggles", LookMode.Value, LookMode.Value);
			Scribe_Deep.Look(ref StripMineSettings, "stripMineSettings");

			if (designatorToggles == null) designatorToggles = new Dictionary<string, bool>();
			if (contextMenuToggles == null) contextMenuToggles = new Dictionary<string, bool>();
			if (reverseDesignatorToggles == null) reverseDesignatorToggles = new Dictionary<string, bool>();
			if (StripMineSettings == null) StripMineSettings = new StripMineGlobalSettings();
			SelectionLimitSetting = Mathf.Clamp(SelectionLimitSetting, SelectionLimitMin, SelectionLimitMax);
		}

		public bool IsDesignatorEnabled(ThingDesignatorDef def) {
			return def != null && GetToggleValue(designatorToggles, DesignatorKeyPrefix + def.defName);
		}

		public bool IsReverseDesignatorEnabled(ReverseDesignatorDef def) {
			return def != null && GetToggleValue(reverseDesignatorToggles, ReverseDesignatorKeyPrefix + def.defName);
		}

		public bool IsContextMenuEntryEnabled(string settingKey) {
			return !settingKey.NullOrEmpty() && GetToggleValue(contextMenuToggles, settingKey);
		}

		internal void DoWindowContents(Rect inRect, Action onSettingsChanged) {
			var viewRect = new Rect(0f, 0f, inRect.width - 16f, Mathf.Max(inRect.height, lastContentHeight));
			Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);

			var listing = new Listing_Standard();
			listing.Begin(viewRect);

			DrawCheckbox(listing, "setting_globalHotkeys_label", "setting_globalHotkeys_desc", ref GlobalHotkeysSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_contextOverlay_label", "setting_contextOverlay_desc", ref ContextOverlaySetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_contextWatermark_label", "setting_contextWatermark_desc", ref ContextWatermarkSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_replaceIcons_label", "setting_replaceIcons_desc", ref ReplaceIconsSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_haulUrgentlyWorktype_label", "setting_haulUrgentlyWorktype_desc", ref HaulWorktypeSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_finishOffWorktype_label", "setting_finishOffWorktype_desc", ref FinishOffWorktypeSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_extendedContextHotkey_label", "setting_extendedContextHotkey_desc", ref ExtendedContextActionSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_reverseDesignatorPick_label", "setting_reverseDesignatorPick_desc", ref ReverseDesignatorPickSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_finishOffUnforbids_label", "setting_finishOffUnforbids_desc", ref FinishOffUnforbidsSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_partyHunt_label", "setting_partyHunt_desc", ref PartyHuntSetting, onSettingsChanged);
			DrawCheckbox(listing, "setting_storageSpaceAlert_label", "setting_storageSpaceAlert_desc", ref StorageSpaceAlertSetting, onSettingsChanged);

			DrawSelectionLimitRow(listing);

			listing.Gap(6f);
			DrawCategoryToggle(listing, "setting_showToolToggles_label", ref expandToolSettings);
			if (expandToolSettings) {
				listing.Indent(16f);
				foreach (var designatorDef in DefDatabase<ThingDesignatorDef>.AllDefs) {
					var key = DesignatorKeyPrefix + designatorDef.defName;
					DrawDictionaryCheckbox(listing, designatorToggles, key,
						"setting_showTool_label".Translate(designatorDef.label),
						"setting_showTool_desc".Translate(),
						onSettingsChanged);
				}
				listing.Outdent(16f);
			}

			DrawCategoryToggle(listing, "setting_showProviderToggles_label", ref expandProviderSettings);
			if (expandProviderSettings) {
				listing.Indent(16f);
				foreach (var entry in DesignatorContextMenuController.EnumerateContextMenuEntries()) {
					DrawDictionaryCheckbox(listing, contextMenuToggles, entry.SettingKey,
						"setting_providerPrefix".Translate(entry.Label),
						"setting_provider_desc".Translate(),
						onSettingsChanged);
				}
				listing.Outdent(16f);
			}

			DrawCategoryToggle(listing, "setting_showReverseToggles_label", ref expandReverseToolSettings);
			if (expandReverseToolSettings) {
				listing.Indent(16f);
				foreach (var reverseDef in DefDatabase<ReverseDesignatorDef>.AllDefs) {
					var key = ReverseDesignatorKeyPrefix + reverseDef.defName;
					DrawDictionaryCheckbox(listing, reverseDesignatorToggles, key,
						"setting_showTool_label".Translate(reverseDef.designatorDef.label),
						"setting_reverseDesignator_desc".Translate(),
						onSettingsChanged);
				}
				listing.Outdent(16f);
			}

			if (Prefs.DevMode) {
				listing.Gap(6f);
				DrawCheckbox(listing, "setting_finishOffSkill_label", "setting_finishOffSkill_desc", ref FinishOffSkillRequirement, onSettingsChanged);
			}

			lastContentHeight = listing.CurHeight + 24f;
			listing.End();
			Widgets.EndScrollView();
		}

		private static bool GetToggleValue(Dictionary<string, bool> dict, string key) {
			return !dict.TryGetValue(key, out bool enabled) || enabled;
		}

		private static void DrawCheckbox(Listing_Standard listing, string labelKey, string descKey, ref bool value, Action onChanged) {
			var prev = value;
			listing.CheckboxLabeled(labelKey.Translate(), ref value, descKey?.Translate());
			if (value != prev) {
				onChanged?.Invoke();
			}
		}

		private static void DrawDictionaryCheckbox(Listing_Standard listing, Dictionary<string, bool> dict, string key, string label, string tooltip, Action onChanged) {
			var current = GetToggleValue(dict, key);
			var prev = current;
			listing.CheckboxLabeled(label, ref current, tooltip);
			if (current != prev) {
				dict[key] = current;
				onChanged?.Invoke();
			}
		}

		private static void DrawCategoryToggle(Listing_Standard listing, string labelKey, ref bool expanded) {
			var rowRect = listing.GetRect(30f);
			var labelRect = rowRect.LeftPart(0.6f);
			var buttonRect = rowRect.RightPart(0.38f);
			var prevAnchor = Text.Anchor;
			Text.Anchor = TextAnchor.MiddleLeft;
			Widgets.Label(labelRect, labelKey.Translate());
			Text.Anchor = prevAnchor;
			if (Widgets.ButtonText(buttonRect, "setting_showToggles_btn".Translate())) {
				expanded = !expanded;
			}
			listing.Gap(4f);
		}

		private void DrawSelectionLimitRow(Listing_Standard listing) {
			var rowRect = listing.GetRect(30f);
			if (Mouse.IsOver(rowRect)) {
				Widgets.DrawHighlight(rowRect);
				TooltipHandler.TipRegion(rowRect, "setting_selectionLimit_desc".Translate());
			}
			var labelRect = rowRect.LeftPart(0.6f);
			var controlsRect = rowRect.RightPart(0.38f);
			var prevAnchor = Text.Anchor;
			Text.Anchor = TextAnchor.MiddleLeft;
			Widgets.Label(labelRect, "setting_selectionLimit_label".Translate());
			Text.Anchor = prevAnchor;

			const float buttonWidth = 32f;
			const float spacing = 4f;
			var minusRect = new Rect(controlsRect.x, controlsRect.y, buttonWidth, controlsRect.height);
			var plusRect = new Rect(controlsRect.xMax - buttonWidth, controlsRect.y, buttonWidth, controlsRect.height);
			var inputRect = new Rect(minusRect.xMax + spacing, controlsRect.y, controlsRect.width - buttonWidth * 2f - spacing * 2f, controlsRect.height);

			if (Widgets.ButtonText(minusRect, "-")) {
				SelectionLimitSetting = Mathf.Clamp(SelectionLimitSetting - SelectionLimitStep, SelectionLimitMin, SelectionLimitMax);
				selectionLimitBuffer = SelectionLimitSetting.ToString();
			}
			if (Widgets.ButtonText(plusRect, "+")) {
				SelectionLimitSetting = Mathf.Clamp(SelectionLimitSetting + SelectionLimitStep, SelectionLimitMin, SelectionLimitMax);
				selectionLimitBuffer = SelectionLimitSetting.ToString();
			}
			if (selectionLimitBuffer == null) {
				selectionLimitBuffer = SelectionLimitSetting.ToString();
			}
			Widgets.TextFieldNumeric(inputRect, ref SelectionLimitSetting, ref selectionLimitBuffer, SelectionLimitMin, SelectionLimitMax);
			listing.Gap(4f);
		}
	}
}
