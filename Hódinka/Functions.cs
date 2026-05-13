using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hódinka
{
    public class Functions
    {
        public static void SimplifySettings()
        {
            SimplifyHideEplistColumns();
            SimplifyHideGombColumns();
        }

        private static void SimplifyHideGombColumns()
        {
            if (Properties.Settings.Default.HideGombColumns.Contains(";;"))
            {
                Properties.Settings.Default.HideGombColumns = Properties.Settings.Default.HideGombColumns.Replace(";;", ";");
                Properties.Settings.Default.Save();
                SimplifyHideGombColumns();
            }

            if(Properties.Settings.Default.HideGombColumns.EndsWith(";"))
            {
                Properties.Settings.Default.HideGombColumns=Properties.Settings.Default.HideGombColumns.Remove(Properties.Settings.Default.HideGombColumns.Length - 1, 1);
                Properties.Settings.Default.Save();
            }
        }

        private static void SimplifyHideEplistColumns()
        {
            if(Properties.Settings.Default.HideEplistColumns.Contains(";;"))
            {
                Properties.Settings.Default.HideEplistColumns = Properties.Settings.Default.HideEplistColumns.Replace(";;", ";");
                Properties.Settings.Default.Save();
                SimplifyHideEplistColumns();
            }

            if (Properties.Settings.Default.HideEplistColumns.EndsWith(";"))
            {
                Properties.Settings.Default.HideEplistColumns = Properties.Settings.Default.HideEplistColumns.Remove(Properties.Settings.Default.HideEplistColumns.Length - 1, 1);
                Properties.Settings.Default.Save();
            }
        }
    }
}
