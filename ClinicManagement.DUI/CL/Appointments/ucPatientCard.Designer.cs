using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
namespace ClinicManagement.DUI.CL.Appointments
{
 partial class ucPatientCard
 {
  private void InitializeComponent()
  {
   this.card = new RoundedPanel();
   this.luePatient = new LookUpEdit();
   ((System.ComponentModel.ISupportInitialize)(this.luePatient.Properties)).BeginInit();
   this.btnRemove = new RoundedButton();
   this.SuspendLayout();
   this.Size=new Size(540,58);
   this.card.Dock=DockStyle.Fill;
   this.card.Size=new Size(540,58);
   this.card.Radius=16;
   this.card.Name = "card";
   this.Controls.Add(this.card);
   this.luePatient.Location=new Point(14,12);
   this.luePatient.Size=new Size(470,32);
   this.luePatient.Properties.AutoHeight=false;
   this.luePatient.Properties.NullText="Chọn bệnh nhân";
   this.luePatient.Anchor=AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
   this.luePatient.Name = "luePatient";
   this.card.Controls.Add(this.luePatient);
   this.btnRemove.Text="×";
   this.btnRemove.Location=new Point(494,12);
   this.btnRemove.Size=new Size(32,32);
   this.btnRemove.Radius=16;
   this.btnRemove.BorderColor=Color.Gainsboro;
   this.btnRemove.Anchor=AnchorStyles.Top | AnchorStyles.Right;
   this.btnRemove.Name = "btnRemove";
   this.card.Controls.Add(this.btnRemove);
   this.BackColor=Color.White;
   ((System.ComponentModel.ISupportInitialize)(this.luePatient.Properties)).EndInit();
   this.ResumeLayout(false);
  }
  private RoundedPanel card;
  private LookUpEdit luePatient;
  private RoundedButton btnRemove;
 }
}
