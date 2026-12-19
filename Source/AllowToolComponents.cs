using Verse;

namespace AllowTool {
	/// <summary>
	/// Bridges RimWorld gameplay lifecycle hooks (update, tick, GUI, game load) to AllowToolController.
	/// </summary>
	public class AllowToolGameComponent : GameComponent {
		public AllowToolGameComponent(Game game) {
		}

		public override void LoadedGame() {
			AllowToolController.Instance.OnWorldLoaded();
		}

		public override void StartedNewGame() {
			AllowToolController.Instance.OnWorldLoaded();
		}

		public override void GameComponentUpdate() {
			AllowToolController.Instance.OnGameUpdate();
		}

		public override void GameComponentTick() {
			AllowToolController.Instance.OnGameTick(Find.TickManager.TicksGame);
		}

		public override void GameComponentOnGUI() {
			AllowToolController.Instance.OnGUI();
		}
	}

	/// <summary>
	/// Bridges per-map load and removal hooks to AllowToolController.
	/// </summary>
	public class AllowToolMapComponent : MapComponent {
		public AllowToolMapComponent(Map map) : base(map) {
		}

		public override void FinalizeInit() {
			AllowToolController.Instance.OnMapLoaded(map);
		}

		public override void MapRemoved() {
			AllowToolController.Instance.OnMapDiscarded(map);
		}
	}
}
