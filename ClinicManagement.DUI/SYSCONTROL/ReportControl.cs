using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

namespace ClinicManagement.DUI.SYSCONTROL
{
    public partial class ReportControl : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler ValueChanged;
        Library.WebCore.ResultMessage objResultMessage = null;
        private DataTable dtbReport;

        GridCheckMarksSelection gridCheckMarksSA;

        private int _ReportID = -1;
        public int ReportID
        {
            get { return _ReportID; }
            set
            {
                _ReportID = value;
                if (_ReportID > 0)
                    gridLookUpEdit1.EditValue = _ReportID;
            }
        }

        private string _ReportName;
        public string ReportName
        {
            get { return _ReportName; }
            set { _ReportName = value; }
        }


        private BO.MD.Report _objReport = null;
        public BO.MD.Report objReport
        {
            get { return _objReport; }
            set { _objReport = value; }
        }


        private string _ReportIDList;
        public string ReportIDList
        {
            get { return _ReportIDList; }
            set { _ReportIDList = value; }
        }

        private int _OldReportID = -1;
        public int OldReportID
        {
            get { return _OldReportID; }
            set { _OldReportID = value; }
        }

        private bool _IsMultiSelect = false;
        public bool IsMultiSelect
        {
            get { return _IsMultiSelect; }
            set { _IsMultiSelect = value; }
        }

        private bool _IsBarcode = false;
        public bool IsBarcode
        {
            get { return _IsBarcode; }
            set { _IsBarcode = value; }
        }

        public ReportControl()
        {
            InitializeComponent();
        }


        public void InitControl(bool bolIsMultiSelect)
        {
            object[] objKeyword = new object[] {
                "@IsDeleted", false,
                "@KeyWord", "",
                "@IsActive", 1,
                "@ModeDescription", (IsBarcode ? "BARCODE_PRD" : "")
            };
            objResultMessage = new ClinicManagement.DA.MD.DA_Report().SearchData(ref dtbReport, objKeyword);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            gridLookUpEdit1.Properties.DataSource = dtbReport;
            gridLookUpEdit1.Properties.ValueMember = "REPORTID";
            gridLookUpEdit1.Properties.DisplayMember = "REPORTNAME";
            gridLookUpEdit1.CustomDisplayText += new CustomDisplayTextEventHandler(gridLookUpEdit1_CustomDisplayText);
            gridLookUpEdit1.Properties.PopulateViewColumns();
            this.IsMultiSelect = bolIsMultiSelect;
            gridLookUpEdit1View.OptionsSelection.MultiSelect = bolIsMultiSelect;
            if (bolIsMultiSelect)
            {
                gridCheckMarksSA = new GridCheckMarksSelection(gridLookUpEdit1.Properties);
                gridCheckMarksSA.SelectionChanged += new GridCheckMarksSelection.SelectionChangedEventHandler(gridCheckMarks_SelectionChanged);
                gridLookUpEdit1.Properties.Tag = gridCheckMarksSA;
            }
            else
            {
                
            }
            GetAllIDList();
        }

        private void InitReport(DataRow row)
        {
            if (this.objReport == null)
                this.objReport = new BO.MD.Report();
            objReport.ReportID = this.ReportID = Convert.ToInt32(row["REPORTID"]);
            objReport.ReportName = this.ReportName = Convert.ToString(row["REPORTNAME"]);
            objReport.FileRDLC = this.ReportName = Convert.ToString(row["FILERDLC"]);
        }

        private void GetAllIDList()
        {
            if (dtbReport == null)
                return;
            foreach (DataRow row in dtbReport.Rows)
            {
                ReportIDList += "<" + row["REPORTID"].ToString() + ">";
            }
        }
        private void gridLookUpEdit1_CustomDisplayText(object sender, CustomDisplayTextEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sb2 = new StringBuilder();
            GridCheckMarksSelection gridCheckMark = sender is GridLookUpEdit ? (sender as GridLookUpEdit).Properties.Tag as GridCheckMarksSelection :
                                                                                    (sender as RepositoryItemGridLookUpEdit).Tag as GridCheckMarksSelection;

            if (gridCheckMark == null) return;
            foreach (DataRowView f in gridCheckMark.Selection)
            {
                if (sb.ToString().Length > 0)
                {
                    sb.Append(", ");
                }
                DataRow row = ((DataRowView)f).Row;

                sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                sb2.Append("<" + row[gridLookUpEdit1.Properties.ValueMember] + ">");
            }
            e.DisplayText = sb.ToString();
            this.ReportIDList = sb2.ToString();
            if (string.IsNullOrWhiteSpace(this.ReportIDList))
                GetAllIDList();
        }

        void gridCheckMarks_SelectionChanged(object sender, EventArgs e)
        {
            if (ActiveControl is GridLookUpEdit)
            {
                StringBuilder sb = new StringBuilder();
                StringBuilder sb2 = new StringBuilder();
                foreach (DataRowView f in (sender as GridCheckMarksSelection).Selection)
                {
                    if (sb.ToString().Length > 0)
                    {
                        sb.Append(", ");
                    }
                    DataRow row = ((DataRowView)f).Row;
                    sb.Append(row[gridLookUpEdit1.Properties.DisplayMember]);
                    sb2.Append("<" + row[gridLookUpEdit1.Properties.ValueMember] + ">");
                }
                (ActiveControl as GridLookUpEdit).Text = sb.ToString();
                this.ReportIDList = sb2.ToString();
                if (string.IsNullOrWhiteSpace(this.ReportIDList))
                    GetAllIDList();
            }
        }

        private void gridLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (this.IsMultiSelect)
                return;
            OldReportID = gridLookUpEdit1.OldEditValue == null || gridLookUpEdit1.OldEditValue.ToString() == "" ? -1 : (int)gridLookUpEdit1.OldEditValue;
            if (gridLookUpEdit1.EditValue == null)
            {
                this.ReportID = -1;
                return;
            }

            this.ReportID = (int)gridLookUpEdit1.EditValue;
            if (dtbReport != null)
            {
                DataRow[] row = dtbReport.Select("REPORTID = " + _ReportID + "");
                if (row.Length > 0)
                {
                    this.ReportName = Convert.ToString(row[0]["REPORTNAME"]);
                    this.InitReport(row[0]);
                }
            }
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }
    }
}
