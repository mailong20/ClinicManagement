using System;
using System.Data;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmReport : DevExpress.XtraEditors.XtraForm
    {
        public ClinicManagement.BO.MD.Report objReport = null;
        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public DataRow rowCopy = null;
        public frmReport()
        {
            InitializeComponent();
        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            if (objReport != null)
            {
                bolIsUpdated = true;
                textReportID.Text = objReport.ReportID.ToString();
                textReportName.Text = objReport.ReportName;
                textPageSize.Text = objReport.PageSize;
                textFileRDLC.Text = objReport.FileRDLC;
                textPrintName.Text = objReport.PrinterName;
                textDescription.Text = objReport.Description;
                textWidth.EditValue = objReport.SizeWidth;
                textHeigth.EditValue = objReport.SizeHeigth;
                textPixelWidth.EditValue = objReport.PixelWidth;
                textPixcelHeigth.EditValue = objReport.PixelHeigth;
                chkIsActive.Checked = objReport.IsActive;
                textTop.EditValue = objReport.MarginTop;
                textBottom.EditValue = objReport.MarginBottom;
                textLeft.EditValue = objReport.MarginLeft;
                textRigth.EditValue = objReport.MarginRigth;
                textCopies.EditValue = objReport.Copies;
                checkLandscape.Checked = objReport.Landscape;
                chkIsCloseForm.Visible = false;
            }
            else
            {
                chkIsActive.Checked = true;
                if (rowCopy != null)
                {
                    // Nhân bản biểu mẫu
                    textReportName.Text = rowCopy["REPORTNAME"].ToString();
                    textPageSize.Text = rowCopy["PAGESIZE"].ToString();
                    textFileRDLC.Text = rowCopy["FILERDLC"].ToString();
                    textPrintName.Text = rowCopy["PRINTERNAME"].ToString();
                    textDescription.Text = rowCopy["DESCRIPTION"].ToString();
                    textWidth.EditValue = rowCopy["SIZEWIDTH"].ToString();
                    textHeigth.EditValue = rowCopy["SIZEHEIGTH"].ToString();
                    textPixelWidth.EditValue = rowCopy["PIXELWIDTH"].ToString();
                    textPixcelHeigth.EditValue = rowCopy["PIXELHEIGTH"].ToString();
                    textTop.EditValue = rowCopy["MARGINTOP"].ToString();
                    textBottom.EditValue = rowCopy["MARGINBOTTOM"].ToString();
                    textLeft.EditValue = rowCopy["MARGINLEFT"].ToString();
                    textRigth.EditValue = rowCopy["MARGINRIGTH"].ToString();
                    textCopies.EditValue = rowCopy["COPIES"].ToString();
                    checkLandscape.Checked = Convert.ToBoolean(rowCopy["LANDSCAPE"]);
                }
            }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textReportName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập tên biểu mẫu!");
                textReportName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textFileRDLC.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn file RDLC!");
                textFileRDLC.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textPageSize.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập loại giấy!");
                textPageSize.Focus();
                return false;
            }
            
                return true;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;
            if (!ValidData())
                return;
            if (!bolIsUpdated)
                objReport = new BO.MD.Report();
            objReport.ReportName = textReportName.Text.Trim();
            objReport.PageSize = textPageSize.Text.Trim();
            objReport.FileRDLC = textFileRDLC.Text.Trim();
            objReport.PrinterName = textPrintName.Text.Trim();
            objReport.ReportNameChar = Globals.BoDauTiengViet(textReportName.Text.Trim());
            objReport.Description = textDescription.Text.Trim();
            objReport.SizeWidth = Convert.ToDecimal(textWidth.Text.Trim());
            objReport.SizeHeigth = Convert.ToDecimal(textHeigth.Text.Trim());
            objReport.PixelWidth = Convert.ToDecimal(textPixelWidth.Text.Trim());
            objReport.PixelHeigth = Convert.ToDecimal(textPixcelHeigth.Text.Trim());
            objReport.IsActive = chkIsActive.Checked;
            objReport.MarginTop = Convert.ToDecimal(textTop.Text.Trim());
            objReport.MarginBottom = Convert.ToDecimal(textBottom.Text.Trim());
            objReport.MarginLeft = Convert.ToDecimal(textLeft.Text.Trim());
            objReport.MarginRigth = Convert.ToDecimal(textRigth.Text.Trim());
            objReport.Copies = Convert.ToInt32(textCopies.Text.Trim());
            objReport.Landscape = checkLandscape.Checked;
            if (bolIsUpdated)
            {
                objReport.UpdatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Report().Update(objReport);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            else
            {
                objReport.CreatedUser = Globals.Default.objLoginUser.UserID;
                objResultMessage = new ClinicManagement.DA.MD.DA_Report().Insert(objReport);
                if (objResultMessage.IsError)
                {
                    Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                    return;
                }
            }
            bolIsReloadPage = true;
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu biểu mẫu thành công!");
            if (bolIsUpdated || chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
            else
            {
                textReportName.Focus();
                textReportName.SelectAll();
            }
            Globals.LoadDataCache();
        }

        private void frmReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textPrintName_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            frmChoosePrinter frm = new frmChoosePrinter();
            frm.strPrinterName = textPrintName.Text;
            if (frm.ShowDialog() == DialogResult.OK)
                textPrintName.Text = frm.strPrinterName;
        }

        private void textFileRDLC_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (!textFileRDLC.Enabled)
                return;
            OpenFileDialog openFile = new System.Windows.Forms.OpenFileDialog();
            openFile.Title = "Chọn file rdlc";
            openFile.Filter = "Report Files *.rdlc|*.rdlc";
            openFile.InitialDirectory = Application.StartupPath + "\\PRINTS";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                textFileRDLC.Text = openFile.FileName.Replace(Application.StartupPath, "");
            }
        }
    }
}
