using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;


namespace Hódinka
{
    public class Pont
    {
        private int _regiHely;
        public int RegiHely
        {
            get { return _regiHely; }
            set { _regiHely = value; }
        }

        private int _hely;
        public int Hely
        {
            get { return _hely; }
            set { _hely = value; }
        }

        public int HelyValtozas
        {
            get
            {
                return Hely - RegiHely;
            }
        }

        //public Brush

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

        private int _regiErtek;
        public int RegiErtek
        {
            get { return _regiErtek; }
            set { _regiErtek = value; }
        }

        private int _ertek;
        public int Ertek
        {
            get { return _ertek; }
            set { _ertek = value; }
        }

        public int ErtekValtozas
        {
            get
            {
                return Ertek - RegiErtek;
            }
        }

        private int _regiHirnev;
        public int RegiHirnev
        {
            get { return _regiHirnev; }
            set { _regiHirnev = value; }
        }

        private int _hirnev;
        public int Hirnev
        {
            get { return _hirnev; }
            set { _hirnev = value; }
        }

        

        public int HirnevValtozas
        {
            get
            {
                return Hirnev - RegiHirnev;
            }
        }

        private int _regiTav;
        public int RegiTav
        {
            get { return _regiTav; }
            set { _regiTav = value; }
        }

        private int _tav;
        public int Tav
        {
            get { return _tav; }
            set { _tav = value; }
        }

        public int TavValtozas
        {
            get
            {
                return Tav - RegiTav;
            }
        }

        private string _faj;
        public string Faj
        {
            get { return _faj; }
            set { _faj = value; }
        }
    }

    public class PontLista : INotifyPropertyChanged
    {
        private List<Pont> _pontok;

        public List<Pont> Pontok
        {
            get { return _pontok; }
            set { _pontok = value; }
        }
        
        private string _csoport;
        public string Csoport
        {
            get { return _csoport; }
            set { _csoport = value; }
        }

        private DateTime _date;
        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        private DateTime _regiDate;
        public DateTime RegiDate
        {
            get { return _regiDate; }
            set { _regiDate = value; }
        }

        //infóóó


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
