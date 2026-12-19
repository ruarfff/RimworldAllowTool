using System;
using System.Collections.Generic;
using System.Reflection;
using AllowTool.Context;
using AllowTool.Settings;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace AllowTool {
	/// <summary>
	/// The hub of the mod.
	/// </summary>
	public class AllowToolController : Mod {
		private const float CacheUpdateIntervalSeconds = 0.02f;

		public static AllowToolController Instance { get; private set; }
		internal static AllowToolLogger Logger { get; } = new AllowToolLogger();

		private readonly object updateQueueLock = new object();
		private List<Action> pendingUpdateActions = new List<Action>();
		private List<Action> executingUpdateActions = new List<Action>();

		private WorldSettings worldSettings;
		public WorldSettings WorldSettings {
			get {
				if (worldSettings == null && Find.World != null) {
					worldSettings = Find.World.GetComponent<WorldSettings>();
				}
				return worldSettings;
			}
			private set => worldSettings = value;
		}

		public AllowToolSettings Handles { get; private set; }
		public ReflectionHandler Reflection { get; private set; }
		internal HaulUrgentlyCacheHandler HaulUrgentlyCache { get; private set; }
		private HotKeyHandler hotKeys;
		private bool dependencyRefreshScheduled;
		private bool modSettingsHaveChanged;
		private int fixedUpdateCount;
		private float nextCacheUpdateTime;

		public AllowToolController(ModContentPack content) : base(content) {
			Instance = this;
			Handles = GetSettings<AllowToolSettings>();
			Reflection = new ReflectionHandler();
			Reflection.PrepareReflection();
			HaulUrgentlyCache = new HaulUrgentlyCacheHandler();
			hotKeys = new HotKeyHandler();
			new Harmony("ruarfff.AllowTool").PatchAll(Assembly.GetExecutingAssembly());
			// wait for other mods to be loaded
			LongEventHandler.QueueLongEvent(PickUpAndHaulCompatHandler.Apply, null, false, null);
		}

		public override string SettingsCategory() {
			return "Allow Tool";
		}

		public override void DoSettingsWindowContents(Rect inRect) {
			Handles.DoWindowContents(inRect, () => modSettingsHaveChanged = true);
		}

		public override void WriteSettings() {
			base.WriteSettings();
			if (!modSettingsHaveChanged) return;
			modSettingsHaveChanged = false;
			ResolveAllDesignationCategories();
			if (AllowToolUtility.ReverseDesignatorDatabaseInitialized) {
				Find.ReverseDesignatorDatabase.Reinit();
			}
		}

		internal void DoNextUpdate(Action action) {
			if (action == null) return;
			if (Current.ProgramState == ProgramState.Playing && Current.Game != null) {
				lock (updateQueueLock) {
					pendingUpdateActions.Add(action);
				}
			} else {
				LongEventHandler.ExecuteWhenFinished(action);
			}
		}

		internal void OnGameUpdate() {
			DrainUpdateActions();
			var now = Time.unscaledTime;
			if (now >= nextCacheUpdateTime) {
				nextCacheUpdateTime = now + CacheUpdateIntervalSeconds;
				HaulUrgentlyCache.ProcessCacheEntries(fixedUpdateCount, now);
				fixedUpdateCount++;
			}
		}

		internal void OnGameTick(int currentTick) {
			DesignationCleanupHandler.Tick(currentTick);
		}

		internal void OnGUI() {
			hotKeys.OnGUI();
		}

		internal void OnWorldLoaded() {
			lock (updateQueueLock) {
				pendingUpdateActions.Clear();
			}
			nextCacheUpdateTime = 0f;
			WorldSettings = Find.World?.GetComponent<WorldSettings>();
			HaulUrgentlyCache.ClearCacheForAllMaps();
		}

		internal void OnMapLoaded(Map map) {
			// hidden worktypes can get disabled under unknown circumstances (other mods are involved)
			// make sure they always revert to being enabled.
			// Don't do this for visible work types- player could have disabled the worktype manually
			if (!Handles.HaulWorktypeSetting) {
				AllowToolUtility.EnsureAllColonistsHaveWorkTypeEnabled(AllowToolDefOf.HaulingUrgent, map);
			}
			if (!Handles.FinishOffWorktypeSetting) {
				AllowToolUtility.EnsureAllColonistsHaveWorkTypeEnabled(AllowToolDefOf.FinishingOff, map);
			}
		}

		internal void OnMapDiscarded(Map map) {
			HaulUrgentlyCache.ClearCacheForMap(map);
		}

		internal void OnBeforeImpliedDefGeneration() {
			try {
				if (AllowToolDefOf.HaulingUrgent != null && !Handles.HaulWorktypeSetting) {
					AllowToolDefOf.HaulingUrgent.visible = false;
				}
				if (AllowToolDefOf.FinishingOff != null && Handles.FinishOffWorktypeSetting) {
					AllowToolDefOf.FinishingOff.visible = true;
				}
			} catch (Exception e) {
				Logger.Error("Error during early setting setup: " + e);
			}
		}

		internal void OnDesignationCategoryResolveDesignators() {
			ScheduleDesignatorDependencyRefresh();
		}

		internal void OnReverseDesignatorDatabaseInit(ReverseDesignatorDatabase database) {
			ReverseDesignatorHandler.InjectReverseDesignators(database);
			ScheduleDesignatorDependencyRefresh();
		}

		internal void ScheduleDesignatorDependencyRefresh() {
			if (dependencyRefreshScheduled) return;
			dependencyRefreshScheduled = true;
			// push the job to the next frame to avoid repeating this for every category as the game loads
			DoNextUpdate(() => {
				try {
					dependencyRefreshScheduled = false;
					hotKeys.RebindAllDesignators();
					AllowThingToggleHandler.ReinitializeDesignators();
					DesignatorContextMenuController.RebindAllContextMenus();
				} catch (Exception e) {
					Logger.Error($"Error during designator dependency refresh: {e}");
				}
			});
		}

		private void DrainUpdateActions() {
			lock (updateQueueLock) {
				if (pendingUpdateActions.Count == 0) return;
				var temp = executingUpdateActions;
				executingUpdateActions = pendingUpdateActions;
				pendingUpdateActions = temp;
			}
			for (int i = 0; i < executingUpdateActions.Count; i++) {
				try {
					executingUpdateActions[i]();
				} catch (Exception e) {
					Logger.ReportException(e, "deferred update action");
				}
			}
			executingUpdateActions.Clear();
		}

		private void ResolveAllDesignationCategories() {
			foreach (var categoryDef in DefDatabase<DesignationCategoryDef>.AllDefs) {
				Reflection.DesignationCategoryDefResolveDesignatorsMethod.Invoke(categoryDef, Array.Empty<object>());
			}
		}
	}
}
