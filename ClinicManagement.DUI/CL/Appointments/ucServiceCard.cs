using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
namespace ClinicManagement.DUI.CL.Appointments {
public partial class ucServiceCard : UserControl {
 public event EventHandler RemoveRequested;
 public ucServiceCard(){InitializeComponent();btnRemove.Click+=(s,e)=>RemoveRequested?.Invoke(this,EventArgs.Empty);btnMinus.Click+=(s,e)=>{Quantity=Math.Max(1,Quantity-1);};btnPlus.Click+=(s,e)=>{Quantity++;};}
 public int Quantity {get{return int.Parse(lblQuantity.Text);}set{lblQuantity.Text=Math.Max(1,value).ToString();}}
 public LookUpEdit ServiceEditor {get{return lueService;}} public LookUpEdit EmployeeEditor {get{return lueEmployee;}} public LookUpEdit PatientEditor {get{return luePatient;}}
 public void SetTime(DateTime start,DateTime end){lblTime.Text=string.Format("{0:HH:mm} - {1:HH:mm} ({2:0} phút)",start,end,(end-start).TotalMinutes);}
}}
