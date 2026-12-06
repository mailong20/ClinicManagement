using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;

namespace ClinicManagement.DUI.PAGE
{
    public partial class ctrlUpdateSalesOrderFromExcelFile : UserControl
    {
        public bool bolIsLoad = false;
        public ctrlUpdateSalesOrderFromExcelFile()
        {
            InitializeComponent();
        }

        List<BO.SM.SaleOrder> saleOrders = new List<BO.SM.SaleOrder>();
        List<BO.SM.SaleOrderDetail> saleOrderDetails = new List<BO.SM.SaleOrderDetail>();
        Library.WebCore.ResultMessage objResultMessage = null;

        private void InitControl()
        {
            Library.AppCore.CustomControls.GridControl.FormatGridcontrol.CurrentInstance.SetClipboard(grdViewData);
            if (!bolIsLoad)
                return;
        }


        private bool ValidData()
        {
            if (string.IsNullOrEmpty(textFilePath.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa chọn file excel!");
                btnChooseFile.Focus();
                return false;
            }

            if (saleOrders.Count < 1)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Danh sách đơn hàng trống!");
                btnChooseFile.Focus();
                return false;
            }


            return true;
        }
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidData())
                return;

            foreach (BO.SM.SaleOrder saleOrder in saleOrders)
            {
                if (string.IsNullOrEmpty(saleOrder.Description))
                {
                    saleOrder.UpdatedUser = Globals.Default.objLoginUser.UserID;
                    objResultMessage = new ClinicManagement.DA.SM.DA_SalesOrder().UpdateStatusSales(saleOrder);
                    if (objResultMessage.IsError)
                    {
                        saleOrder.Description = (string.IsNullOrEmpty(objResultMessage.Message) ? objResultMessage.MessageDetail : objResultMessage.Message);
                    }
                    else
                        saleOrder.Description = "Cập nhật thành công";
                }
            }

            var rls = from itm in saleOrders
                      join detail in saleOrderDetails on itm.SaleOrderID equals detail.SaleOrderID
                      select new
                      {
                          SaleOrderID = itm.SaleOrderID,
                          SaleOrderDate = itm.SaleOrderDate,
                          CustomerName = itm.CustomerName,
                          CustomerPhone = itm.CustomerPhone,
                          MobileNetwork = itm.MobileNetwork,
                          CustomerAddress = itm.CustomerAddress,
                          SalesStatusName = itm.SalesStatusName,
                          ProductName = detail.ProductName,
                          Quantity = detail.Quantity,
                          SalePrice = detail.SalePrice,
                          Description = itm.Description
                      };


            grdControlMain.DataSource = rls.ToList();
            grdControlMain.RefreshDataSource();
        }

        private void ctrlUpdateSalesOrderFromExcelFile_Load(object sender, EventArgs e)
        {
            InitControl();
        }

        private void BtnChooseFile_Click(object sender, EventArgs e)
        {
            if (!btnChooseFile.Enabled)
                return;
            OpenFileDialog openFile = new System.Windows.Forms.OpenFileDialog();
            openFile.Title = "Chọn file excel";
            openFile.Filter = "Excel Files (*.xlsx, *.xls)|*.xlsx;*.xls";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                textFilePath.Text = openFile.FileName;
                ReadExcelFile();
            }
        }

        private void ReadExcelFile()
        {
            try
            {
                //Create COM Objects. Create a COM object for everything that is referenced
                Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel.Workbook xlWorkbook = xlApp.Workbooks.Open(textFilePath.Text);
                Microsoft.Office.Interop.Excel._Worksheet xlWorksheet = xlWorkbook.Sheets[1];
                Microsoft.Office.Interop.Excel.Range xlRange = xlWorksheet.UsedRange;

                int rowCount = xlRange.Rows.Count;
                int colCount = xlRange.Columns.Count;

                //iterate over the rows and columns and print to the console as it appears in the file
                //excel is not zero based!!
                saleOrders.Clear();
                saleOrderDetails.Clear();

                BO.SM.SaleOrder saleOrder = null;
                BO.SM.SaleOrderDetail saleOrderDetail = null;
                for (int i = 2; i <= rowCount; i++)
                {
                    if (xlRange.Cells[i, 1] != null && xlRange.Cells[i, 1].Value2 != null)
                    {
                        saleOrder = new BO.SM.SaleOrder()
                        {
                            SaleOrderID = xlRange.Cells[i, 2].Value2.ToString(),
                            SaleOrderDate = Convert.ToDateTime(xlRange.Cells[i, 3].Value.ToString()),
                            CustomerName = xlRange.Cells[i, 5].Value2.ToString(),
                            CustomerPhone = xlRange.Cells[i, 6].Value2.ToString(),
                            MobileNetwork = xlRange.Cells[i, 7].Value2.ToString(),
                            CustomerAddress = xlRange.Cells[i, 8].Value2.ToString(),
                            SalesStatusName = xlRange.Cells[i, 17].Value2.ToString()
                        };
                        saleOrderDetail = new BO.SM.SaleOrderDetail()
                        {
                            SaleOrderID = xlRange.Cells[i, 2].Value2.ToString(),
                            ProductName = xlRange.Cells[i, 11].Value2.ToString(),
                            Quantity = Convert.ToDecimal(xlRange.Cells[i, 13].Value2),
                            SalePrice = Convert.ToDecimal(xlRange.Cells[i, 14].Value2),
                        };

                        if (string.IsNullOrEmpty(saleOrder.SalesStatusName))
                        {
                            saleOrder.Description = "Trạng thái Sales trống";
                        }
                        else if (Globals.BoDauTiengViet(saleOrder.SalesStatusName) != "khong bat may"
                            && Globals.BoDauTiengViet(saleOrder.SalesStatusName) != "nhan hang"
                            && Globals.BoDauTiengViet(saleOrder.SalesStatusName) != "huy"
                            && Globals.BoDauTiengViet(saleOrder.SalesStatusName) != "khach huy")
                        {
                            saleOrder.Description = "Trạng thái Sales không hợp lệ";
                        }

                        if (Globals.BoDauTiengViet(saleOrder.SalesStatusName) == "khong bat may")
                            saleOrder.SalesStatusID = 1;
                        else if (Globals.BoDauTiengViet(saleOrder.SalesStatusName) == "nhan hang")
                            saleOrder.SalesStatusID = 2;
                        else if (Globals.BoDauTiengViet(saleOrder.SalesStatusName) == "khach huy" || Globals.BoDauTiengViet(saleOrder.SalesStatusName) == "huy")
                            saleOrder.SalesStatusID = 3;

                        saleOrder.SaleOrderDetailList = new List<BO.SM.SaleOrderDetail>();
                        saleOrder.SaleOrderDetailList.Add(saleOrderDetail);
                        saleOrders.Add(saleOrder);
                        saleOrderDetails.Add(saleOrderDetail);
                    }
                }

                var rls = from itm in saleOrders
                          join detail in saleOrderDetails on itm.SaleOrderID equals detail.SaleOrderID
                          select new
                          {
                              SaleOrderID = itm.SaleOrderID,
                              SaleOrderDate = itm.SaleOrderDate,
                              CustomerName = itm.CustomerName,
                              CustomerPhone = itm.CustomerPhone,
                              MobileNetwork = itm.MobileNetwork,
                              CustomerAddress = itm.CustomerAddress,
                              SalesStatusName = itm.SalesStatusName,
                              ProductName = detail.ProductName,
                              Quantity = detail.Quantity,
                              SalePrice = detail.SalePrice,
                              Description = itm.Description
                          };


                grdControlMain.DataSource = rls.ToList();
                grdControlMain.RefreshDataSource();

                //cleanup
                GC.Collect();
                GC.WaitForPendingFinalizers();

                //rule of thumb for releasing com objects:
                //  never use two dots, all COM objects must be referenced and released individually
                //  ex: [somthing].[something].[something] is bad

                //release com objects to fully kill excel process from running in the background
                Marshal.ReleaseComObject(xlRange);
                Marshal.ReleaseComObject(xlWorksheet);

                //close and release
                xlWorkbook.Close();
                Marshal.ReleaseComObject(xlWorkbook);

                //quit and release
                xlApp.Quit();
                Marshal.ReleaseComObject(xlApp);
            }
            catch (Exception ex)
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesError(this, "File excel không đúng!\nLỗi: " + ex.Message);
            }
        }
    }
}
