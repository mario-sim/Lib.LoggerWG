using Lib.Logger;
using NLog;
using System;
using System.ComponentModel;
namespace Lib.LoggerWG {
	public static class TLoggerGrid {
		static readonly System.Collections.Generic.List<TUCLoggerGrid> _gridList = new System.Collections.Generic.List<TUCLoggerGrid>();
		public static void AddGui(TUCLoggerGrid grid) {
			if (_gridList.IndexOf(grid) < 0)
				_gridList.Add(grid);
		}
		public static void RemoveGui(TUCLoggerGrid grid) {
			_gridList.Remove(grid);
		}
		private static LogEventInfo LogMsg(
			NLog.LogLevel level,
			[Localizable(false)] string actor,
			[Localizable(false)] string action,
			[Localizable(false)] string message,
			Exception exception) {
			LogEventInfo theEvent = TLoggerContainer.LogMsgForWG(level, actor, action, message, exception);
			foreach (var grid in _gridList)
				grid.InvokeLogEvent(theEvent);
			return theEvent;
		}
		public static NLog.LogEventInfo Trace([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Trace, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Debug([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Debug, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Info([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Info, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Warn([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Warn, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Error([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Error, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Fatal([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Fatal, actor, action, message, exception);
		}
		public static void PragmaLogTrace([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = TLoggerContainer.VerbousLevel;
			TLoggerContainer.VerbousLevel = EVerbousLevel.Trace;
			TLoggerContainer.Init(config);
			TLoggerContainer.NLogger?.Log(Trace(actor, action, message));
			TLoggerContainer.VerbousLevel = vl;
		}
		public static void PragmaLogDebug([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = TLoggerContainer.VerbousLevel;
			TLoggerContainer.VerbousLevel = EVerbousLevel.Debug;
			TLoggerContainer.Init(config);
			TLoggerContainer.NLogger?.Log(Debug(actor, action, message));
			TLoggerContainer.VerbousLevel = vl;
		}
		public static void PragmaLogInfo([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = TLoggerContainer.VerbousLevel;
			TLoggerContainer.VerbousLevel = EVerbousLevel.Info;
			TLoggerContainer.Init(config);
			TLoggerContainer.NLogger?.Log(Info(actor, action, message));
			TLoggerContainer.VerbousLevel = vl;
		}
		public static void PragmaLogWarn([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = TLoggerContainer.VerbousLevel;
			TLoggerContainer.VerbousLevel = EVerbousLevel.Warn;
			TLoggerContainer.Init(config);
			TLoggerContainer.NLogger?.Log(Warn(actor, action, message));
			TLoggerContainer.VerbousLevel = vl;
		}
		public static void PragmaLogError([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = TLoggerContainer.VerbousLevel;
			TLoggerContainer.VerbousLevel = EVerbousLevel.Error;
			TLoggerContainer.Init(config);
			TLoggerContainer.NLogger?.Log(Error(actor, action, message));
			TLoggerContainer.VerbousLevel = vl;
		}
		public static void PragmaLogFatal([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = TLoggerContainer.VerbousLevel;
			TLoggerContainer.VerbousLevel = EVerbousLevel.Fatal;
			TLoggerContainer.Init(config);
			TLoggerContainer.NLogger?.Log(Fatal(actor, action, message));
			TLoggerContainer.VerbousLevel = vl;
		}
	}
}
