using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmPayment : DevExpress.XtraEditors.XtraForm
    {
        public decimal TotalAmount = 0;
        public frmPayment()
        {
            InitializeComponent();
        }

        private void frmPayment_Load(object sender, EventArgs e)
        {
            vndTotalAmount.EditValue = TotalAmount;
            ReCommendPayment();
        }

        private void ReCommendPayment()
        {
            decimal decRound = Math.Round(TotalAmount, 4);
            vndPaid.EditValue = decRound;
        }

        private void vndPaid_EditValueChanged(object sender, EventArgs e)
        {
            decimal decTotalAmount = 0;
            decimal decPaid = 0;
            decTotalAmount = Convert.ToDecimal(vndTotalAmount.EditValue);
            decPaid = Convert.ToDecimal(vndPaid.EditValue);

            vndRemainingDebt.EditValue = Math.Abs(decTotalAmount - decPaid);
            labelRemainingDebt.Text = (decPaid > decTotalAmount ? "Tiền thừa:" : "Công nợ:");
        }
    }
}