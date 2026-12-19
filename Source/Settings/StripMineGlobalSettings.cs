using System;
using UnityEngine;
using Verse;

namespace AllowTool.Settings {
	/// <summary>
	/// Stores settings for the Strip Mine designator that are common to all worlds.
	/// </summary>
	public class StripMineGlobalSettings : IExposable, IEquatable<StripMineGlobalSettings> {
		private Vector2 windowPosition;

		public Vector2 WindowPosition {
			get => windowPosition;
			set => windowPosition = value;
		}

		public void ExposeData() {
			Scribe_Values.Look(ref windowPosition, "windowPosition");
		}

		public bool Equals(StripMineGlobalSettings other) {
			return other != null && other.WindowPosition == WindowPosition;
		}

		public StripMineGlobalSettings Clone() {
			return (StripMineGlobalSettings)MemberwiseClone();
		}
	}
}
