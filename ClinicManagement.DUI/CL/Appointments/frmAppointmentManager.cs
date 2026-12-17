using DevExpress.XtraEditors;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Drawing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace ClinicManagement.DUI.CL.Appointments
{
    public partial class frmAppointmentManager : XtraForm
    {
        private List<AppointmentRow> rows = new List<AppointmentRow>();
        private DateTime selectedDate = DateTime.Today;
        private bool updating;
        private bool initialized;
        private static readonly string[] StatusKeys = { "Pending", "NotArrived", "Waiting", "Examining", "Done" };
        private static readonly string[] StatusNames = { "Chờ xác nhận", "Chưa tới", "Đang chờ", "Đang khám", "Đã xong" };

        public frmAppointmentManager()
        {
            InitializeComponent();
            Load += (s, e) => InitializeLogic();
            CultureInfo culture = new CultureInfo("vi-VN");

            culture.DateTimeFormat.FirstDayOfWeek = DayOfWeek.Monday;
            culture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
            culture.DateTimeFormat.ShortTimePattern = "HH:mm";
            culture.DateTimeFormat.LongTimePattern = "HH:mm:ss";

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }

        private void InitializeLogic()
        {
            if (initialized) return;
            updating = true;
            try
            {
                ConfigureStorage();
                ConfigureGrid();
                cboCalendarView.SelectedIndex = 1;
                cboStatus.Properties.NullText = "Tất cả trạng thái";
                // Ngày đầu tuần là thứ Hai
                schedulerControl1.OptionsView.FirstDayOfWeek =
                    DevExpress.XtraScheduler.FirstDayOfWeek.Monday;

                // Hiển thị thanh điều hướng
                schedulerControl1.DateNavigationBar.Visible = true;
                schedulerControl1.DateNavigationBar.ShowTodayButton = true;

                // Định dạng ngày trên thanh điều hướng
                schedulerControl1.CustomizeDateNavigationBarCaption +=
                    schedulerControl1_CustomizeDateNavigationBarCaption;

                // Định dạng tiêu đề từng ngày
                schedulerControl1.CustomDrawDayHeader +=
                    schedulerControl1_CustomDrawDayHeader;

                // Khung giờ hiển thị từ 07:00 đến 24:00
                TimeOfDayInterval visibleTime = new TimeOfDayInterval(
                    TimeSpan.FromHours(7),
                    TimeSpan.FromHours(24)
                );

                // Chế độ ngày
                schedulerControl1.DayView.VisibleTime = visibleTime;

                // Chế độ tuần đầy đủ
                schedulerControl1.FullWeekView.VisibleTime = visibleTime;

                // Chế độ tuần làm việc
                schedulerControl1.WorkWeekView.VisibleTime = visibleTime;

                schedulerControl1.ActiveView.LayoutChanged();
                SetView(true);
                SetCalendarDate();
                btnGrid.Click += (s, e) => SetView(true);
                btnList.Click += (s, e) => SetView(false);
               
                cboCalendarView.SelectedIndexChanged += (s, e) => ChangeCalendarView();
                cboStatus.EditValueChanged += (s, e) => ApplyFilters();
                lueEmployee.EditValueChanged += (s, e) => ApplyFilters();
                lueService.EditValueChanged += (s, e) => ApplyFilters();
                btnRefresh.Click += (s, e) => ReloadData();
                btnAdd.Click += (s, e) => { if (OpenAppointmentEditor(null)) ReloadData(); };
                gridView1.DoubleClick += (s, e) => {
                    var row = gridView1.GetFocusedRow() as AppointmentRow;
                    if (row != null && OpenAppointmentEditor(row.Id)) ReloadData();
                };
                schedulerControl1.VisibleIntervalChanged += (s, e) => SyncCalendar();
                initialized = true;
            }
            finally { updating = false; }
            ReloadData();
        }

        private void schedulerControl1_CustomizeDateNavigationBarCaption(
    object sender, CustomizeDateNavigationBarCaptionEventArgs e)
        {
            DateTime start = e.Interval.Start.Date;
            DateTime end = e.Interval.End.AddTicks(-1).Date;

            if (start == end)
            {
                e.Caption = start.ToString("dd/MM");
            }
            else
            {
                e.Caption = $"{start:dd/MM} - {end:dd/MM}";
            }
        }

        private void schedulerControl1_CustomDrawDayHeader(
    object sender, CustomDrawObjectEventArgs e)
        {
            SchedulerHeader header = e.ObjectInfo as SchedulerHeader;

            if (header == null)
                return;

            DateTime date = header.Interval.Start;

            string dayName = date.DayOfWeek == DayOfWeek.Sunday
                ? "Chủ nhật"
                : $"Thứ {(int)date.DayOfWeek + 1}";

            header.Caption = $"{dayName}, {date:dd/MM}";

            e.DrawDefault();
            e.Handled = true;
        }

        private void ConfigureStorage()
        {
            var m = schedulerDataStorage1.Appointments.Mappings;
            m.AppointmentId = nameof(AppointmentRow.Id);
            m.Start = nameof(AppointmentRow.Start);
            m.End = nameof(AppointmentRow.End);
            m.Subject = nameof(AppointmentRow.Subject);
            m.Label = nameof(AppointmentRow.LabelId);
            var labels = schedulerDataStorage1.Appointments.Labels;
            labels.Clear();
            Color[] colors = { Color.Gainsboro, Color.FromArgb(253, 232, 184), Color.FromArgb(248, 213, 222), Color.FromArgb(200, 232, 226), Color.FromArgb(213, 234, 213) };
            for (int i = 0; i < StatusKeys.Length; i++)
                labels.Add(labels.CreateNewLabel(i, StatusNames[i], StatusNames[i], colors[i]));
            schedulerControl1.OptionsCustomization.AllowAppointmentCreate = UsedAppointmentType.None;
            schedulerControl1.OptionsCustomization.AllowAppointmentEdit = UsedAppointmentType.None;
            schedulerControl1.OptionsCustomization.AllowAppointmentDelete = UsedAppointmentType.None;
            schedulerControl1.OptionsCustomization.AllowAppointmentDrag = UsedAppointmentType.None;
            schedulerControl1.OptionsCustomization.AllowAppointmentResize = UsedAppointmentType.None;
        }

        private void ConfigureGrid()
        {
            gridView1.Columns.Clear();
            string[] fields = { "Code", "Start", "End", "CustomerName", "PatientNames", "ServiceNames", "EmployeeNames", "StatusText", "PaymentText" };
            string[] captions = { "Mã lịch", "Bắt đầu", "Kết thúc", "Khách hàng", "Bệnh nhân", "Dịch vụ", "Nhân viên", "Trạng thái", "Thanh toán" };
            for (int i = 0; i < fields.Length; i++)
            {
                var col = gridView1.Columns.AddVisible(fields[i], captions[i]);
                if (i == 1 || i == 2) { col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime; col.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm"; }
            }
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsView.ShowGroupPanel = false;
        }

        private void SetView(bool calendar)
        {
            btnGrid.Checked = calendar;
            btnList.Checked = !calendar;
            tabMain.SelectedTabPage = calendar ? tabCalendar : tabList;
            // Giữ điều hướng ở cả hai chế độ để danh sách cũng có thể đổi ngày.
            ApplyFilters();
        }

        private DateTime PeriodStart()
        {
            if (cboCalendarView.SelectedIndex == 2) return new DateTime(selectedDate.Year, selectedDate.Month, 1);
            if (cboCalendarView.SelectedIndex == 1) return selectedDate.Date.AddDays(-((int)selectedDate.DayOfWeek + 6) % 7);
            return selectedDate.Date;
        }
        private DateTime PeriodEnd()
        {
            var start = PeriodStart();
            return cboCalendarView.SelectedIndex == 2 ? start.AddMonths(1) : start.AddDays(cboCalendarView.SelectedIndex == 1 ? 7 : 1);
        }
        private void SetCalendarDate()
        {
            schedulerControl1.ActiveViewType = cboCalendarView.SelectedIndex == 2 ? SchedulerViewType.Month : cboCalendarView.SelectedIndex == 0 ? SchedulerViewType.Day : SchedulerViewType.FullWeek;
            schedulerControl1.Start = PeriodStart();
            UpdateDateRange();
        }
        private void UpdateDateRange()
        {
           
            tlpDailyStatus.AccessibleDescription = "Thống kê ngày " + selectedDate.ToString("dd/MM/yyyy");
        }
        private void Navigate(int direction)
        {
            selectedDate = cboCalendarView.SelectedIndex == 2 ? selectedDate.AddMonths(direction) : selectedDate.AddDays(direction * (cboCalendarView.SelectedIndex == 1 ? 7 : 1));
            ChangeCalendarView();
        }
        private void ChangeCalendarView()
        {
            if (updating || !initialized) return;
            updating = true;
            try { SetCalendarDate(); } finally { updating = false; }
            ReloadData();
        }
        private void SyncCalendar()
        {
            if (updating || !initialized) return;
            var start = schedulerControl1.Start.Date;
            if (start >= PeriodStart() && start < PeriodEnd()) return;
            selectedDate = start;
            UpdateDateRange();
            ReloadData();
        }
        private void ReloadData()
        {
            if (updating || !initialized) return;
            updating = true;
            try
            {
                var employee = lueEmployee.EditValue;
                var service = lueService.EditValue;
                BindLookup(lueEmployee, LoadEmployees(), employee);
                BindLookup(lueService, LoadServices(), service);
                rows = LoadAppointments(PeriodStart(), PeriodEnd()) ?? new List<AppointmentRow>();
            }
            catch (Exception ex) { XtraMessageBox.Show(this, ex.Message, "Không thể nạp dữ liệu"); }
            finally { updating = false; }
            ApplyFilters();
        }
        private static void BindLookup(LookUpEdit edit, List<LookupRow> data, object oldValue)
        {
            var items = new List<LookupRow> { new LookupRow { Id = "", Name = "Tất cả" } };
            items.AddRange(data ?? new List<LookupRow>());
            edit.Properties.DataSource = items;
            edit.Properties.ValueMember = "Id";
            edit.Properties.DisplayMember = "Name";
            edit.Properties.Columns.Clear();
            edit.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", "Tên"));
            edit.EditValue = items.Any(x => Equals(x.Id, oldValue)) ? oldValue : "";
        }
        private static bool ContainsText(string value, string search)
        { return (value ?? "").IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0; }
        private void ApplyFilters()
        {
            if (updating || !initialized) return;
            updating = true;
            try
            {
                var search = txtSearch.Text.Trim();
                var employee = Convert.ToString(lueEmployee.EditValue);
                var service = Convert.ToString(lueService.EditValue);
                var keys = new HashSet<string>(cboStatus.Properties.Items.Cast<DevExpress.XtraEditors.Controls.CheckedListBoxItem>().Where(x => x.CheckState == CheckState.Checked).Select(x => Convert.ToString(x.Value)));
                bool filterStatus = StatusKeys.Any(keys.Contains);
                bool filterPayment = keys.Contains("Paid") || keys.Contains("Unpaid");
                var baseRows = rows.Where(x => x.Start < PeriodEnd() && x.End > PeriodStart())
                    .Where(x => search.Length == 0 || ContainsText(x.Code, search) || ContainsText(x.CustomerName, search) || ContainsText(x.PatientNames, search) || ContainsText(x.Phone, search))
                    .Where(x => string.IsNullOrEmpty(employee) || x.EmployeeIds.Contains(employee))
                    .Where(x => string.IsNullOrEmpty(service) || x.ServiceIds.Contains(service)).ToList();
                var filtered = baseRows.Where(x => !filterStatus || keys.Contains(x.StatusKey))
                    .Where(x => !filterPayment || keys.Contains(x.IsPaid ? "Paid" : "Unpaid")).ToList();
                schedulerDataStorage1.Appointments.DataSource = filtered;
                grdAppointments.DataSource = filtered;
                UpdateDailyStatus(baseRows);
            }
            finally { updating = false; }
        }
        private void UpdateDailyStatus(List<AppointmentRow> data)
        {
            var day = data.Where(x => x.Start.Date == selectedDate.Date).ToList();
            Label[] labels = { lblStatusPending, lblStatusNotArrived, lblStatusWaiting, lblStatusExamining, lblStatusDone };
            for (int i = 0; i < labels.Length; i++)
                labels[i].Text = string.Format("{0} ({1})", StatusNames[i], day.Count(x => x.StatusKey == StatusKeys[i]));
            lblStatusUnpaid.Text = "Chưa thanh toán (" + day.Count(x => !x.IsPaid) + ")";
            lblStatusPaid.Text = "Đã thanh toán (" + day.Count(x => x.IsPaid) + ")";
        }
        private void schedulerControl1_Click(object sender, EventArgs e)
        {
            if (updating || !initialized) return;
            var interval = schedulerControl1.SelectedInterval;
            if (interval.Start.Date >= PeriodStart() && interval.Start.Date < PeriodEnd())
            { selectedDate = interval.Start.Date; UpdateDateRange(); ApplyFilters(); }
        }
        private void txtSearch_EditValueChanged(object sender, EventArgs e) { ApplyFilters(); }
        private void tlpToolbar_Paint(object sender, PaintEventArgs e) { }
        private void tlpActions_Paint(object sender, PaintEventArgs e) { }

        private List<AppointmentRow> LoadAppointments(DateTime fromInclusive, DateTime toExclusive)
        {
            // TODO Mai Long: Nạp lịch giao với khoảng [fromInclusive, toExclusive), mỗi lịch đúng một dòng.
            // TODO Mai Long: Gom bệnh nhân, dịch vụ, nhân viên; map trạng thái DB sang StatusKeys và IsPaid.
            return new List<AppointmentRow>();
        }
        private List<LookupRow> LoadEmployees()
        {
            // TODO Mai Long: Nạp nhân viên từ database, Id cùng kiểu chuỗi với EmployeeIds.
            return new List<LookupRow>();
        }
        private List<LookupRow> LoadServices()
        {
            // TODO Mai Long: Nạp dịch vụ từ database, Id cùng kiểu chuỗi với ServiceIds.
            return new List<LookupRow>();
        }
        private bool OpenAppointmentEditor(string appointmentId)
        {
            // TODO Mai Long: Mở form thêm nếu Id null, sửa nếu có Id; trả true khi lưu thành công.
            XtraMessageBox.Show(this, "Chưa tích hợp form lịch khám.", "Thông báo");
            return false;
        }
        public sealed class LookupRow { public string Id { get; set; } public string Name { get; set; } }
        public sealed class AppointmentRow
        {
            public string Id { get; set; }
            public string Code { get; set; }
            public DateTime Start { get; set; }
            public DateTime End { get; set; }
            public string CustomerName { get; set; }
            public string Phone { get; set; }
            public string PatientNames { get; set; }
            public string ServiceNames { get; set; }
            public string EmployeeNames { get; set; }
            public List<string> EmployeeIds { get; set; } = new List<string>();
            public List<string> ServiceIds { get; set; } = new List<string>();
            public string StatusKey { get; set; }
            public bool IsPaid { get; set; }
            public int LabelId { get { return Math.Max(0, Array.IndexOf(StatusKeys, StatusKey)); } }
            public string StatusText { get { int i = Array.IndexOf(StatusKeys, StatusKey); return i < 0 ? "Chưa xác định" : StatusNames[i]; } }
            public string PaymentText { get { return IsPaid ? "Đã thanh toán" : "Chưa thanh toán"; } }
            public string Subject { get { return CustomerName + " - " + PatientNames + " - " + ServiceNames; } }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new frmAppointmentEdit())
            {
                frm.ShowDialog(this);
            }
        }
    }
}
