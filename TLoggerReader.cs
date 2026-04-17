using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace msi.LoggerViewer {
    public class TLoggerReader : msi.RBT.TStringRec {
        string _name, _fileName;
//        protected RBT.TRBTree<TLoggerRec> _list;
        int _maxRec = 0;
        DateTime _start;
        DateTime _end;
        public TLoggerReader(XElement element, string path, int maxRec, DateTime start, DateTime end) :base(null){
            if(maxRec > 0) {
                _maxRec = maxRec;
                _start = DateTime.MinValue;
                _end = DateTime.Now;
            } else {
                _maxRec = int.MaxValue;
                _start = start;
                _end = end;
            }
//            _list = new RBT.TRBTree<TLoggerRec>(new RBT.Compare.TStringRec());
            XAttribute
            atr = element.Attribute("name");
            if(atr != null)
                _name = atr.Value;
            atr = element.Attribute("fileName");
            if(atr != null)
                _fileName = atr.Value;
            _fileName = _fileName.Replace("/", "\\");
            _fileName = _fileName.Replace("${basedir}", System.IO.Path.GetDirectoryName(path));
            element = element.Elements().First();
            if(element.Name == "{http://www.nlog-project.org/schemas/NLog.xsd}layout") {
                List<string> l = new List<string>();
                IEnumerable<XElement> elements = element.Elements();
                foreach(XElement el in elements) {
                    if(el.Name == "{http://www.nlog-project.org/schemas/NLog.xsd}column") {
                        atr = el.Attribute("name");
                        if(atr != null)
                            l.Add(atr.Value);
                    }
                }
                _field = l.ToArray();
            }
        }
        int _parceCVS(ref TLoggerList list, string file, int count) {
            Logger.TLoggerCSV.MyLogger.Log(
                Logger.TLoggerCSV.Info(string.Format("Обработка файла {0} начата", file)));
            try {
                int strLenEx = _field.GetLength(0);
                Stack<string[]> stack;
                if(ParceCSV.ParceCSV.GetCSVStack(file, Encoding.GetEncoding(1251), out stack)) {
                    while(stack.Count > 0) {
                        count++;
                        string[] column = stack.Pop();
                        int strLen = column.GetLength(0);
                        if(strLen != strLenEx)
                            Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Error(
                                string.Format("Нарушение формата файла {0}, требуется {1} колонок, в наличии {2}",
                                file, strLenEx, strLen)));
                        DateTime t = DateTime.Parse(column[0]);
                        if((t > _start) && (t <= _end) && (count < _maxRec))
                            list.Add(new msi.Logger.TLoggerRec(column));
                    }
                }
            } catch(ArgumentNullException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(FormatException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(ArgumentOutOfRangeException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(ArgumentException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(NotSupportedException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(InvalidOperationException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            }
            Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Info(
                string.Format("Обработка файла {0} закончена, {1} строк", file, count)));
            return count;
        }
        public TLoggerList Load() {
            int count = 0;
            TLoggerList list = new TLoggerList();
            DateTime dt = _end;
            try {
                do {
                    count = _parceCVS(ref list, _fileName.Replace("${shortdate}", string.Format("{0:D4}-{1:D2}-{2:D2}", dt.Year, dt.Month, dt.Day)), count);
                    dt = dt.AddDays(-1);
                } while((dt >= _start) && (count < _maxRec));
            } catch(ArgumentNullException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(FormatException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(ArgumentOutOfRangeException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(ArgumentException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            }
            return list;
        }
        public void Show(DevExpress.XtraTreeList.TreeList tree) {
            tree.Nodes.Clear();
            tree.Columns.Clear();
            try {
                int count = _field.GetLength(0);
                DevExpress.XtraTreeList.Columns.TreeListColumn[] tlc = new DevExpress.XtraTreeList.Columns.TreeListColumn[count];
                for(int i = 0; i < count; i++) {
                    tlc[i] = new DevExpress.XtraTreeList.Columns.TreeListColumn();
                    tlc[i].Caption = _field[i];
                    tlc[i].FieldName = string.Format("fn{0}", i);
                    tlc[i].Name = string.Format("tlc{0}", _field[i]);
                    tlc[i].OptionsColumn.AllowEdit = false;
                    tlc[i].OptionsFilter.AllowFilter = true;
                    tlc[i].OptionsFilter.AutoFilterCondition = DevExpress.XtraTreeList.Columns.AutoFilterCondition.Equals;
                    tlc[i].OptionsFilter.FilterPopupMode = DevExpress.XtraTreeList.FilterPopupMode.CheckedList;
                    tlc[i].OptionsFilter.ImmediateUpdateAutoFilter = false;
                    tlc[i].OptionsFilter.ImmediateUpdatePopupDateFilter = DevExpress.Utils.DefaultBoolean.True;
                    tlc[i].OptionsFilter.ShowBlanksFilterItems = DevExpress.Utils.DefaultBoolean.False;
                    tlc[i].OptionsFilter.ShowEmptyDateFilter = true;
                    tlc[i].SortMode = DevExpress.XtraGrid.ColumnSortMode.DisplayText;
                    tlc[i].UnboundType = DevExpress.XtraTreeList.Data.UnboundColumnType.String;
                    tlc[i].Visible = true;
                    tlc[i].VisibleIndex = i;
                }
                tree.Columns.AddRange(tlc);
/*                TLoggerRec lr = _list.GetMin();
                while(lr != null) {
                    DevExpress.XtraTreeList.Nodes.TreeListNode node = tree.AppendNode(null, null, lr);
                    lr = _list.GetGreater();
                }*/
            } catch(IndexOutOfRangeException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(ArgumentNullException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(FormatException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            }
        }
        /*public void Show(DevExpress.XtraGrid.Views.Grid.GridView gv) {
//            gv.SelectAll();
//            gv.DeleteSelectedRows();
            gv.Columns.Clear();
            gv.ClearGrouping();
            gv.ClearColumnsFilter();
            try {
                int count = _field.GetLength(0);
                DevExpress.XtraGrid.Columns.GridColumn[] tlc = new DevExpress.XtraGrid.Columns.GridColumn[count];
                for(int i = 0; i < count; i++) {
                    tlc[i] = new DevExpress.XtraGrid.Columns.GridColumn();
                    tlc[i].Caption = _field[i];
                    tlc[i].FieldName = string.Format("fn{0}", i);
                    tlc[i].Name = string.Format("tlc{0}", _field[i]);
                    tlc[i].OptionsColumn.AllowEdit = false;
                    tlc[i].OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.True;
                    tlc[i].OptionsFilter.AllowFilter = true;
                    tlc[i].OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Equals;
                    tlc[i].OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
                    tlc[i].OptionsFilter.ImmediateUpdateAutoFilter = false;
                    tlc[i].OptionsFilter.ImmediateUpdatePopupExcelFilter = DevExpress.Utils.DefaultBoolean.True;
                    tlc[i].OptionsFilter.ShowBlanksFilterItems = DevExpress.Utils.DefaultBoolean.False;
                    tlc[i].OptionsFilter.ShowEmptyDateFilter = true;
                    tlc[i].SortMode = DevExpress.XtraGrid.ColumnSortMode.DisplayText;
                    tlc[i].UnboundType = DevExpress.Data.UnboundColumnType.String;
                    tlc[i].Visible = true;
                    tlc[i].VisibleIndex = i;
                }
                gv.Columns.AddRange(tlc);
                List<Logger.TLoggerRec> list = gv.GridControl.DataSource as List<Logger.TLoggerRec>;
                list.Clear();
//                gv.GridControl.DataSource = list;
            } catch(IndexOutOfRangeException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(ArgumentNullException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            } catch(FormatException e) {
                Logger.TLoggerCSV.MyLogger.Log(Logger.TLoggerCSV.Exception("", e));
            }
        }*/
    }
}
