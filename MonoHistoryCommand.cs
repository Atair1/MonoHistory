// MonoHistoryCommand.cs
using Rhino;
using Rhino.Commands;
using Rhino.Input;
using Rhino.Input.Custom;
using Rhino.UI;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Linq;
using System;

namespace MonoHistory
{
	public class MonoHistoryCommand : Command
	{


		public MonoHistoryCommand()
		{
			System.Drawing.Icon icon = null;
			var asm = typeof(MonoHistoryPlugin).Assembly;
			var name = asm.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith("monohistory.ico", StringComparison.OrdinalIgnoreCase));
			if (name != null)
			{
				using var s = asm.GetManifestResourceStream(name);
				icon = new System.Drawing.Icon(s);
			}

			Panels.RegisterPanel(PlugIn, typeof(MonoHistoryPanel), "MonoHistory", icon);			
			Instance = this;
		}

		public static MonoHistoryCommand Instance { get; private set; }
		public override string EnglishName => "MonoHistory";


		protected override Result RunCommand(RhinoDoc doc, RunMode mode)
		{
			var go = new GetOption();
			go.AcceptNothing(true);
			go.SetCommandPrompt("MonoHistory");
			int oStart = go.AddOption("Start");
			int oStop = go.AddOption("Stop");
			int oReload = go.AddOption("ReloadCss");
			int oOpen = go.AddOption("OpenCss");

			while (true)
			{
				var res = go.Get();
				if (res == GetResult.Nothing) return Result.Success;   // Done
				if (res != GetResult.Option) return Result.Cancel;    // Esc/Cancel

				var opt = go.Option(); if (opt == null) return Result.Cancel;

				if (opt.Index == oStart)
				{
					MonoHistoryPlugin.Start();
					// ensure panel is shown (even if docked in a container)
					if (!Panels.IsPanelVisible(MonoHistoryPanel.PanelId))
						Panels.OpenPanel(MonoHistoryPanel.PanelId);
					else
						Panels.OpenPanel(MonoHistoryPanel.PanelId); // brings it to front if nested in a container
					RhinoApp.WriteLine("Listening started.");
					return Result.Success;
				}
				if (opt.Index == oStop) { MonoHistoryPlugin.Stop(); RhinoApp.WriteLine("Listening stopped."); return Result.Success; }

				if (opt.Index == oReload)
				{
					Panels.GetPanel<MonoHistoryPanel>(doc)?.RenderFull(MonoHistoryPlugin.HtmlBuf.ToString());
					continue; // keep command running
				}

				if (opt.Index == oOpen)
				{
					MonoHistoryPlugin.EnsureCss();
					var dir = System.IO.Path.GetDirectoryName(MonoHistoryPlugin.CssPath);

					if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
						Process.Start(new ProcessStartInfo("/usr/bin/open") { UseShellExecute = false, ArgumentList = { dir } });
					else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
						Process.Start(new ProcessStartInfo("explorer.exe", $"\"{dir}\"") { UseShellExecute = true });
					continue; // keep command running
				}
			}
		}
	}
}