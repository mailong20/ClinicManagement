using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
namespace ClinicManagement.DUI.CL.Appointments {
public partial class ucPatientCard : UserControl {
 public event EventHandler RemoveRequested;
 public ucPatientCard(){InitializeComponent();btnRemove.Click+=(s,e)=>RemoveRequested?.Invoke(this,EventArgs.Empty);}
 public LookUpEdit PatientEditor {get{return luePatient;}}
}
}
