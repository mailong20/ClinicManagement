using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Library.AppCore.CustomControls.Product
{
    partial class frmProductQuickSearch : Form
    {

        #region Variables

        private String strTextSearch = "";

        private bool bolSearchByID = true;
        private bool bolSearchByName = true;
        private bool bolSearchByIMEI = true;

        private bool bolShowChkID = true;
        private bool bolShowChkName = true;
        private bool bolShowChkIMEI = true;

        #endregion

        #region Properties

        public String TextSearch
        {
            get { return strTextSearch; }
            set { strTextSearch = value; }
        }

        public bool SearchByID
        {
            get { return bolSearchByID; }
            set 
            { 
                bolSearchByID = value;
                chkProductID.Checked = bolSearchByID;
            }
        }

        public bool SearchByName
        {
            get { return bolSearchByName; }
            set
            {
                bolSearchByName = value;
                chkProductName.Checked = bolSearchByName;
            }
        }

        public bool SearchByIMEI
        {
            get { return bolSearchByIMEI; }
            set
            {
                bolSearchByIMEI = value;
                chkIMEI.Checked = bolSearchByIMEI;
            }
        }

        public bool ShowChkID
        {
            get { return bolShowChkID; }
            set { bolShowChkID = value; }
        }

        public bool ShowChkName
        {
            get { return bolShowChkName; }
            set { bolShowChkName = value; }
        }

        public bool ShowChkIMEI
        {
            get { return bolShowChkIMEI; }
            set { bolShowChkIMEI = value; }
        }

        #endregion

        #region Contructors

        public frmProductQuickSearch()
        {
            InitializeComponent();
            chkProductID.Visible = bolShowChkID;
            chkProductName.Visible = bolShowChkName;
            chkIMEI.Visible = bolShowChkIMEI;
        }

        #endregion

        #region Support Fucntions

        public void ShowCheck(bool bolShow)
        {
            chkIMEI.Visible = bolShow;
            chkProductID.Visible = bolShow;
            chkProductName.Visible = bolShow;
        }
        #endregion

        #region Event Functions

        private void frmSearchProduct_Load(object sender, EventArgs e)
        {
            chkIMEI.Visible = bolShowChkIMEI;
            chkProductID.Visible = bolShowChkID;
            chkProductName.Visible = bolShowChkName;
            this.ActiveControl = txtSearch;
        }

        private void cmdSearch_Click(object sender, EventArgs e)
        {
            strTextSearch = txtSearch.Text;
            bolSearchByID = chkProductID.Checked;
            bolSearchByName = chkProductName.Checked;
            bolSearchByIMEI = chkIMEI.Checked;
        }

        #endregion



    }
}