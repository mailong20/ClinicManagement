
namespace ClinicManagement.DUI.CL.Appointments
{
    partial class frmAppointmentManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraScheduler.TimeRuler timeRuler1 = new DevExpress.XtraScheduler.TimeRuler();
            DevExpress.XtraScheduler.TimeRuler timeRuler2 = new DevExpress.XtraScheduler.TimeRuler();
            DevExpress.XtraScheduler.TimeRuler timeRuler3 = new DevExpress.XtraScheduler.TimeRuler();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAppointmentManager));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.tlpDailyStatus = new System.Windows.Forms.TableLayoutPanel();
            this.lblStatusPending = new System.Windows.Forms.Label();
            this.lblStatusNotArrived = new System.Windows.Forms.Label();
            this.lblStatusWaiting = new System.Windows.Forms.Label();
            this.lblStatusExamining = new System.Windows.Forms.Label();
            this.lblStatusDone = new System.Windows.Forms.Label();
            this.lblStatusUnpaid = new System.Windows.Forms.Label();
            this.lblStatusPaid = new System.Windows.Forms.Label();
            this.tabMain = new DevExpress.XtraTab.XtraTabControl();
            this.tabCalendar = new DevExpress.XtraTab.XtraTabPage();
            this.schedulerControl1 = new DevExpress.XtraScheduler.SchedulerControl();
            this.schedulerDataStorage1 = new DevExpress.XtraScheduler.SchedulerDataStorage(this.components);
            this.tabList = new DevExpress.XtraTab.XtraTabPage();
            this.grdAppointments = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlToolbar = new DevExpress.XtraEditors.PanelControl();
            this.tlpToolbar = new System.Windows.Forms.TableLayoutPanel();
            this.tlpActions = new System.Windows.Forms.TableLayoutPanel();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this.flpViewMode = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGrid = new DevExpress.XtraEditors.CheckButton();
            this.btnList = new DevExpress.XtraEditors.CheckButton();
            this.pnlToolbarA = new System.Windows.Forms.TableLayoutPanel();
            this.tlpFilters = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new DevExpress.XtraEditors.ButtonEdit();
            this.cboStatus = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.lueEmployee = new DevExpress.XtraEditors.LookUpEdit();
            this.lueService = new DevExpress.XtraEditors.LookUpEdit();
            this.flpCalendarNavigation = new System.Windows.Forms.FlowLayoutPanel();
            this.tlpDateNavigation = new System.Windows.Forms.TableLayoutPanel();
            this.btnPrevious = new DevExpress.XtraEditors.SimpleButton();
            this.lblDateRange = new DevExpress.XtraEditors.LabelControl();
            this.btnNext = new DevExpress.XtraEditors.SimpleButton();
            this.cboCalendarView = new DevExpress.XtraEditors.ComboBoxEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutDailyStatus = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            this.tlpDailyStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabMain)).BeginInit();
            this.tabMain.SuspendLayout();
            this.tabCalendar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerDataStorage1)).BeginInit();
            this.tabList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdAppointments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.tlpToolbar.SuspendLayout();
            this.tlpActions.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.flpViewMode.SuspendLayout();
            this.pnlToolbarA.SuspendLayout();
            this.tlpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboStatus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueEmployee.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueService.Properties)).BeginInit();
            this.flpCalendarNavigation.SuspendLayout();
            this.tlpDateNavigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboCalendarView.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDailyStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.tlpDailyStatus);
            this.layoutControl1.Controls.Add(this.tabMain);
            this.layoutControl1.Controls.Add(this.pnlToolbar);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(959, 195, 650, 400);
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(1100, 648);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // tlpDailyStatus
            // 
            this.tlpDailyStatus.ColumnCount = 7;
            this.tlpDailyStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpDailyStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpDailyStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpDailyStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpDailyStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpDailyStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpDailyStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpDailyStatus.Controls.Add(this.lblStatusPending, 0, 0);
            this.tlpDailyStatus.Controls.Add(this.lblStatusNotArrived, 1, 0);
            this.tlpDailyStatus.Controls.Add(this.lblStatusWaiting, 2, 0);
            this.tlpDailyStatus.Controls.Add(this.lblStatusExamining, 3, 0);
            this.tlpDailyStatus.Controls.Add(this.lblStatusDone, 4, 0);
            this.tlpDailyStatus.Controls.Add(this.lblStatusUnpaid, 5, 0);
            this.tlpDailyStatus.Controls.Add(this.lblStatusPaid, 6, 0);
            this.tlpDailyStatus.Location = new System.Drawing.Point(3, 593);
            this.tlpDailyStatus.Name = "tlpDailyStatus";
            this.tlpDailyStatus.Padding = new System.Windows.Forms.Padding(2);
            this.tlpDailyStatus.RowCount = 1;
            this.tlpDailyStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDailyStatus.Size = new System.Drawing.Size(1094, 52);
            this.tlpDailyStatus.TabIndex = 4;
            // 
            // lblStatusPending
            // 
            this.lblStatusPending.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.lblStatusPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusPending.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusPending.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatusPending.Location = new System.Drawing.Point(5, 4);
            this.lblStatusPending.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblStatusPending.Name = "lblStatusPending";
            this.lblStatusPending.Size = new System.Drawing.Size(149, 44);
            this.lblStatusPending.TabIndex = 0;
            this.lblStatusPending.Text = "Chờ xác nhận (0)";
            this.lblStatusPending.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusNotArrived
            // 
            this.lblStatusNotArrived.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(232)))), ((int)(((byte)(184)))));
            this.lblStatusNotArrived.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusNotArrived.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusNotArrived.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatusNotArrived.Location = new System.Drawing.Point(160, 4);
            this.lblStatusNotArrived.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblStatusNotArrived.Name = "lblStatusNotArrived";
            this.lblStatusNotArrived.Size = new System.Drawing.Size(149, 44);
            this.lblStatusNotArrived.TabIndex = 1;
            this.lblStatusNotArrived.Text = "Chưa tới (0)";
            this.lblStatusNotArrived.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusWaiting
            // 
            this.lblStatusWaiting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(213)))), ((int)(((byte)(222)))));
            this.lblStatusWaiting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusWaiting.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusWaiting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatusWaiting.Location = new System.Drawing.Point(315, 4);
            this.lblStatusWaiting.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblStatusWaiting.Name = "lblStatusWaiting";
            this.lblStatusWaiting.Size = new System.Drawing.Size(149, 44);
            this.lblStatusWaiting.TabIndex = 2;
            this.lblStatusWaiting.Text = "Đang chờ (0)";
            this.lblStatusWaiting.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusExamining
            // 
            this.lblStatusExamining.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(232)))), ((int)(((byte)(226)))));
            this.lblStatusExamining.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusExamining.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusExamining.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatusExamining.Location = new System.Drawing.Point(470, 4);
            this.lblStatusExamining.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblStatusExamining.Name = "lblStatusExamining";
            this.lblStatusExamining.Size = new System.Drawing.Size(149, 44);
            this.lblStatusExamining.TabIndex = 3;
            this.lblStatusExamining.Text = "Đang khám (0)";
            this.lblStatusExamining.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusDone
            // 
            this.lblStatusDone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(234)))), ((int)(((byte)(213)))));
            this.lblStatusDone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusDone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusDone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatusDone.Location = new System.Drawing.Point(625, 4);
            this.lblStatusDone.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblStatusDone.Name = "lblStatusDone";
            this.lblStatusDone.Size = new System.Drawing.Size(149, 44);
            this.lblStatusDone.TabIndex = 4;
            this.lblStatusDone.Text = "Đã xong (0)";
            this.lblStatusDone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusUnpaid
            // 
            this.lblStatusUnpaid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(224)))), ((int)(((byte)(200)))));
            this.lblStatusUnpaid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusUnpaid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusUnpaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatusUnpaid.Location = new System.Drawing.Point(780, 4);
            this.lblStatusUnpaid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblStatusUnpaid.Name = "lblStatusUnpaid";
            this.lblStatusUnpaid.Size = new System.Drawing.Size(149, 44);
            this.lblStatusUnpaid.TabIndex = 5;
            this.lblStatusUnpaid.Text = "Chưa thanh toán (0)";
            this.lblStatusUnpaid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusPaid
            // 
            this.lblStatusPaid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(250)))));
            this.lblStatusPaid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusPaid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusPaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatusPaid.Location = new System.Drawing.Point(935, 4);
            this.lblStatusPaid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblStatusPaid.Name = "lblStatusPaid";
            this.lblStatusPaid.Size = new System.Drawing.Size(154, 44);
            this.lblStatusPaid.TabIndex = 6;
            this.lblStatusPaid.Text = "Đã thanh toán (0)";
            this.lblStatusPaid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabMain
            // 
            this.tabMain.Location = new System.Drawing.Point(0, 100);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedTabPage = this.tabCalendar;
            this.tabMain.ShowTabHeader = DevExpress.Utils.DefaultBoolean.False;
            this.tabMain.Size = new System.Drawing.Size(1100, 490);
            this.tabMain.TabIndex = 5;
            this.tabMain.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabCalendar,
            this.tabList});
            // 
            // tabCalendar
            // 
            this.tabCalendar.Controls.Add(this.schedulerControl1);
            this.tabCalendar.Name = "tabCalendar";
            this.tabCalendar.Size = new System.Drawing.Size(1098, 488);
            this.tabCalendar.Text = "Lịch khám";
            // 
            // schedulerControl1
            // 
            this.schedulerControl1.ActiveViewType = DevExpress.XtraScheduler.SchedulerViewType.FullWeek;
            this.schedulerControl1.DataStorage = this.schedulerDataStorage1;
            this.schedulerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.schedulerControl1.Location = new System.Drawing.Point(0, 0);
            this.schedulerControl1.Name = "schedulerControl1";
            this.schedulerControl1.Size = new System.Drawing.Size(1098, 488);
            this.schedulerControl1.Start = new System.DateTime(2026, 12, 6, 0, 0, 0, 0);
            this.schedulerControl1.TabIndex = 0;
            this.schedulerControl1.Text = "schedulerControl1";
            this.schedulerControl1.Views.DayView.TimeRulers.Add(timeRuler1);
            this.schedulerControl1.Views.FullWeekView.Enabled = true;
            this.schedulerControl1.Views.FullWeekView.TimeRulers.Add(timeRuler2);
            this.schedulerControl1.Views.WorkWeekView.TimeRulers.Add(timeRuler3);
            this.schedulerControl1.Views.YearView.UseOptimizedScrolling = false;
            this.schedulerControl1.Click += new System.EventHandler(this.schedulerControl1_Click);
            // 
            // schedulerDataStorage1
            // 
            // 
            // 
            // 
            this.schedulerDataStorage1.AppointmentDependencies.AutoReload = false;
            // 
            // 
            // 
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(0, "None", "&None", System.Drawing.SystemColors.Window);
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(1, "Important", "&Important", System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(194)))), ((int)(((byte)(190))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(2, "Business", "&Business", System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(213)))), ((int)(((byte)(255))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(3, "Personal", "&Personal", System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(244)))), ((int)(((byte)(156))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(4, "Vacation", "&Vacation", System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(228)))), ((int)(((byte)(199))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(5, "Must Attend", "Must &Attend", System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(206)))), ((int)(((byte)(147))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(6, "Travel Required", "&Travel Required", System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(244)))), ((int)(((byte)(255))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(7, "Needs Preparation", "&Needs Preparation", System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(219)))), ((int)(((byte)(152))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(8, "Birthday", "&Birthday", System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(207)))), ((int)(((byte)(233))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(9, "Anniversary", "&Anniversary", System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(233)))), ((int)(((byte)(223))))));
            this.schedulerDataStorage1.Appointments.Labels.CreateNewLabel(10, "Phone Call", "Phone &Call", System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(165))))));
            // 
            // tabList
            // 
            this.tabList.Controls.Add(this.grdAppointments);
            this.tabList.Name = "tabList";
            this.tabList.Size = new System.Drawing.Size(1098, 490);
            this.tabList.Text = "Danh sách";
            // 
            // grdAppointments
            // 
            this.grdAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdAppointments.Location = new System.Drawing.Point(0, 0);
            this.grdAppointments.MainView = this.gridView1;
            this.grdAppointments.Name = "grdAppointments";
            this.grdAppointments.Size = new System.Drawing.Size(1098, 490);
            this.grdAppointments.TabIndex = 0;
            this.grdAppointments.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.grdAppointments;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlToolbar.Controls.Add(this.tlpToolbar);
            this.pnlToolbar.Location = new System.Drawing.Point(3, 3);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1094, 94);
            this.pnlToolbar.TabIndex = 4;
            // 
            // tlpToolbar
            // 
            this.tlpToolbar.ColumnCount = 1;
            this.tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpToolbar.Controls.Add(this.tlpActions, 0, 0);
            this.tlpToolbar.Controls.Add(this.pnlToolbarA, 0, 1);
            this.tlpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpToolbar.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tlpToolbar.Location = new System.Drawing.Point(0, 0);
            this.tlpToolbar.Name = "tlpToolbar";
            this.tlpToolbar.RowCount = 2;
            this.tlpToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpToolbar.Size = new System.Drawing.Size(1094, 94);
            this.tlpToolbar.TabIndex = 0;
            this.tlpToolbar.Paint += new System.Windows.Forms.PaintEventHandler(this.tlpToolbar_Paint);
            // 
            // tlpActions
            // 
            this.tlpActions.ColumnCount = 3;
            this.tlpActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpActions.Controls.Add(this.flpActions, 2, 0);
            this.tlpActions.Controls.Add(this.flpViewMode, 0, 0);
            this.tlpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpActions.Location = new System.Drawing.Point(0, 0);
            this.tlpActions.Margin = new System.Windows.Forms.Padding(0);
            this.tlpActions.Name = "tlpActions";
            this.tlpActions.RowCount = 1;
            this.tlpActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpActions.Size = new System.Drawing.Size(1094, 44);
            this.tlpActions.TabIndex = 0;
            this.tlpActions.Paint += new System.Windows.Forms.PaintEventHandler(this.tlpActions_Paint);
            // 
            // flpActions
            // 
            this.flpActions.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.flpActions.AutoSize = true;
            this.flpActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpActions.Controls.Add(this.btnRefresh);
            this.flpActions.Controls.Add(this.btnAdd);
            this.flpActions.Location = new System.Drawing.Point(871, 2);
            this.flpActions.Margin = new System.Windows.Forms.Padding(0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(223, 40);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.Appearance.Options.UseFont = true;
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.btnRefresh.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnRefresh.ImageOptions.SvgImage")));
            this.btnRefresh.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnRefresh.Location = new System.Drawing.Point(3, 3);
            this.btnRefresh.MaximumSize = new System.Drawing.Size(0, 34);
            this.btnRefresh.MinimumSize = new System.Drawing.Size(80, 34);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnRefresh.Size = new System.Drawing.Size(101, 34);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Làm mới";
            // 
            // btnAdd
            // 
            this.btnAdd.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(134)))), ((int)(((byte)(83)))));
            this.btnAdd.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAdd.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Appearance.Options.UseBackColor = true;
            this.btnAdd.Appearance.Options.UseFont = true;
            this.btnAdd.Appearance.Options.UseForeColor = true;
            this.btnAdd.AutoSize = true;
            this.btnAdd.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.btnAdd.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnAdd.ImageOptions.SvgImage")));
            this.btnAdd.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnAdd.Location = new System.Drawing.Point(110, 3);
            this.btnAdd.MaximumSize = new System.Drawing.Size(0, 34);
            this.btnAdd.MinimumSize = new System.Drawing.Size(80, 34);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnAdd.Size = new System.Drawing.Size(110, 34);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Lịch khám";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // flpViewMode
            // 
            this.flpViewMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flpViewMode.AutoSize = true;
            this.flpViewMode.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpViewMode.Controls.Add(this.btnGrid);
            this.flpViewMode.Controls.Add(this.btnList);
            this.flpViewMode.Location = new System.Drawing.Point(0, 2);
            this.flpViewMode.Margin = new System.Windows.Forms.Padding(0);
            this.flpViewMode.Name = "flpViewMode";
            this.flpViewMode.Size = new System.Drawing.Size(200, 40);
            this.flpViewMode.TabIndex = 0;
            this.flpViewMode.WrapContents = false;
            // 
            // btnGrid
            // 
            this.btnGrid.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnGrid.Appearance.Options.UseFont = true;
            this.btnGrid.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(134)))), ((int)(((byte)(83)))));
            this.btnGrid.AppearancePressed.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(134)))), ((int)(((byte)(83)))));
            this.btnGrid.AppearancePressed.ForeColor = System.Drawing.Color.White;
            this.btnGrid.AppearancePressed.Options.UseBackColor = true;
            this.btnGrid.AppearancePressed.Options.UseBorderColor = true;
            this.btnGrid.AppearancePressed.Options.UseForeColor = true;
            this.btnGrid.AutoSize = true;
            this.btnGrid.Checked = true;
            this.btnGrid.GroupIndex = 1;
            this.btnGrid.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.btnGrid.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnGrid.ImageOptions.SvgImage")));
            this.btnGrid.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnGrid.Location = new System.Drawing.Point(3, 3);
            this.btnGrid.MaximumSize = new System.Drawing.Size(0, 34);
            this.btnGrid.MinimumSize = new System.Drawing.Size(80, 34);
            this.btnGrid.Name = "btnGrid";
            this.btnGrid.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnGrid.Size = new System.Drawing.Size(80, 34);
            this.btnGrid.TabIndex = 0;
            this.btnGrid.Text = "Lưới";
            // 
            // btnList
            // 
            this.btnList.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnList.Appearance.Options.UseFont = true;
            this.btnList.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(134)))), ((int)(((byte)(83)))));
            this.btnList.AppearancePressed.ForeColor = System.Drawing.Color.White;
            this.btnList.AppearancePressed.Options.UseBackColor = true;
            this.btnList.AppearancePressed.Options.UseForeColor = true;
            this.btnList.AutoSize = true;
            this.btnList.GroupIndex = 1;
            this.btnList.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.btnList.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnList.ImageOptions.SvgImage")));
            this.btnList.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this.btnList.Location = new System.Drawing.Point(89, 3);
            this.btnList.MaximumSize = new System.Drawing.Size(0, 34);
            this.btnList.MinimumSize = new System.Drawing.Size(80, 34);
            this.btnList.Name = "btnList";
            this.btnList.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnList.Size = new System.Drawing.Size(108, 34);
            this.btnList.TabIndex = 1;
            this.btnList.TabStop = false;
            this.btnList.Text = "Danh sách";
            // 
            // pnlToolbarA
            // 
            this.pnlToolbarA.ColumnCount = 1;
            this.pnlToolbarA.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlToolbarA.Controls.Add(this.tlpFilters, 0, 0);
            this.pnlToolbarA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlToolbarA.Location = new System.Drawing.Point(0, 44);
            this.pnlToolbarA.Margin = new System.Windows.Forms.Padding(0);
            this.pnlToolbarA.Name = "pnlToolbarA";
            this.pnlToolbarA.RowCount = 1;
            this.pnlToolbarA.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlToolbarA.Size = new System.Drawing.Size(1094, 50);
            this.pnlToolbarA.TabIndex = 1;
            // 
            // tlpFilters
            // 
            this.tlpFilters.ColumnCount = 6;
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFilters.Controls.Add(this.txtSearch, 0, 0);
            this.tlpFilters.Controls.Add(this.cboStatus, 1, 0);
            this.tlpFilters.Controls.Add(this.lueEmployee, 2, 0);
            this.tlpFilters.Controls.Add(this.lueService, 3, 0);
            this.tlpFilters.Controls.Add(this.flpCalendarNavigation, 5, 0);
            this.tlpFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilters.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tlpFilters.Location = new System.Drawing.Point(0, 0);
            this.tlpFilters.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFilters.Name = "tlpFilters";
            this.tlpFilters.RowCount = 1;
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFilters.Size = new System.Drawing.Size(1094, 50);
            this.tlpFilters.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(4, 8);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Properties.Appearance.Options.UseFont = true;
            this.txtSearch.Properties.AutoHeight = false;
            this.txtSearch.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Search)});
            this.txtSearch.Properties.NullValuePrompt = "Tìm mã, tên, SĐT...";
            this.txtSearch.Size = new System.Drawing.Size(260, 34);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.EditValueChanged += new System.EventHandler(this.txtSearch_EditValueChanged);
            // 
            // cboStatus
            // 
            this.cboStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboStatus.EditValue = "";
            this.cboStatus.Location = new System.Drawing.Point(272, 8);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStatus.Properties.Appearance.Options.UseFont = true;
            this.cboStatus.Properties.AutoHeight = false;
            this.cboStatus.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboStatus.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.CheckedListBoxItem[] {
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("Pending", "Chờ xác nhận"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("NotArrived", "Chưa tới"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("Waiting", "Đang chờ"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("Examining", "Đang khám"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("Done", "Đã xong"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("Unpaid", "Chưa thanh toán"),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("Paid", "Đã thanh toán")});
            this.cboStatus.Properties.NullText = "Tất cả trạng thái";
            this.cboStatus.Size = new System.Drawing.Size(165, 34);
            this.cboStatus.TabIndex = 1;
            // 
            // lueEmployee
            // 
            this.lueEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lueEmployee.Location = new System.Drawing.Point(445, 8);
            this.lueEmployee.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lueEmployee.Name = "lueEmployee";
            this.lueEmployee.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lueEmployee.Properties.Appearance.Options.UseFont = true;
            this.lueEmployee.Properties.AutoHeight = false;
            this.lueEmployee.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueEmployee.Properties.NullText = "Nhân viên";
            this.lueEmployee.Properties.ShowFooter = false;
            this.lueEmployee.Properties.ShowHeader = false;
            this.lueEmployee.Size = new System.Drawing.Size(165, 34);
            this.lueEmployee.TabIndex = 2;
            // 
            // lueService
            // 
            this.lueService.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lueService.Location = new System.Drawing.Point(618, 8);
            this.lueService.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lueService.Name = "lueService";
            this.lueService.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lueService.Properties.Appearance.Options.UseFont = true;
            this.lueService.Properties.AutoHeight = false;
            this.lueService.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueService.Properties.NullText = "Dịch vụ";
            this.lueService.Properties.ShowFooter = false;
            this.lueService.Properties.ShowHeader = false;
            this.lueService.Size = new System.Drawing.Size(165, 34);
            this.lueService.TabIndex = 3;
            // 
            // flpCalendarNavigation
            // 
            this.flpCalendarNavigation.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.flpCalendarNavigation.AutoSize = true;
            this.flpCalendarNavigation.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpCalendarNavigation.Controls.Add(this.tlpDateNavigation);
            this.flpCalendarNavigation.Controls.Add(this.cboCalendarView);
            this.flpCalendarNavigation.Location = new System.Drawing.Point(802, 8);
            this.flpCalendarNavigation.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.flpCalendarNavigation.Name = "flpCalendarNavigation";
            this.flpCalendarNavigation.Size = new System.Drawing.Size(288, 34);
            this.flpCalendarNavigation.TabIndex = 4;
            this.flpCalendarNavigation.WrapContents = false;
            // 
            // tlpDateNavigation
            // 
            this.tlpDateNavigation.BackColor = System.Drawing.Color.White;
            this.tlpDateNavigation.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tlpDateNavigation.ColumnCount = 3;
            this.tlpDateNavigation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpDateNavigation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDateNavigation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpDateNavigation.Controls.Add(this.btnPrevious, 0, 0);
            this.tlpDateNavigation.Controls.Add(this.lblDateRange, 1, 0);
            this.tlpDateNavigation.Controls.Add(this.btnNext, 2, 0);
            this.tlpDateNavigation.Location = new System.Drawing.Point(0, 0);
            this.tlpDateNavigation.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.tlpDateNavigation.Name = "tlpDateNavigation";
            this.tlpDateNavigation.RowCount = 1;
            this.tlpDateNavigation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDateNavigation.Size = new System.Drawing.Size(194, 34);
            this.tlpDateNavigation.TabIndex = 0;
            // 
            // btnPrevious
            // 
            this.btnPrevious.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnPrevious.Appearance.Options.UseFont = true;
            this.btnPrevious.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPrevious.Location = new System.Drawing.Point(1, 1);
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(0);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(32, 32);
            this.btnPrevious.TabIndex = 0;
            this.btnPrevious.Text = "‹";
            // 
            // lblDateRange
            // 
            this.lblDateRange.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDateRange.Appearance.Options.UseFont = true;
            this.lblDateRange.Appearance.Options.UseTextOptions = true;
            this.lblDateRange.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblDateRange.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblDateRange.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDateRange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDateRange.Location = new System.Drawing.Point(34, 1);
            this.lblDateRange.Margin = new System.Windows.Forms.Padding(0);
            this.lblDateRange.Name = "lblDateRange";
            this.lblDateRange.Size = new System.Drawing.Size(126, 32);
            this.lblDateRange.TabIndex = 1;
            this.lblDateRange.Text = "30/11 - 06/12";
            // 
            // btnNext
            // 
            this.btnNext.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnNext.Appearance.Options.UseFont = true;
            this.btnNext.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNext.Location = new System.Drawing.Point(161, 1);
            this.btnNext.Margin = new System.Windows.Forms.Padding(0);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(32, 32);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "›";
            // 
            // cboCalendarView
            // 
            this.cboCalendarView.EditValue = "Tuần";
            this.cboCalendarView.Location = new System.Drawing.Point(200, 0);
            this.cboCalendarView.Margin = new System.Windows.Forms.Padding(0);
            this.cboCalendarView.Name = "cboCalendarView";
            this.cboCalendarView.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCalendarView.Properties.Appearance.Options.UseFont = true;
            this.cboCalendarView.Properties.AutoHeight = false;
            this.cboCalendarView.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboCalendarView.Properties.Items.AddRange(new object[] {
            "Ngày",
            "Tuần",
            "Tháng"});
            this.cboCalendarView.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboCalendarView.Size = new System.Drawing.Size(88, 34);
            this.cboCalendarView.TabIndex = 1;
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutDailyStatus});
            this.Root.Name = "Root";
            this.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.Root.Size = new System.Drawing.Size(1100, 648);
            this.Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.pnlToolbar;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.MaxSize = new System.Drawing.Size(0, 100);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(1, 100);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1100, 100);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.tabMain;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 100);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlItem2.Size = new System.Drawing.Size(1100, 490);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutDailyStatus
            // 
            this.layoutDailyStatus.Control = this.tlpDailyStatus;
            this.layoutDailyStatus.Location = new System.Drawing.Point(0, 590);
            this.layoutDailyStatus.MaxSize = new System.Drawing.Size(0, 58);
            this.layoutDailyStatus.MinSize = new System.Drawing.Size(1, 58);
            this.layoutDailyStatus.Name = "layoutDailyStatus";
            this.layoutDailyStatus.Size = new System.Drawing.Size(1100, 58);
            this.layoutDailyStatus.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutDailyStatus.TextSize = new System.Drawing.Size(0, 0);
            this.layoutDailyStatus.TextVisible = false;
            // 
            // frmAppointmentManager
            // 
            this.ClientSize = new System.Drawing.Size(1100, 648);
            this.Controls.Add(this.layoutControl1);
            this.LookAndFeel.SkinName = "WXI";
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Name = "frmAppointmentManager";
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            this.tlpDailyStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tabMain)).EndInit();
            this.tabMain.ResumeLayout(false);
            this.tabCalendar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.schedulerControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerDataStorage1)).EndInit();
            this.tabList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdAppointments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.tlpToolbar.ResumeLayout(false);
            this.tlpActions.ResumeLayout(false);
            this.tlpActions.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.flpActions.PerformLayout();
            this.flpViewMode.ResumeLayout(false);
            this.flpViewMode.PerformLayout();
            this.pnlToolbarA.ResumeLayout(false);
            this.tlpFilters.ResumeLayout(false);
            this.tlpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboStatus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueEmployee.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueService.Properties)).EndInit();
            this.flpCalendarNavigation.ResumeLayout(false);
            this.tlpDateNavigation.ResumeLayout(false);
            this.tlpDateNavigation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboCalendarView.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutDailyStatus)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpDailyStatus;
        private DevExpress.XtraLayout.LayoutControlItem layoutDailyStatus;
        private System.Windows.Forms.Label lblStatusPending;
        private System.Windows.Forms.Label lblStatusNotArrived;
        private System.Windows.Forms.Label lblStatusWaiting;
        private System.Windows.Forms.Label lblStatusExamining;
        private System.Windows.Forms.Label lblStatusDone;
        private System.Windows.Forms.Label lblStatusUnpaid;
        private System.Windows.Forms.Label lblStatusPaid;

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraTab.XtraTabControl tabMain;
        private DevExpress.XtraTab.XtraTabPage tabCalendar;
        private DevExpress.XtraScheduler.SchedulerControl schedulerControl1;
        private DevExpress.XtraScheduler.SchedulerDataStorage schedulerDataStorage1;
        private DevExpress.XtraTab.XtraTabPage tabList;
        private DevExpress.XtraGrid.GridControl grdAppointments;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.PanelControl pnlToolbar;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private System.Windows.Forms.TableLayoutPanel tlpToolbar;
        private System.Windows.Forms.TableLayoutPanel tlpActions;
        private System.Windows.Forms.FlowLayoutPanel flpViewMode;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraEditors.CheckButton btnGrid;
        private DevExpress.XtraEditors.CheckButton btnList;
        private System.Windows.Forms.TableLayoutPanel pnlToolbarA;
        private System.Windows.Forms.TableLayoutPanel tlpFilters;
        private DevExpress.XtraEditors.ButtonEdit txtSearch;
        private DevExpress.XtraEditors.CheckedComboBoxEdit cboStatus;
        private DevExpress.XtraEditors.LookUpEdit lueEmployee;
        private System.Windows.Forms.FlowLayoutPanel flpCalendarNavigation;
        private System.Windows.Forms.TableLayoutPanel tlpDateNavigation;
        private DevExpress.XtraEditors.SimpleButton btnPrevious;
        private DevExpress.XtraEditors.LabelControl lblDateRange;
        private DevExpress.XtraEditors.SimpleButton btnNext;
        private DevExpress.XtraEditors.ComboBoxEdit cboCalendarView;
        private DevExpress.XtraEditors.LookUpEdit lueService;
    }
}