using DevExpress.LookAndFeel;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Diagnostics;

namespace ClinicManagement.DUI.SYSFORM
{
    public partial class frmConfigDatabase : DevExpress.XtraEditors.XtraForm
    {
        private string strConnect_Default = "Data Source={0};Initial Catalog={1};User ID={2};Password={3};MultipleActiveResultSets=True";

        public frmConfigDatabase()
        {
            InitializeComponent();
        }

        private void GetServerName()
        {
            String strConn = string.Empty;
            if (System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"] != null)
                strConn = System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            strConn = Library.DataAccess.Data.Decrypt(strConn);
            System.Data.SqlClient.SqlConnectionStringBuilder builder = new System.Data.SqlClient.SqlConnectionStringBuilder(strConn);
            textServerName.Text = builder.DataSource; // + " [" + builder.InitialCatalog + "]";
            textDataSource.Text = builder.InitialCatalog;
            textUserName.Text = builder.UserID;
            textPassword.Text = builder.Password;
        }

        private void frmConfigDatabase_Load(object sender, EventArgs e)
        {
            try
            {
                GetServerName();
            }
            catch { }
        }

        private bool ValidData()
        {
            if (string.IsNullOrWhiteSpace(textServerName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập Server Name!");
                textServerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textDataSource.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập Data Source!");
                textDataSource.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textUserName.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập UserName!");
                textUserName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textPassword.Text))
            {
                Library.AppCore.LoadControls.MessageBoxObject.MessagesWarning(this, "Bạn chưa nhập PassWord!");
                textPassword.Focus();
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!btnSave.Enabled)
                return;

            if (!ValidData())
                return;

            string strConnectionString = string.Format(strConnect_Default,
                textServerName.Text.Trim(),
                textDataSource.Text.Trim(),
                textUserName.Text.Trim(),
                textPassword.Text.Trim());

            try
            {
                using (var connection = new SqlConnection(strConnectionString))
                {
                    //Console.WriteLine("Executing: {0}", query);
                    //var command = new SqlCommand(query, connection);
                    connection.Open();
                    //Console.WriteLine("SQL Connection successful.");
                    //command.ExecuteScalar();
                    //Console.WriteLine("SQL Query execution successful.");
                }
                labelStatus.Text = "Connections to success";
                labelStatus.Appearance.ForeColor = System.Drawing.Color.Green;

                string strConn_Encrypt = Library.DataAccess.Data.Encrypt(strConnectionString);

                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                config.ConnectionStrings.ConnectionStrings["ConnectionString"].ConnectionString = strConn_Encrypt;
                config.ConnectionStrings.ConnectionStrings["ConnectionString"].ProviderName = "System.Data.SqlClient";
                config.Save(ConfigurationSaveMode.Modified);

                //Configuration myConfiguration = System.Configuration.ConfigurationManager.OpenExeConfiguration(Application.StartupPath + "\\ClinicManagement.DUI.exe.config");
                //myConfiguration.ConnectionStrings.ConnectionStrings["ConnectionString"].ConnectionString = strConn_Encrypt;
                //myConfiguration.Save();
                //this.DialogResult = DialogResult.OK;
                labelStatus.Text = "The program will restart after 5 seconds";
                System.Threading.Thread.Sleep((int)System.TimeSpan.FromSeconds(2).TotalMilliseconds);

                try
                {
                    //run the program again and close this one
                    Process.Start(Application.StartupPath + "\\ClinicManagement.DUI.exe");
                    //or you can use Application.ExecutablePath

                    //close this one
                    Process.GetCurrentProcess().Kill();
                }
                catch
                { }

            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                labelStatus.Appearance.ForeColor = System.Drawing.Color.Red;
                labelStatus.Text = "Failed to connect to server";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            if (!ValidData())
                return;

            string strConnectionString = string.Format(strConnect_Default, 
                textServerName.Text.Trim(),
                textDataSource.Text.Trim(),
                textUserName.Text.Trim(),
                textPassword.Text.Trim());

            try
            {
                using (var connection = new SqlConnection(strConnectionString))
                {
                    //var query = "select 1";
                    //Console.WriteLine("Executing: {0}", query);
                    //var command = new SqlCommand(query, connection);
                    connection.Open();
                    //Console.WriteLine("SQL Connection successful.");
                    //command.ExecuteScalar();
                    //Console.WriteLine("SQL Query execution successful.");
                }
                labelStatus.Text = "Connections to success";
                labelStatus.Appearance.ForeColor = System.Drawing.Color.Green;
            }
            catch
            {
                labelStatus.Appearance.ForeColor = System.Drawing.Color.Red;
                labelStatus.Text = "Failed to connect to server";
            }

        }

        private void textUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textUserName.Text))
            {
                textPassword.Focus();
                textPassword.SelectAll();
            }
        }

        private void textPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textUserName.Text))
            {
                btnTestConnection_Click(null, null);
            }
        }

        private void textServerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textServerName.Text))
            {
                textDataSource.Focus();
                textDataSource.SelectAll();
            }
        }

        private void textDataSource_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textDataSource.Text))
            {
                textUserName.Focus();
                textUserName.SelectAll();
            }
        }
    }
}
