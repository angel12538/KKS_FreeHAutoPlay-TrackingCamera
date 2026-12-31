using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace KKS_Common
{
	internal class BenchmarkTimer
	{
		private class Marker
		{
			public string name;

			public float time;

			public float diff;

			public float total;

			public int frameCount;

			public Marker(string name)
			{
				this.name = name;
				time = Time.realtimeSinceStartup;
				diff = 0f;
				total = 0f;
				frameCount = Time.frameCount;
			}
		}

		private Marker[] markers;

		private bool auto;

		private bool log;

		private string title;

		private Type callerType;

		private bool doNoting;

		private BenchmarkTimer()
		{
			markers = new Marker[0];
			auto = true;
			log = false;
			title = "BenchmarkTimer";
			callerType = null;
			doNoting = !Def.Debug;
		}

		public BenchmarkTimer(bool auto = true, bool log = false, string comment = null, [CallerMemberName] string methodName = null)
			: this()
		{
			this.auto = auto;
			this.log = log;
			if (null == callerType)
			{
				callerType = new StackFrame(1).GetMethod().ReflectedType;
			}
			title = ((!string.IsNullOrWhiteSpace(methodName)) ? methodName : title);
			_ = this.auto;
		}

		public BenchmarkTimer DoNoting()
		{
			doNoting = true;
			return this;
		}

		[Conditional("DEBUG")]
		public void Start(string comment = null)
		{
		}

		[Conditional("DEBUG")]
		public void Stop()
		{
		}

		[Conditional("DEBUG")]
		public void SetMarker(string name)
		{
			if (doNoting)
			{
				return;
			}
			markers = markers.Concat(new Marker[1]
			{
				new Marker(name)
			}).ToArray();
			if (log && Def.Debug)
			{
				if (1 < markers.Length)
				{
					Utl.LogOutput(callerType?.Name + "." + title + ", " + name + ": " + (markers.Last().time - markers[markers.Length - 2].time).ToString("0.00000") + ((2 < markers.Length) ? ("(" + (markers.Last().time - markers.First().time).ToString("0.00000") + ")") : ""));
				}
				else
				{
					Utl.LogOutput(callerType?.Name + "." + title + ", " + name + ": 0");
				}
			}
		}

		public string Display(string comment = null)
		{
			if (!Def.Debug || doNoting)
			{
				return string.Empty;
			}
			Marker lastMarker = null;
			Array.ForEach(markers, delegate(Marker marker)
			{
				marker.diff = ((lastMarker != null) ? (marker.time - lastMarker.time) : 0f);
				marker.total = marker.time - markers.First().time;
				lastMarker = marker;
			});
			int maxNameLength = Mathf.Max(markers.Select((Marker marker) => marker.name.Length).ToArray());
			maxNameLength += 2;
			string dash = new string('-', maxNameLength + 47);
			StringBuilder sb = new StringBuilder();
			sb.Append(dash + Environment.NewLine);
			sb.Append("marker".PadRight(maxNameLength));
			sb.Append("frame count".PadRight(13));
			sb.Append("time index".PadRight(13));
			sb.Append("ex time".PadRight(13));
			sb.Append("perct".PadRight(8));
			sb.Append(Environment.NewLine);
			sb.Append(dash);
			if (markers.Length == 0 || 0f == markers.Last().total)
			{
				return sb.ToString();
			}
			sb.Append(Environment.NewLine);
			Array.ForEach(markers, delegate(Marker marker)
			{
				sb.Append(marker.name.PadRight(maxNameLength));
				sb.Append(marker.frameCount.ToString("0").PadLeft(11) + "  ");
				sb.Append(marker.time.ToString("0.00000").PadLeft(11) + "  ");
				sb.Append(((markers.First() != marker) ? marker.diff.ToString("0.00000") : "-").PadLeft(11) + "  ");
				sb.Append((marker.diff / markers.Last().total * 100f).ToString("0.00").PadLeft(6) + "% ");
				sb.Append(Environment.NewLine);
				sb.Append(dash + Environment.NewLine);
			});
			sb.Append("Total".PadRight(maxNameLength));
			sb.Append("-".PadLeft(11) + "  ");
			sb.Append(((markers.First() != markers.Last()) ? markers.Last().total.ToString("0.00000") : "-").PadLeft(11) + "  ");
			sb.Append("100.00% ");
			sb.Append(Environment.NewLine + dash);
			Utl.LogOutput(callerType?.FullName + "." + title + ((!string.IsNullOrWhiteSpace(comment)) ? ("(" + comment + ")") : string.Empty) + Environment.NewLine + sb.ToString());
			return sb.ToString();
		}
	}
}
