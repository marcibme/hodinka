using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Hódinka
{
    /// <summary>
    /// Interaction logic for ColumnSettingWindow.xaml
    /// </summary>
    public partial class ColumnSettingWindow : Window
    {


        private string _type;
        public string Type
        {
            get { return _type; }
            set { _type = value; }
        }

        List<string> columns = new List<string>();


        public ColumnSettingWindow(string gridType)
        {
            // TODO: Complete member initialization
            //this.mainWindow = mainWindow;
            InitializeComponent();

            Type = gridType;

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            switch (Type)
            {
                case "Gomb":
                    columns = Properties.Settings.Default.HideGombColumns.Split(';').ToList();
                    refreshList();
                    break;
                case "Eplist":
                    columns = Properties.Settings.Default.HideEplistColumns.Split(';').ToList();
                    refreshList();
                    break;
            }
        }

        private void refreshList()
        {
            lstColumns.ItemsSource = null;
            lstColumns.ItemsSource = columns;
        }

        private void lstColumns_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            string ColumnToremove = lstColumns.SelectedItem.ToString();
            string sourceString = "";
            int index = -1;
            switch (Type)
            {
                case "Gomb":
                    sourceString = Properties.Settings.Default.HideGombColumns;
                    index = sourceString.IndexOf(ColumnToremove);
                    Properties.Settings.Default.HideGombColumns = (index < 0) ? sourceString : sourceString.Remove(index, ColumnToremove.Length);
                    break;
                case "Eplist":
                    sourceString = Properties.Settings.Default.HideEplistColumns;
                    index = sourceString.IndexOf(ColumnToremove);
                    Properties.Settings.Default.HideEplistColumns = (index < 0) ? sourceString : sourceString.Remove(index, ColumnToremove.Length);
                    break;
            }

            Properties.Settings.Default.Save();


            Functions.SimplifySettings();

            this.Close();

        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
