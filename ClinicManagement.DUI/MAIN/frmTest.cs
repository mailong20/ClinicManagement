using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Services;

namespace ClinicManagement.DUI.MAIN
{
    public partial class frmTest : DevExpress.XtraEditors.XtraForm
    {
        public frmTest()
        {
            InitializeComponent();
            IHeaderCaptionService service =
                schedulerControl1.GetService(typeof(IHeaderCaptionService))
                as IHeaderCaptionService;

            if (service != null)
            {
                schedulerControl1.RemoveService(typeof(IHeaderCaptionService));

                schedulerControl1.AddService(
                    typeof(IHeaderCaptionService),
                    new CustomHeaderCaptionService(service)
                );
            }

            schedulerControl1.ActiveViewType = SchedulerViewType.FullWeek;

            // Hiển thị từ thứ Hai
            schedulerControl1.OptionsView.FirstDayOfWeek = FirstDayOfWeek.Monday;
        }

        private void schedulerControl1_CustomDrawDayHeader(object sender, CustomDrawObjectEventArgs e)
        {

        }

        private void frmTest_Load(object sender, EventArgs e)
        {
            
        }
    }
}
