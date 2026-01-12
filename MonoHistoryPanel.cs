// MonoHistoryPanel.cs
using System;
using System.IO;
using System.Text.RegularExpressions;
using Eto.Forms;
using Rhino.UI;

namespace MonoHistory
{
	[System.Runtime.InteropServices.Guid("5f763e58-f3a4-4fb7-be54-d4d602dcb0b2")]
	public class MonoHistoryPanel : Panel, IPanel
	{
		public static Guid PanelId => typeof(MonoHistoryPanel).GUID;
		public string Title { get; }

		readonly WebView _web;

		public MonoHistoryPanel(uint documentSerialNumber)
		{
			MonoHistoryPlugin.EnsureCss();			
			string css = System.IO.File.ReadAllText(MonoHistoryPlugin.CssPath);
			string html = $"<!doctype html><meta charset='utf-8'><style>{css}</style>"
						+ "<pre id='log'>" + MonoHistoryPlugin.HtmlBuf.ToString()
						+ "</pre><script>window.scrollTo(0, document.body.scrollHeight);</script>";

			_web = new WebView();
			_web.LoadHtml(html, null);// new Uri(MonoHistoryPlugin.CssDir));  // baseUri so <link> works too
			Content = _web;
		}

		// re-render the entire buffer (called by plugin)
		public void RenderFull(string htmlBody)
		{
			string css = File.ReadAllText(MonoHistoryPlugin.CssPath);
			string html = $"<!doctype html><meta charset='utf-8'><style>{css}</style>"
						+ "<pre id='log'>" + htmlBody
						+ "</pre><script>window.scrollTo(0, document.body.scrollHeight);</script>";

			_web.LoadHtml(html, null);  //new Uri(MonoHistoryPlugin.CssDir));
		}

		// format helper used by plugin
		public static string FormatToHtml(string s)
		{
			// escape only HTML specials; keep Unicode (e.g., ü)
			string esc = s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

			// numbers: integers or decimals with . or ,
			esc = Regex.Replace(esc, @"\b\d+(?:[.,]\d+)?\b", m => $"<span class='num'>{m.Value}</span>");

			// "Command:" highlight
			esc = esc.Replace("Command:", "<span class='cmd'>Command:</span>");

			return esc;
		}

		// IPanel members (no-op)
		public void PanelShown(uint d, ShowPanelReason r) { }
		public void PanelHidden(uint d, ShowPanelReason r) { }
		public void PanelClosing(uint d, bool onCloseDocument) { }
	}
}