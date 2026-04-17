using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Runtime.CompilerServices;
using Lib.Logger;
namespace Lib.LoggerWG {
	public class TLoggerBrifRec : INotifyPropertyChanged {
		public TLoggerBrifRec(NLog.LogEventInfo logEvent) {
			_time = logEvent.TimeStamp;
//			_sequenceid = logEvent.SequenceID;
			_level = logEvent.Level.Name;
			_actor = logEvent.Properties["actor"].ToString() ?? "";
			_action = logEvent.Properties["action"].ToString() ?? "";
			_message = logEvent.Message;
			if (logEvent.Exception == null)
				_exception = "";
			else
				_exception = logEvent.Exception.ToString();
		}
		public TLoggerBrifRec() {
			_time = DateTime.MinValue;
//			_sequenceid = 0;
			_level = "";
			_actor = "";
			_action = "";
			_message = "";
			_exception = "";
		}
		protected virtual bool FromArray(string name, string item) {
			switch (name) {
				case "time":
					if (name == item)
						return false;
					try {
						_time = DateTime.ParseExact(item, "yyyy-MM-dd HH:mm:ss.ffff", CultureInfo.InvariantCulture);
					}
					catch (Exception ex) {
						TLoggerContainer.NLogger?.Log(TLoggerGrid.Fatal("TLoggerBrifRec", "fromArray", string.Format("name {0}; value {1}", name, item), ex));
						return true;
					}
					return false;
				/*case "sequenceid":
					if (name == item)
						return false;
					if (!int.TryParse(item, out _sequenceid))
						_sequenceid = 0;
					return false;*/
				case "level":
					if (name == item)
						return false;
					_level = item;
					return false;
				case "actor":
					if (name == item)
						return false;
					_actor = item;
					return false;
				case "action":
					_action = item;
					return false;
				case "message":
					_message = item;
					return false;
				case "exception":
					_exception = item;
					return false;
			}
			return true;
		}
		/*
        public TLoggerBrifRec(Stack<string> list, string[] columnType) {
            int columnTypeCount = columnType.GetLength(0);
            int i = 0;
            foreach (var item in list) {
                if (i < columnTypeCount)
                    FromArray(columnType[i], item);
                i++;
            }
        }
        public TLoggerBrifRec(System.Collections.Generic.List<string> list, string[] columnType) {
            int columnTypeCount = columnType.GetLength(0);
            int i = 0;
            foreach (var item in list) {
                if (i < columnTypeCount)
                    FromArray(columnType[i], item);
                i++;
            }
        }
               public TLoggerBrifRec(string[] field, string[] columnType) {
                    int columnCount = field.GetLength(0);
                    int columnTypeCount = columnType.GetLength(0);
                    for (int i = 0; (i < columnCount) && (i < columnTypeCount); i++) {
                        FromArray(columnType[i], field[i]);
                    }
                }*/
		protected DateTime _time;
		[Description("Метка времени сообщения `yyyy-MM-dd HH:mm:ss.ffff`")]
		[DataType(DataType.DateTime)]
		[DisplayName("Время")]
		[DisplayFormat(DataFormatString = "yyyy-MM-dd HH:mm:ss.ffff")]
		public DateTime Time {
			get { return _time; }
			set { if (_time != value) { _time = value; OnPropertyChanged(); } }
		}
/*		int _sequenceid;
		[Description("Идентификатор последовательности журнала")]
		[DataType(DataType.Custom)]
		[DisplayName("№")]
		public int SequenceID {
			get { return _sequenceid; }
			set { if (_sequenceid != value) { _sequenceid = value; OnPropertyChanged(); } }
		}*/
		protected string _level;
		[Description("������� ����������� (��������, ERROR, DEBUG) ��� ���������� ����� ������ (�����).")]
		[DataType(DataType.Text)]
		[DisplayName("Тип")]
		public string Level {
			get { return _level; }
			set { if (_level != value) { _level = value; OnPropertyChanged(); } }
		}
		protected string _actor;
		[Description("Объект, технологический процесс")]
		[DataType(DataType.Text)]
		[DisplayName("Объект")]
		public string Actor {
			get { return _actor; }
			set { if (_actor != value) { _actor = value; OnPropertyChanged(); } }
		}
		protected string _action;
		[Description("������ ������� ������� � ������� - �������������� ${event-context}.")]
		[DataType(DataType.Text)]
		[DisplayName("Действие")]
		public string Action {
			get { return _action; }
			set { if (_action != value) { _action = value; OnPropertyChanged(); } }
		}
		protected string _message;
		[Description("(���������������) ��������� �������.")]
		[DataType(DataType.Text)]
		[DisplayName("Сообщение")]
		public string Message {
			get { return _message; }
			set { if (_message != value) { _message = value; OnPropertyChanged(); } }
		}
		protected string _exception;
		[Description("���������� �� ����������, ��������������� ����� ����� ������ �� ������� Logger")]
		[DataType(DataType.Text)]
		[DisplayName("Исключение")]
		public string Exception {
			get { return _exception; }
			set { if (_exception != value) { _exception = value; OnPropertyChanged(); } }
		}
		public virtual string GetHeader() {
			return "Time; Level; Actor; Action; Message; Exception";
		}
		protected string ToField(string s) {
			if (s.Contains(Environment.NewLine))
				return string.Format("\"{0}\"", s);
			return s;
		}
		public override string ToString() {
			return
				ToField(Time.ToString("yyyy-MM-dd HH:mm:ss.ffff")) + ";" +
//				SequenceID.ToString() + ";" +
				ToField(Level) + ";" +
				ToField(Actor) + ";" +
				ToField(Action) + ";" +
				ToField(Message) + ";" +
				ToField(Exception);
		}
		public event PropertyChangedEventHandler PropertyChanged;
		protected void OnPropertyChanged([CallerMemberName] string propertyName = "") {
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
