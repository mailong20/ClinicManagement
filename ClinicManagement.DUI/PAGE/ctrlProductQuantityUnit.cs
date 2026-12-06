using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ClinicManagement.BO.MD;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.PAGE
{
    public partial class ctrlProductQuantityUnit : DevExpress.XtraEditors.XtraUserControl
    {
        public List<ClinicManagement.BO.MD.ProductUnit> lstProductUnit = new List<BO.MD.ProductUnit>();
        public string strProductCode = string.Empty;
        private DataTable dtbQuantityUnit = null;

        private bool bolIsLoad = false;
        public bool IsLoad
        {
            get { return bolIsLoad; }
            set { bolIsLoad = value;
                if (bolIsLoad)
                {
                    LoadCombobox();
                    bolIsLoad = false;
                }
            }
        }

        public ctrlProductQuantityUnit()
        {
            InitializeComponent();
            grvMain.OptionsBehavior.AutoSelectAllInEditor = true;
            grvMain.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseUp;
        }

        private void LoadCombobox()
        {
            if (dtbQuantityUnit == null)
            {
                dtbQuantityUnit = new DataTable();
                dtbQuantityUnit.Columns.Add(new DataColumn("QUANTITYUNITID", typeof(Int32)));
                dtbQuantityUnit.Columns.Add(new DataColumn("QUANTITYUNITNAME", typeof(String)));
            }
            else
                dtbQuantityUnit.Clear();

            object[] objKeyword = new object[]
                {
                    "@ISDELETED", 0,
                    "@ISACTIVE", 1,
                    "@KEYWORD", string.Empty
                };
            new DA.MD.DA_QuantityUnit().SearchData(ref dtbQuantityUnit, objKeyword);
            searchQuantityUnit.DataSource = dtbQuantityUnit;
        }

        private void ctrlProductQuantityUnit_Load(object sender, EventArgs e)
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grvMain);
            colInputPrice.Visible = Globals.bolViewInputPrice;
            colSalePrice.Visible = Globals.bolViewSalePrice;
            
            colInputPrice.OptionsColumn.ShowInCustomizationForm = Globals.bolViewInputPrice;
            colSalePrice.OptionsColumn.ShowInCustomizationForm = Globals.bolViewSalePrice;
        }

        public void InitControlByPriceList()
        {
            btnAdd.Enabled = btnDeleted.Enabled = false;
            panelControl2.Visible = false;
            // colQuantityUnitID.OptionsColumn.AllowEdit = false;
            colRatio.OptionsColumn.AllowEdit = false;
        }

        public void RefreshGrid()
        {
            if (lstProductUnit != null)
            {
                grdMain.DataSource = (from itm in lstProductUnit
                                      where itm.IsDeleted == false
                                      select itm).ToList();
                grdMain.RefreshDataSource();
            }
        }

        public void FocusCellPrice(int intRowIndex)
        {
            if (lstProductUnit.Count > 0)
            {
                grvMain.FocusedColumn = grvMain.VisibleColumns[1];
                grvMain.FocusedRowHandle = intRowIndex;
                grvMain.Focus();
                grvMain.ShowEditor();
            }
        }

        public void btnAdd_Click(object sender, EventArgs e)
        {
            if (!btnAdd.Enabled)
                return;
            if (lstProductUnit == null)
                lstProductUnit = new List<BO.MD.ProductUnit>();

            bool bolIsDefault = true;
            if (lstProductUnit != null && lstProductUnit.Count() > 0)
                bolIsDefault = false;
            ProductUnit objUnit = new ProductUnit();
            objUnit.CreatedUser = Globals.Default.objLoginUser.UserID;
            objUnit.CreatedUserName = Globals.Default.objLoginUser.UserID.ToString() + " - " + Globals.Default.objLoginUser.FullName;
            objUnit.CreatedDate = DateTime.Now;
            objUnit.IsActive = true;
            objUnit.IsDefault = bolIsDefault;
            objUnit.Ratio = 1;
            objUnit.Weight = 0;
            if (bolIsDefault)
            {
                objUnit.QuantityUnitID = Convert.ToInt32(ClinicManagement.DUI.Properties.Settings.Default["QuantityUnitID"]);
                objUnit.BarCode = strProductCode;
            }
            else
            {
                objUnit.BarCode = lstProductUnit[0].BarCode;
            }

            lstProductUnit.Add(objUnit);
            RefreshGrid();
            FocusCellPrice(lstProductUnit.Count - 1);
        }

        private void btnDeleted_Click(object sender, EventArgs e)
        {
            if (!btnDeleted.Enabled)
                return;
            if (grvMain.FocusedRowHandle < 0)
            {
                MessageBoxObject.MessagesWarning(this, "Vui lòng chọn đơn vị để hủy!");
                return;
            }
            BO.MD.ProductUnit objUnit = (BO.MD.ProductUnit)grvMain.GetRow(grvMain.FocusedRowHandle);
            if (objUnit == null)
                return;
            if (objUnit.IsDefault)
            {
                MessageBoxObject.MessagesWarning(this, "Không được phép hủy đơn vị mặc định!");
                return;
            }
            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn hủy đơn vị đang chọn?", 2) == DialogResult.Yes)
            {
                int intProductUnitID = objUnit.ProductUnitID;
                if (intProductUnitID < 1)
                {
                    lstProductUnit.Remove(objUnit);
                }
                else
                {
                    objUnit.IsDeleted = true;
                    objUnit.DeletedUser = Globals.Default.objLoginUser.UserID;
                }
                RefreshGrid();
            }
        }

        private void grvMain_ShowingEditor(object sender, CancelEventArgs e)
        {
            if (grvMain.FocusedRowHandle < 0)
                return;
            if (grvMain.FocusedColumn.FieldName.ToUpper() == "RATIO" || grvMain.FocusedColumn.FieldName.ToUpper() == "ISACTIVE")
            {
                BO.MD.ProductUnit objUnit = (BO.MD.ProductUnit)grvMain.GetRow(grvMain.FocusedRowHandle);
                if (objUnit != null)
                {
                    if (objUnit.IsDefault)
                        e.Cancel = true;
                }
            }
        }

        private void grvMain_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.Name == "colQuantityUnitID")
            {
                DevExpress.XtraGrid.Views.Grid.GridView editor = (DevExpress.XtraGrid.Views.Grid.GridView)sender;
                BO.MD.ProductUnit objDetail = (ProductUnit)grvMain.GetRow(e.RowHandle);
                if (objDetail != null)
                {
                    objDetail.QuantityUnitName = editor.GetRowCellDisplayText(e.RowHandle, e.Column);
                }
            }
        }
    }
}
