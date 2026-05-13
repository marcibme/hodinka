using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Hódinka
{
    public class Eplist : INotifyPropertyChanged
    {
        private string _sorszam;
        public string Sorszam
        {
            get { return _sorszam; }
            set { _sorszam = value; }
        }

        private string _nev;
        public string Nev
        {
            get { return _nev; }
            set { _nev = value; NotifyPropertyChanged(); NotifyPropertyChanged("SorszamNev"); }
        }

        public string SorszamNev
        {
            get
            {
                return Nev + " (#" + Sorszam + ")";
            }
        }

        /*******************************************************************************************/
        public int SzabadTerulet { get; set; }
        public int Haz { get; set; }
        public int Barakk { get; set; }
        public int Kovacsmuhely { get; set; }
        public int Tanya { get; set; }
        public int Konyvtar { get; set; }
        public int Raktar { get; set; }
        public int Banyak { get; set; }
        public int Ortorony { get; set; }
        public int Kocsma { get; set; }
        public int Templom { get; set; }
        public int Korhaz { get; set; }
        public int Piac { get; set; }
        public int Bank { get; set; }

        public int Fatelep { get; set; }
        public int Kobanya { get; set; }
        public int Fembanya { get; set; }
        public int Agyagbanya { get; set; }
        public int Dragakobanya { get; set; }

        public int Erdo { get; set; }
        public int Kolelohely { get; set; }
        public int Femlelohely { get; set; }
        public int Agyaglelohely { get; set; }
        public int Dragakolelohely { get; set; }

        /*******************************************************************************************/

        private DateTime _date;
        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        private string _csoport;
        public string Csoport
        {
            get { return _csoport; }
            set { _csoport = value; NotifyPropertyChanged();  }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
