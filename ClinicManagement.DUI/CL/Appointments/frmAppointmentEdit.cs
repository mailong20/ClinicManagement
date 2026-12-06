using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
namespace ClinicManagement.DUI.CL.Appointments {
public partial class frmAppointmentEdit : XtraForm {
 public frmAppointmentEdit():this(DateTime.Now){}
 public frmAppointmentEdit(DateTime start)
 {
 InitializeComponent();
 if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
 InitializeLogic(start);
 }
 private void InitializeLogic(DateTime start){LookAndFeel.UseDefaultLookAndFeel=false;LookAndFeel.SkinName="WXI";dtDate.DateTime=start.Date;tmStart.Time=start;tmEnd.Time=start.AddMinutes(30);cboStatus.SelectedIndex=1;btnClose.Click+=(s,e)=>Close();btnPatient.Click+=(s,e)=>AddPatient();btnService.Click+=(s,e)=>AddService();btnSave.Click+=(s,e)=>SaveAppointment(false);btnStart.Click+=(s,e)=>SaveAppointment(true);dtDate.EditValueChanged+=(s,e)=>UpdateSummary();tmStart.EditValueChanged+=(s,e)=>UpdateSummary();tmEnd.EditValueChanged+=(s,e)=>UpdateSummary();pnlBody.SizeChanged+=(s,e)=>ResizeCards();Shown+=(s,e)=>{LoadCustomers();ResizeCards();};AddPatient();AddService();UpdateSummary();}
 private void UpdateSummary(){var d=dtDate.DateTime.Date.Add(tmStart.Time.TimeOfDay);lblDateSummary.Text=d.ToString("HH:mm, dddd dd/MM",new CultureInfo("vi-VN"));foreach(var c in flpServices.Controls.OfType<ucServiceCard>())c.SetTime(d,EndTime(d));}
 private DateTime EndTime(DateTime start){var end=start.Date.Add(tmEnd.Time.TimeOfDay);return end<start?end.AddDays(1):end;}
 private void ResizeCards(){int w=Math.Max(100,pnlBody.ClientSize.Width-SystemInformation.VerticalScrollBarWidth-4);foreach(Control c in flpPatients.Controls)c.Width=w;foreach(Control c in flpServices.Controls)c.Width=w;}
 private void AddPatient(){var c=new ucPatientCard{Margin=new Padding(0,0,0,8)};c.RemoveRequested+=(s,e)=>{flpPatients.Controls.Remove(c);c.Dispose();RefreshPatientLookups();};c.PatientEditor.EditValueChanged+=(s,e)=>RefreshPatientLookups();flpPatients.Controls.Add(c);LoadPatients(c);ResizeCards();}
 private void AddService(){var c=new ucServiceCard{Margin=new Padding(0,0,0,8)};c.RemoveRequested+=(s,e)=>{flpServices.Controls.Remove(c);c.Dispose();};flpServices.Controls.Add(c);LoadServices(c);LoadEmployees(c);RefreshPatientLookups();ResizeCards();UpdateSummary();}
 private void LoadCustomers(){// TODO Mai Long: Nạp khách hàng, gán DataSource, DisplayMember, ValueMember; khi đổi khách hàng cập nhật danh sách bệnh nhân.
 }
 private void LoadPatients(ucPatientCard card){// TODO Mai Long: Nạp bệnh nhân thuộc khách hàng đang chọn vào card.PatientEditor.
 }
 private void LoadServices(ucServiceCard card){// TODO Mai Long: Nạp dịch vụ, sản phẩm vào card.ServiceEditor.
 }
 private void LoadEmployees(ucServiceCard card){// TODO Mai Long: Nạp nhân viên vào card.EmployeeEditor theo dịch vụ.
 }
 private void RefreshPatientLookups(){// TODO Mai Long: Gán các bệnh nhân đã chọn vào PatientEditor của từng ucServiceCard, giữ lựa chọn hợp lệ.
 }
 private void SaveAppointment(bool startExam){// TODO Mai Long: Kiểm tra dữ liệu, lưu lịch và chi tiết bệnh nhân/dịch vụ trong transaction; nếu startExam thì chuyển sang khám sau khi lưu thành công.
 XtraMessageBox.Show("Chưa kết nối chức năng lưu lịch khám.","Thông báo");}

       
    }
}
