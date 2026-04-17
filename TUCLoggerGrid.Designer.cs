namespace Lib.LoggerWG {
    partial class TUCLoggerGrid {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent() {
			this.components = new System.ComponentModel.Container();
			this.gc = new DevExpress.XtraGrid.GridControl();
			this.tLoggerListBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.gv = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.colTime = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colSequenceID = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colLevel = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colActor = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colAction = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colMessage = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colException = new DevExpress.XtraGrid.Columns.GridColumn();
			this.pTop = new System.Windows.Forms.Panel();
			this.sbClear = new DevExpress.XtraEditors.SimpleButton();
			this.cbPause = new System.Windows.Forms.CheckBox();
			this.cbScroll = new System.Windows.Forms.CheckBox();
			this.pGrid = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.gc)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.tLoggerListBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gv)).BeginInit();
			this.pTop.SuspendLayout();
			this.pGrid.SuspendLayout();
			this.SuspendLayout();
			// 
			// gc
			// 
			this.gc.DataSource = this.tLoggerListBindingSource;
			this.gc.Dock = System.Windows.Forms.DockStyle.Fill;
			this.gc.Location = new System.Drawing.Point(0, 0);
			this.gc.MainView = this.gv;
			this.gc.Name = "gc";
			this.gc.Size = new System.Drawing.Size(1309, 324);
			this.gc.TabIndex = 0;
			this.gc.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gv});
			// 
			// tLoggerListBindingSource
			// 
			this.tLoggerListBindingSource.DataSource = typeof(TLoggerBrifList);
			// 
			// gv
			// 
			this.gv.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTime,
            this.colSequenceID,
            this.colLevel,
            this.colActor,
            this.colAction,
            this.colMessage,
            this.colException});
			this.gv.GridControl = this.gc;
			this.gv.Name = "gv";
			this.gv.OptionsView.ShowGroupPanel = false;
			// 
			// colTime
			// 
			this.colTime.DisplayFormat.FormatString = "yyyy-MM-dd HH:mm:ss.ffff";
			this.colTime.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
			this.colTime.FieldName = "Time";
			this.colTime.Name = "colTime";
			this.colTime.OptionsColumn.AllowEdit = false;
			this.colTime.Visible = true;
			this.colTime.VisibleIndex = 0;
			this.colTime.Width = 156;
			// 
			// colSequenceID
			// 
			this.colSequenceID.FieldName = "SequenceID";
			this.colSequenceID.Name = "colSequenceID";
			this.colSequenceID.OptionsColumn.AllowEdit = false;
			this.colSequenceID.Visible = true;
			this.colSequenceID.VisibleIndex = 1;
			// 
			// colLevel
			// 
			this.colLevel.FieldName = "Level";
			this.colLevel.Name = "colLevel";
			this.colLevel.OptionsColumn.AllowEdit = false;
			this.colLevel.Visible = true;
			this.colLevel.VisibleIndex = 2;
			this.colLevel.Width = 105;
			// 
			// colActor
			// 
			this.colActor.FieldName = "Actor";
			this.colActor.FilterMode = DevExpress.XtraGrid.ColumnFilterMode.DisplayText;
			this.colActor.Name = "colActor";
			this.colActor.OptionsColumn.AllowEdit = false;
			this.colActor.Visible = true;
			this.colActor.VisibleIndex = 3;
			this.colActor.Width = 152;
			// 
			// colAction
			// 
			this.colAction.FieldName = "Action";
			this.colAction.Name = "colAction";
			this.colAction.OptionsColumn.AllowEdit = false;
			this.colAction.Visible = true;
			this.colAction.VisibleIndex = 4;
			this.colAction.Width = 198;
			// 
			// colMessage
			// 
			this.colMessage.FieldName = "Message";
			this.colMessage.Name = "colMessage";
			this.colMessage.OptionsColumn.AllowEdit = false;
			this.colMessage.Visible = true;
			this.colMessage.VisibleIndex = 5;
			this.colMessage.Width = 567;
			// 
			// colException
			// 
			this.colException.FieldName = "Exception";
			this.colException.Name = "colException";
			this.colException.OptionsColumn.AllowEdit = false;
			this.colException.Visible = true;
			this.colException.VisibleIndex = 6;
			this.colException.Width = 113;
			// 
			// pTop
			// 
			this.pTop.Controls.Add(this.sbClear);
			this.pTop.Controls.Add(this.cbPause);
			this.pTop.Controls.Add(this.cbScroll);
			this.pTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.pTop.Location = new System.Drawing.Point(0, 0);
			this.pTop.Name = "pTop";
			this.pTop.Size = new System.Drawing.Size(1309, 21);
			this.pTop.TabIndex = 1;
			// 
			// sbClear
			// 
			this.sbClear.Location = new System.Drawing.Point(149, 2);
			this.sbClear.Name = "sbClear";
			this.sbClear.Size = new System.Drawing.Size(75, 17);
			this.sbClear.TabIndex = 2;
			this.sbClear.Text = "Очистить";
			this.sbClear.Click += new System.EventHandler(this.sbClear_Click);
			// 
			// cbPause
			// 
			this.cbPause.AutoSize = true;
			this.cbPause.Location = new System.Drawing.Point(86, 2);
			this.cbPause.Name = "cbPause";
			this.cbPause.Size = new System.Drawing.Size(57, 17);
			this.cbPause.TabIndex = 1;
			this.cbPause.Text = "Пауза";
			this.cbPause.UseVisualStyleBackColor = true;
			// 
			// cbScroll
			// 
			this.cbScroll.AutoSize = true;
			this.cbScroll.Checked = true;
			this.cbScroll.CheckState = System.Windows.Forms.CheckState.Checked;
			this.cbScroll.Location = new System.Drawing.Point(3, 2);
			this.cbScroll.Name = "cbScroll";
			this.cbScroll.Size = new System.Drawing.Size(77, 17);
			this.cbScroll.TabIndex = 0;
			this.cbScroll.Text = "Промотка";
			this.cbScroll.UseVisualStyleBackColor = true;
			this.cbScroll.CheckedChanged += new System.EventHandler(this.cbScroll_CheckedChanged);
			// 
			// pGrid
			// 
			this.pGrid.Controls.Add(this.gc);
			this.pGrid.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pGrid.Location = new System.Drawing.Point(0, 21);
			this.pGrid.Name = "pGrid";
			this.pGrid.Size = new System.Drawing.Size(1309, 324);
			this.pGrid.TabIndex = 2;
			// 
			// TUCLoggerGrid
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.pGrid);
			this.Controls.Add(this.pTop);
			this.Name = "TUCLoggerGrid";
			this.Size = new System.Drawing.Size(1309, 345);
			((System.ComponentModel.ISupportInitialize)(this.gc)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.tLoggerListBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gv)).EndInit();
			this.pTop.ResumeLayout(false);
			this.pTop.PerformLayout();
			this.pGrid.ResumeLayout(false);
			this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gc;
        public DevExpress.XtraGrid.Views.Grid.GridView gv;
        private System.Windows.Forms.BindingSource tLoggerListBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colTime;
        private DevExpress.XtraGrid.Columns.GridColumn colSequenceID;
        private DevExpress.XtraGrid.Columns.GridColumn colLevel;
        private DevExpress.XtraGrid.Columns.GridColumn colActor;
        private DevExpress.XtraGrid.Columns.GridColumn colAction;
        private DevExpress.XtraGrid.Columns.GridColumn colMessage;
        private DevExpress.XtraGrid.Columns.GridColumn colException;
        private System.Windows.Forms.Panel pTop;
        private System.Windows.Forms.CheckBox cbScroll;
        private System.Windows.Forms.Panel pGrid;
        private System.Windows.Forms.CheckBox cbPause;
        private DevExpress.XtraEditors.SimpleButton sbClear;
    }
}
