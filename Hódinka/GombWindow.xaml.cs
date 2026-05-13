using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Interaction logic for GombWindow.xaml
    /// </summary>
    public partial class GombWindow : Window
    {
        private MainWindow _main;
        private Gomb gomb;
        private Eplist eplist;
        public GombWindow(Gomb g, Eplist e, MainWindow main)
        {
            InitializeComponent();
            _main = main;
            gomb = g;
            eplist = e;
            gridGomb.DataContext = gomb;
            gridEplist.DataContext = eplist;
        }

        private void txtNev_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Clipboard.SetText(gomb.Sorszam);
            txtStatus.Text = "Sorszám vágólapra másolva: " + gomb.Sorszam;
        }

        private void MenuItemTamado_Click(object sender, RoutedEventArgs e)
        {
            _main.txtTamadoSorszam.Text = gomb.Sorszam;
            _main.RefreshTamado();
            txtStatus.Text = "A " + gomb.Sorszam +" sorszámú ország beállítva támadónak";

        }

        private void MenuItemVedo_Click(object sender, RoutedEventArgs e)
        {
            _main.txtVedoSorszam.Text = gomb.Sorszam;
            _main.RefreshVedo();
            txtStatus.Text = "A " + gomb.Sorszam + " sorszámú ország beállítva védőnek";
        }
    }
}
