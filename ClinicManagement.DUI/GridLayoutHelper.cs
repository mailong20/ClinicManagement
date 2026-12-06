using System.IO;
using DevExpress.XtraGrid.Views.Grid;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ClinicManagement.DUI
{
    public static class GridLayoutHelper
    {
        private static string BaseFolder
            => Path.Combine(Application.StartupPath, "LAYOUTS");

        private static string GetLayoutPath(XtraForm form)
        {
            if (!Directory.Exists(BaseFolder))
                Directory.CreateDirectory(BaseFolder);

            return Path.Combine(BaseFolder, $"{Globals.Default.objLoginUser.UserID}_{form.Tag.ToString()}.xml");
        }

        // ===============================
        // LOAD
        // ===============================
        public static void Load(XtraForm form, GridView gridView)
        {
            if (gridView == null || form.Tag == null || string.IsNullOrEmpty(form.Tag.ToString()))
                return;

            string path = GetLayoutPath(form);

            if (File.Exists(path))
            {
                gridView.RestoreLayoutFromXml(path);
            }
        }

        // ===============================
        // SAVE
        // ===============================
        public static void Save(XtraForm form, GridView gridView)
        {
            if (gridView == null || string.IsNullOrEmpty(form.Tag.ToString()))
                return;

            string path = GetLayoutPath(form);
            gridView.SaveLayoutToXml(path);
        }

        // ===============================
        // RESET
        // ===============================
        public static void Reset(XtraForm form)
        {
            string path = GetLayoutPath(form);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
