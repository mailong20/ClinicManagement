using DevExpress.XtraGrid.Views.BandedGrid;
using ClinicManagement.BO.MD;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ClinicManagement.DUI.FORMDIALOG
{
    public partial class frmPriceLevel : DevExpress.XtraEditors.XtraForm
    {

        private bool bolIsUpdated = false;
        Library.WebCore.ResultMessage objResultMessage = null;
        public bool bolIsReloadPage = false;
        public frmPriceLevel()
        {
            InitializeComponent();
        }

        private void InitializePriceLevelGrid()
        {
            BandedGridView view = new BandedGridView(grdControlMain);
            grdControlMain.MainView = view;
            view.ValidateRow += bandedGridView1_ValidateRow;
            grdControlMain.ViewCollection.Add(view);
            view.OptionsBehavior.AutoSelectAllInEditor = true;
            view.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseUp;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsBehavior.Editable = true;
            view.OptionsView.ColumnAutoWidth = false;

            // Cột GroupName
            GridBand bandInfo = view.Bands.AddBand("Customer Group");
            bandInfo.VisibleIndex = 0;
            bandInfo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            bandInfo.Columns.Add(AddTextColumn(view, "CustomerGroupName", "Nhóm KH", 200, false));

            // Tạo 5 band PriceLevel
            for (int i = 1; i <= 5; i++)
            {
                GridBand band = view.Bands.AddBand($"Level {i}");
                band.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                band.VisibleIndex = i;

                band.Columns.Add(AddNumericColumn(view, $"Level{i}QtyFrom", "From", 80));
                band.Columns.Add(AddNumericColumn(view, $"Level{i}QtyTo", "To", 80));
            }
        }


        private BandedGridColumn AddNumericColumn(BandedGridView view, string field, string caption, int width)
        {
            var col = new BandedGridColumn
            {
                FieldName = field,
                Caption = caption,
                Visible = true,
                Width = width
            };

            // Format tuỷ biến
            col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            col.DisplayFormat.FormatString = "n0";

            // Editor số
            var editor = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            editor.IsFloatValue = true;
            editor.EditMask = "n0";
            editor.MinValue = 0;                    // ⭐ Không cho nhập số âm
            editor.MaxValue = 999999999;            // Optional

            col.ColumnEdit = editor;

            view.Columns.Add(col);

            return col;
        }

        private BandedGridColumn AddTextColumn(BandedGridView view, string field, string caption, int width, bool editable = true)
        {
            BandedGridColumn col = new BandedGridColumn
            {
                FieldName = field,
                Caption = caption,
                Visible = true,
                Width = width,
                OptionsColumn = { AllowEdit = editable }
            };
            view.Columns.Add(col);
            return col;
        }


        private void bandedGridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            BandedGridView view = sender as BandedGridView;

            for (int i = 1; i <= 5; i++)
            {
                decimal from = Convert.ToDecimal(view.GetRowCellValue(e.RowHandle, $"Level{i}QtyFrom"));
                decimal to = Convert.ToDecimal(view.GetRowCellValue(e.RowHandle, $"Level{i}QtyTo"));

                // Không cho âm
                if (from < 0)
                {
                    e.Valid = false;
                    e.ErrorText = "Không được âm";
                }
                if (to < 0)
                {
                    e.Valid = false;
                    //view.SetColumnError(view.Columns["QtyTo"], "Qty To không được âm");
                    e.ErrorText = "Không được âm";
                }

                if (to > 0 && from > to)
                {
                    e.Valid = false;
                    e.ErrorText = $"Level {i}: From phải nhỏ hơn To";
                    break;
                }
            }
        }


        private string BuildJsonFromGrid()
        {
            var list = new List<object>();
            BandedGridView view = (BandedGridView)grdControlMain.MainView;

            for (int i = 0; i < view.RowCount; i++)
            {
                // Lấy CustomerGroupId từ cell
                int customerGroupId = Convert.ToInt32(
                    view.GetRowCellValue(i, "CustomerGroupId")
                );

                // Loop qua 5 mức giá
                for (int lvl = 1; lvl <= 5; lvl++)
                {
                    string colFrom = $"Level{lvl}QtyFrom";
                    string colTo = $"Level{lvl}QtyTo";

                    decimal qtyFrom = Convert.ToDecimal(
                        view.GetRowCellValue(i, colFrom) ?? 0
                    );

                    decimal qtyTo = Convert.ToDecimal(
                        view.GetRowCellValue(i, colTo) ?? 0
                    );

                    list.Add(new
                    {
                        CustomerGroupId = customerGroupId,
                        QtyFrom = qtyFrom,
                        QtyTo = qtyTo,
                        PriceLevel = lvl
                    });
                }
            }

            return JsonConvert.SerializeObject(list);
        }
        private List<CustomerGroupPriceLevelDto> LoadMockData()
        {
            List<CustomerGroupPriceLevelDto> priceLevels = new List<CustomerGroupPriceLevelDto>();
            new DA.MD.DA_CustomerGroup().LoadPriceLevel(ref priceLevels);
            return priceLevels;
        }

        private void frmPriceLevel_Load(object sender, EventArgs e)
        {
            InitializePriceLevelGrid();
            grdControlMain.DataSource = LoadMockData();
        }

        private bool CheckOverlapInRow(BandedGridView view, int rowHandle, out string error)
        {
            error = "";

            for (int i = 1; i <= 5; i++)
            {
                decimal from1 = Convert.ToDecimal(view.GetRowCellValue(rowHandle, $"Level{i}QtyFrom"));
                decimal to1 = Convert.ToDecimal(view.GetRowCellValue(rowHandle, $"Level{i}QtyTo"));

                if (from1 == 0 && to1 == 0)
                    continue;

                for (int j = i + 1; j <= 5; j++)
                {
                    decimal from2 = Convert.ToDecimal(view.GetRowCellValue(rowHandle, $"Level{j}QtyFrom"));
                    decimal to2 = Convert.ToDecimal(view.GetRowCellValue(rowHandle, $"Level{j}QtyTo"));

                    if (from2 == 0 && to2 == 0)
                        continue;

                    bool overlapped = from1 <= to2 && from2 <= to1;

                    if (overlapped)
                    {
                        error = $"Level {i} bị chồng lấp với Level {j}";
                        return false;
                    }
                }

                // Kiểm tra from > to
                if (to1 > 0 && from1 > to1)
                {
                    error = $"Level {i}: From phải <= To";
                    return false;
                }

                // Kiểm tra âm
                if (from1 < 0 || to1 < 0)
                {
                    error = $"Level {i}: không được nhập số âm";
                    return false;
                }
            }

            return true;
        }

        private bool ValidData()
        {
            BandedGridView view = (BandedGridView)grdControlMain.MainView;

            for (int row = 0; row < view.RowCount; row++)
            {
                if (!CheckOverlapInRow(view, row, out string err))
                {
                    string groupName = view.GetRowCellValue(row, "CustomerGroupName")?.ToString();
                    var error = $"Nhóm '{groupName}': {err}";
                    Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, error);

                    return false;
                }
            }

            return true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!btnUpdate.Enabled)
                return;
            if (!ValidData())
                return;

            if (Library.AppCore.LoadControls.MessageBoxObject.MessagesQuestion(this, "Bạn muốn lưu cấu hình giá?", 1) == DialogResult.No)
            {
                return;
            }

            string jsonData = BuildJsonFromGrid();
            objResultMessage = new ClinicManagement.DA.MD.DA_CustomerGroup().UpdatePriceLevel(Globals.Default.objLoginUser.UserID, jsonData);
            if (objResultMessage.IsError)
            {
                Library.AppCore.CustomControls.Message.frmWarningMessage.Show(this, objResultMessage.Message, objResultMessage.MessageDetail);
                return;
            }
            Library.AppCore.LoadControls.MessageBoxObject.MessagesInfo(this, "Lưu cấu hình thành công!");
            if (chkIsCloseForm.Checked)
                this.DialogResult = DialogResult.OK;
        }

        private void frmPriceLevel_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            else if (e.Control && e.KeyCode == Keys.S)
                btnUpdate_Click(null, null);
        }

        private void textCategoryID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar > 127)
                e.Handled = true;
        }

        
    }
}
