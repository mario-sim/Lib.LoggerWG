using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lib.LoggerWG {
	public partial class TUCLoggerGrid : UserControl {
		public int MaxRecord = 500;
		public TUCLoggerGrid() {
			InitializeComponent();
			_queue = new Queue<NLog.LogEventInfo>();
		}
		private readonly Queue<NLog.LogEventInfo> _queue;
		void invokeLogEvent(NLog.LogEventInfo logEvent) {
			if (!gc.IsDisposed) {
				if (gc.InvokeRequired) {
					gc.Invoke(new Action<NLog.LogEventInfo>(
						(eLogEvent) => {
							int i = tLoggerListBindingSource.Position;
							tLoggerListBindingSource.Add(new TLoggerBrifRec(eLogEvent));
							if (this.cbScroll.Checked)
								tLoggerListBindingSource.MoveLast();
							else
								tLoggerListBindingSource.Position = i;
							if (tLoggerListBindingSource.Count > MaxRecord)
								tLoggerListBindingSource.RemoveAt(0);
						}
					), logEvent);
				} else {
					int i = tLoggerListBindingSource.Position;
					tLoggerListBindingSource.Add(new TLoggerBrifRec(logEvent));
					if (this.cbScroll.Checked)
						tLoggerListBindingSource.MoveLast();
					else
						tLoggerListBindingSource.Position = i;
					if (tLoggerListBindingSource.Count > MaxRecord)
						tLoggerListBindingSource.RemoveAt(0);
				}
			}
		}
		private string _actorFilter;
		private string _actionFilter;
		private string _messageFilter;

		static bool filter(string filt, string item) {
			if (string.IsNullOrEmpty(filt))
				return true;
			if (string.IsNullOrEmpty(item))
				return true;
			if (filt[0] == '=') {
				string[] token = filt.Split(new char[] { '=' });
				if (token[1].CompareTo(item) == 0)
					return true;
			} else {
				string cond = filt.Substring(0, 8);
				if (cond.CompareTo("Contains") != 0)
					return false;
				else {
					string[] token = filt.Split(new char[] { '(', ')' });
					token = token[1].Split(new char[] { '\'' });
					foreach (var key in token) {
						if (key.CompareTo(",") != 0)
							if (item.Contains(key))
								return true;
					}
				}
			}
			return false;
		}
		public void InvokeLogEvent(NLog.LogEventInfo logEvent) {
			if (filter(_actorFilter, logEvent.Properties["actor"]?.ToString())) {
				if (filter(_actionFilter, logEvent.Properties["action"].ToString())) {
					if (filter(_messageFilter, logEvent.Message)) {
						if (cbPause.Checked) {
							if (_queue.Count > MaxRecord * 100)
								_queue.Dequeue();
							_queue.Enqueue(logEvent);
						} else {
							while (_queue.Count > 0)
								invokeLogEvent(_queue.Dequeue());
							invokeLogEvent(logEvent);
						}
					}
				}
			}
		}

		private void cbScroll_CheckedChanged(object sender, EventArgs e) {
			if (cbScroll.Checked)
				tLoggerListBindingSource.MoveLast();
		}
		public string GcActorFilter { get { return _actorFilter; } set { _actorFilter = value; } }
		public string GcActionFilter { get { return _actionFilter; } set { _actionFilter = value; } }
		public string GcMessageFilter { get { return _messageFilter; } set { _messageFilter = value; } }
		public bool GcTimeVisible { get { return colTime.Visible; } set { colTime.Visible = value; } }
		public bool GcSequenceIDVisible { get { return colSequenceID.Visible; } set { colSequenceID.Visible = value; } }
		public bool GcLevelVisible { get { return colLevel.Visible; } set { colLevel.Visible = value; } }
		public bool GcActorVisible { get { return colActor.Visible; } set { colActor.Visible = value; } }
		public bool GcActionVisible { get { return colAction.Visible; } set { colAction.Visible = value; } }
		public bool GcExceptionVisible { get { return colException.Visible; } set { colException.Visible = value; } }
		public bool GcTopPanelVisible {
			get { return pTop.Height > 0; }
			set {
				if (value)
					pTop.Height = 21;
				else
					pTop.Height = 0;
			}
		}
		public bool GcClearExec { get { return false; } set { if (value) tLoggerListBindingSource.Clear(); } }
		private void sbClear_Click(object sender, EventArgs e) {
			tLoggerListBindingSource.Clear();
		}
	}
}