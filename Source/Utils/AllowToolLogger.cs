using System;
using Verse;

namespace AllowTool {
	/// <summary>
	/// Thin logging wrapper around Verse.Log with an [AllowTool] prefix.
	/// </summary>
	internal sealed class AllowToolLogger {
		private const string Prefix = "[AllowTool] ";

		public void Message(string message, params object[] args) {
			Log.Message(Format(message, args));
		}

		public void Warning(string message, params object[] args) {
			Log.Warning(Format(message, args));
		}

		public void Error(string message, params object[] args) {
			Log.Error(Format(message, args));
		}

		public void ReportException(Exception exception, string location = null) {
			if (location.NullOrEmpty()) {
				Log.Error(Prefix + "Exception: " + exception);
			} else {
				Log.Error($"{Prefix}Exception during {location}: {exception}");
			}
		}

		private static string Format(string message, object[] args) {
			var formatted = args != null && args.Length > 0 ? string.Format(message, args) : message;
			return Prefix + formatted;
		}
	}
}
