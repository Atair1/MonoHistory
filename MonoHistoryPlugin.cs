// MonoHistoryPlugin.cs
using System;
using System.Text;
using Rhino;
using Rhino.PlugIns;
using Rhino.UI;
using System.IO;
using System.Reflection;
using System.Linq;


namespace MonoHistory
{
	public class MonoHistoryPlugin : PlugIn
	{
		internal static bool Listening = false;
		static int _lastLen = 0;
		internal static readonly StringBuilder HtmlBuf = new StringBuilder();
		static readonly EventHandler _idle = FlushCaptured;

		// Init
		public MonoHistoryPlugin() { Instance = this; }
		public static MonoHistoryPlugin Instance { get; private set; }


		// CSS Init
		public static string CssDir => Instance.SettingsDirectory;              // Rhino-managed
		public static string CssPath => Path.Combine(CssDir, "monohistory.css");

		internal static void EnsureCss()
		{
			Directory.CreateDirectory(CssDir);
			if (!File.Exists(CssPath))
			{
				// load your embedded default
				using var s = typeof(MonoHistoryPlugin).Assembly.GetManifestResourceStream("MonoHistory.Assets.monohistory.css");
				using var r = new StreamReader(s);
				File.WriteAllText(CssPath, r.ReadToEnd());
			}
		}

		// Main Code
		internal static void Start()
		{
			if (Listening) return;
			RhinoApp.CommandWindowCaptureEnabled = true;
			RhinoApp.Idle += _idle;
			Listening = true;
		}

		internal static void Stop()
		{
			if (!Listening) return;
			RhinoApp.CommandWindowCaptureEnabled = false;
			RhinoApp.Idle -= _idle;
			Listening = false;
		}

		public static void FlushCaptured(object sender, EventArgs e)
		{
			if (!Listening) return;			
			string all = RhinoApp.CommandHistoryWindowText;
			RhinoApp.ClearCommandHistoryWindow();

			if (string.IsNullOrEmpty(all)) { _lastLen = 0; return; }

			if (_lastLen < 0 || _lastLen > all.Length) _lastLen = 0;
			int add = all.Length - _lastLen;
			if (add <= 0) return;

			string deltaRaw = all.Substring(_lastLen, add);
			_lastLen = all.Length;

			// convert to HTML once, append to global buffer
			string htmlDelta = MonoHistoryPanel.FormatToHtml(deltaRaw);

			// Test - This works on windows, but not on mac..
			// string[] newdata = RhinoApp.CapturedCommandWindowStrings(true);
			// htmlDelta = MonoHistoryPanel.FormatToHtml(string.Join("", newdata));

			HtmlBuf.Append(htmlDelta);

			// Keep it small
			int lines = 0;
			for (int i = HtmlBuf.Length - 1; i >= 0; i--)
			{
				if (HtmlBuf[i] == '\n' && ++lines > 80)
				{
					HtmlBuf.Remove(0, i + 1);
					break;
				}
			}
			// if a panel exists, re-render it with the full buffer
			// var p = Panels.GetPanel(MonoHistoryPanel.PanelId) as MonoHistoryPanel;
			var p = Panels.GetPanel<MonoHistoryPanel>(RhinoDoc.ActiveDoc);
			if (p != null)
				RhinoApp.InvokeOnUiThread(new Action(() => p.RenderFull(HtmlBuf.ToString())));
		}
	}
}