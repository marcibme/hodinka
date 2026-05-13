using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Hódinka
{
    public class Gomb : INotifyPropertyChanged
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
            set { _nev = value; }
        }

        
        private int _fold;
        public int Fold
        {
            get { return _fold; }
            set { _fold = value; }
        }

        private int _nepesseg;
        public int Nepesseg
        {
            get { return _nepesseg; }
            set { _nepesseg = value; }
        }

        private int _foglalkoztatottsag;
        public int Foglalkoztatottsag
        {
            get { return _foglalkoztatottsag; }
            set { _foglalkoztatottsag = value; }
        }

        private int _penz;
        public int Penz
        {
            get { return _penz; }
            set { _penz = value; }
        }


        private int _etel;
        public int Etel
        {
            get { return _etel; }
            set { _etel = value; }
        }


        private int _runa;
        public int Runa
        {
            get { return _runa; }
            set { _runa = value; }
        }

        private int _moral;
        public int Moral
        {
            get { return _moral; }
            set { _moral = value; }
        }



        private int _katmoral;
        public int Katmoral
        {
            get { return _katmoral; }
            set { _katmoral = value; }
        }

        private string _szovetseg;
        public string Szovetseg
        {
            get { return _szovetseg; }
            set { _szovetseg = value; NotifyPropertyChanged(); }
        }




        private int _katona;
        public int Katona
        {
            get { return _katona; }
            set { _katona = value; }
        }

        

        private int _vedo;
        public int Vedo
        {
            get { return _vedo; }
            set { _vedo = value; }
        }
        
        

        private int _tamado;
        public int Tamado
        {
            get { return _tamado; }
            set { _tamado = value; }
        }



        

        private int _ijasz;
        public int Ijasz
        {
            get { return _ijasz; }
            set { _ijasz = value; }
        }



        

        private int _lovas;
        public int Lovas
        {
            get { return _lovas; }
            set { _lovas = value; }
        }



        

        private int _elit;
        public int Elit
        {
            get { return _elit; }
            set { _elit = value; }
        }


        

        private int _varazslo;
        public int Varazslo
        {
            get { return _varazslo; }
            set { _varazslo = value; }
        }


       

        private int _tolvaj;
        public int Tolvaj
        {
            get { return _tolvaj; }
            set { _tolvaj = value; }
        }

        

        private string _faj;
        public string Faj
        {
            get { return _faj; }
            set { _faj = value; NotifyPropertyChanged(); }
        }

        

        private int _hirnev;
        public int Hirnev
        {
            get { return _hirnev; }
            set { _hirnev = value; }
        }

        private int _ertek;

        public int Ertek
        {
            get { return _ertek; }
            set { _ertek = value; }
        }

        private int _helyezes;
        public int Helyezes
        {
            get { return _helyezes; }
            set { _helyezes = value; }
        }

        private int _szint;
        public int Szint
        {
            get { return _szint; }
            set { _szint = value; }
        }

        private string _csoport;
        public string Csoport
        {
            get { return _csoport; }
            set { _csoport = value; NotifyPropertyChanged(); NotifyPropertyChanged("NevCsop"); }
        }

        private DateTime _date;

        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        private string _szemelyiseg;
        public string Szemelyiseg
        {
            get { return _szemelyiseg; }
            set { _szemelyiseg = value; NotifyPropertyChanged(); }
        }

        public string NevCsop
        {
            get
            {
                return Nev + " (#" + Sorszam + ") " + Csoport;
            }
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
