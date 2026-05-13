using Microsoft.Live;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Xml;
using System.Xml.Linq;

namespace Hódinka
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private List<Gomb> _lstGomb;
        public List<Gomb> LstGomb
        {

            get { return _lstGomb; }
            set { _lstGomb = value; }
        }

        private List<Eplist> _lstEplist;
        public List<Eplist> LstEplist
        {
            get { return _lstEplist; }
            set { _lstEplist = value; }
        }

        private PontLista _pontok;
        public PontLista Pontok
        {
            get { return _pontok; }
            set { _pontok = value; }
        }

        private PontLista _ujPontok;
        public PontLista UjPontok
        {
            get { return _ujPontok; }
            set { _ujPontok = value; }
        }


        private string SelectedCsop;


        private ColumnSettingWindow _colWin;
        public ColumnSettingWindow ColWin
        {
            get { return _colWin; }
            set { _colWin = value; }
        }

        public MainWindow()
        {
            InitializeComponent();

            LstEplist = new List<Eplist>();
            LstGomb = new List<Gomb>();
            CreateXmls();
            //LoadAllListBySelectedCsop();
            //refreshGomb();
            //refresEplist();
        }

        


     
        private void CreateXmls()
        {
            if (!File.Exists(Path.Combine(Environment.CurrentDirectory, "GombLista.xml")))
            {
                using (StreamWriter sw = File.CreateText(Path.Combine(Environment.CurrentDirectory, "GombLista.xml")))
                {
                    if (sw != null)
                    {
                        string content = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine + "<ArrayOfGomb>" + Environment.NewLine + "</ArrayOfGomb>";
                        sw.Write(content);
                        sw.Close();
                    }
                }
            }

            if (!File.Exists(Path.Combine(Environment.CurrentDirectory, "EplistLista.xml")))
            {
                using (StreamWriter sw = File.CreateText(Path.Combine(Environment.CurrentDirectory, "EplistLista.xml")))
                {
                    if (sw != null)
                    {
                        string content = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine + "<ArrayOfEplist>" + Environment.NewLine + "</ArrayOfEplist>";
                        sw.Write(content);
                        sw.Close();
                    }
                }
            }

            if (!File.Exists(Path.Combine(Environment.CurrentDirectory, "PontLista.xml")))
            {
                using (StreamWriter sw = File.CreateText(Path.Combine(Environment.CurrentDirectory, "PontLista.xml")))
                {
                    if (sw != null)
                    {
                        string content = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine + "<ArrayOfPontList>" + Environment.NewLine + "</ArrayOfPontList>";
                        sw.Write(content);
                        sw.Close();
                    }
                }
            }
        }

        private Gomb FindLatestGombBySorszam(string sorszam)
        {
            XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "GombLista.xml"));
            var gombok = xDoc.Element("ArrayOfGomb").Elements();
            List<Gomb> lstGomb = new List<Gomb>();
            Gomb g = null;

            foreach (XElement gomb in gombok)
            {
                try
                {
                    Gomb newGomb = GombFromElement(gomb);
                    lstGomb.Add(newGomb);
                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }

            try
            {
                g = lstGomb.Where(x => x.Sorszam == sorszam).OrderByDescending(x => x.Date).First();

            }
            catch (Exception)
            {

            }

            return g;
        }

        private Eplist FindLatestEplistBySorszam(string sorszam)
        {
            XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "EplistLista.xml"));
            var eplistek = xDoc.Element("ArrayOfEplist").Elements();
            List<Eplist> lstEplistek = new List<Eplist>();
            Eplist eplist = null;

            foreach (XElement ep in eplistek)
            {
                try
                {
                    Eplist newEplist = EplistFromElement(ep);
                    lstEplistek.Add(newEplist);
                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }

            try
            {
                eplist = lstEplistek.Where(x => x.Sorszam == sorszam).OrderByDescending(x => x.Date).First();

            }
            catch (Exception)
            {

            }

            return eplist;
        }

        private void LoadGombokFromFile()
        {
            XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "GombLista.xml"));
            var gombok = xDoc.Element("ArrayOfGomb").Elements();
            LstGomb.Clear();

            foreach (XElement gomb in gombok)
            {
                try
                {
                    Gomb newGomb = GombFromElement(gomb);


                    LstGomb.Add(newGomb);
                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }

            LstGomb = LstGomb.OrderByDescending(x => x.Date).ToList();
        }

        private static Gomb GombFromElement(XElement gomb)
        {
            Gomb newGomb = new Gomb();
            newGomb.Nev = gomb.Element("Nev").Value;
            newGomb.Sorszam = gomb.Element("Sorszam").Value;
            try
            {
                newGomb.Csoport = gomb.Element("Csoport").Value;
            }
            catch { }
            newGomb.Fold = Convert.ToInt32(gomb.Element("Fold").Value);
            newGomb.Nepesseg = Convert.ToInt32(gomb.Element("Nepesseg").Value);
            newGomb.Foglalkoztatottsag = Convert.ToInt32(gomb.Element("Foglalkoztatottsag").Value);
            newGomb.Penz = Convert.ToInt32(gomb.Element("Penz").Value);
            newGomb.Etel = Convert.ToInt32(gomb.Element("Etel").Value);
            newGomb.Runa = Convert.ToInt32(gomb.Element("Runa").Value);
            newGomb.Moral = Convert.ToInt32(gomb.Element("Moral").Value);
            newGomb.Katmoral = Convert.ToInt32(gomb.Element("Katmoral").Value);
            newGomb.Szovetseg = gomb.Element("Szovetseg").Value;
            newGomb.Szemelyiseg = gomb.Element("Szemelyiseg").Value;
            newGomb.Ertek = Convert.ToInt32(gomb.Element("Ertek").Value);
            newGomb.Katona = Convert.ToInt32(gomb.Element("Katona").Value);
            newGomb.Vedo = Convert.ToInt32(gomb.Element("Vedo").Value);
            newGomb.Tamado = Convert.ToInt32(gomb.Element("Tamado").Value);
            newGomb.Ijasz = Convert.ToInt32(gomb.Element("Ijasz").Value);
            newGomb.Lovas = Convert.ToInt32(gomb.Element("Lovas").Value);
            newGomb.Elit = Convert.ToInt32(gomb.Element("Elit").Value);
            newGomb.Varazslo = Convert.ToInt32(gomb.Element("Varazslo").Value);
            newGomb.Tolvaj = Convert.ToInt32(gomb.Element("Tolvaj").Value);
            newGomb.Faj = gomb.Element("Faj").Value;
            newGomb.Hirnev = Convert.ToInt32(gomb.Element("Hirnev").Value);
            newGomb.Helyezes = Convert.ToInt32(gomb.Element("Helyezes").Value);
            newGomb.Date = Convert.ToDateTime(gomb.Element("Date").Value);

            return newGomb;
        }

        private void refreshGomb()
        {
            drgGombok.ItemsSource = null;
            drgGombok.ItemsSource = LstGomb;

        }

        private void refreshEplist()
        {
            drgEplist.ItemsSource = null;
            drgEplist.ItemsSource = LstEplist;
        }

        private void refreshPontLista()
        {
            drgPontList.ItemsSource = null;
            drgPontList.ItemsSource = UjPontok.Pontok;
            //drgPontList_DisplayValtozas();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddTextFromClipboard();
        }

        private void AddTextFromClipboard()
        {
            if (cmbCsoport.SelectedIndex == -1)
            {
                MessageBox.Show("Válassz csoportot!");
                return;
            }

            Properties.Settings.Default.DefaultCsopId = cmbCsoport.Text;
            Properties.Settings.Default.Save();

            var szintCsop = cmbCsoport.Text.Split('/');

            string clipText = "";
            List<string> ClipboardList = new List<string>();
            if (Clipboard.ContainsText())
            {
                clipText = Clipboard.GetData(DataFormats.Text) as string;
                ClipboardList = clipText.Split(new string[] { "\r\n\r\n\r\n" }, StringSplitOptions.None).ToList();

                switch (tcType.SelectedIndex)
                {
                    case 0:
                        ClipboardList = clipText.Split(new string[] { "\r\n\r\n\r\n" }, StringSplitOptions.None).ToList();

                        break;
                    case 1:
                        ClipboardList = clipText.Split(new string[] { "\r\n\r\n\r\n" }, StringSplitOptions.None).ToList();

                        break;

                    case 2:

                        break;
                }


                foreach (string dataString in ClipboardList)
                {
                    switch (tcType.SelectedIndex)
                    {
                        case 0:
                            Gomb g = ParseGomb(dataString);
                            if (g != null)
                            {
                                SaveGombToXml(g, szintCsop);
                                LoadGombokByCsop(cmbCsoport.Text);
                            }
                            break;
                        case 1:
                            Eplist ep = ParseEplist(dataString);
                            if (ep != null)
                            {
                                SaveEpListToXml(ep, szintCsop);
                                LoadEplistByCsop(cmbCsoport.Text);
                            }
                            break;
                        case 2:
                            ParsePontlist(dataString);

                            SavePontListaToXml(UjPontok, cmbCsoport.Text);
                            //MessageBox.Show("Kész az új pontlista ésakkor?");
                            break;
                    }
                }
            }

            txtStatusInfo.Text = "Hozzáadva: " + ClipboardList.Count + " ország";
        }

        private void ParsePontlist(string dataString)
        {
            UjPontok = new PontLista();
            UjPontok.Pontok = new List<Pont>();
            UjPontok.Date = DateTime.Now;
            UjPontok.Csoport = cmbCsoport.Text;

            try
            {
                UjPontok.RegiDate = Pontok.Date;
            }
            catch { }

            try
            {
                List<string> PontTextList = dataString.Split(new string[] { "\r\n" }, StringSplitOptions.None).ToList();

                foreach (string pText in PontTextList)
                {
                    var col = pText.Split(new string[] { "\t" }, StringSplitOptions.None);

                    Pont p = new Pont();
                    p.Hely = Convert.ToInt32(col[0]);
                    p.Nev = col[2].Trim();
                    p.Ertek = Convert.ToInt32(col[3].Replace(".", ""));
                    p.Hirnev = Convert.ToInt32(col[4].Replace(" ", "").Replace(".", ""));

                    try
                    {
                        p.Tav = Convert.ToInt32(col[5]);
                    }
                    catch
                    {
                        p.Tav = 0;
                    }

                    p.Sorszam = col[1].Trim();

                    Pont regiP = null;

                    try
                    {
                        if (Pontok != null)
                        {

                            regiP = Pontok.Pontok.FirstOrDefault(x => x.Sorszam == p.Sorszam);

                            if (regiP != null)
                            {
                                p.RegiHirnev = regiP.Hirnev;
                                p.RegiTav = regiP.Tav;
                                p.RegiHely = regiP.Hely;
                                p.RegiErtek = regiP.Ertek;
                            }
                            else
                            {
                                p.RegiHirnev = p.Hirnev;
                                p.RegiTav = p.Tav;
                                p.RegiHely = p.Hely;
                                p.RegiErtek = p.Ertek;
                            }
                        }
                        else
                        {
                            p.RegiHirnev = p.Hirnev;
                            p.RegiTav = p.Tav;
                            p.RegiHely = p.Hely;
                            p.RegiErtek = p.Ertek;
                        }

                    }
                    catch (Exception)
                    {


                    }



                    try
                    {
                        if (string.IsNullOrWhiteSpace(col[6]))
                        {
                            List<Gomb> gombok = LstGomb.FindAll(x => x.Sorszam == p.Sorszam).ToList();

                            if (gombok != null && gombok.Count > 0)
                            {
                                p.Faj = gombok.OrderByDescending(x => x.Date).First().Faj;
                            }
                        }
                        else
                            p.Faj = col[6].Trim();
                    }
                    catch (Exception ex)
                    {
                        string s = ex.Message;
                    }

                    if (UjPontok.Pontok.Count % 10 == 0)
                    {
                        //MessageBox.Show(UjPontok.Pontok.Count.ToString());
                    }

                    UjPontok.Pontok.Add(p);
                }

                Pontok = UjPontok;
                refreshPontLista();
            }
            catch (Exception ex)
            {
                string s = ex.Message;
            }
        }


        private void LoadEplistFromFile()
        {
            XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "EplistLista.xml"));
            var eplistek = xDoc.Element("ArrayOfEplist").Elements();
            LstEplist.Clear();

            foreach (XElement eplist in eplistek)
            {
                Eplist ep = EplistFromElement(eplist);
                LstEplist.Add(ep);
            }

            LstEplist = LstEplist.OrderByDescending(x => x.Date).ToList();
        }

        private static Eplist EplistFromElement(XElement eplist)
        {
            Eplist ep = new Eplist();
            ep.Nev = eplist.Element("Nev").Value;
            ep.Sorszam = eplist.Element("Sorszam").Value;

            ep.SzabadTerulet = Convert.ToInt32(eplist.Element("SzabadTerulet").Value);
            ep.Haz = Convert.ToInt32(eplist.Element("Haz").Value);
            ep.Barakk = Convert.ToInt32(eplist.Element("Barakk").Value);
            ep.Kovacsmuhely = Convert.ToInt32(eplist.Element("Kovacsmuhely").Value);
            ep.Tanya = Convert.ToInt32(eplist.Element("Tanya").Value);
            ep.Konyvtar = Convert.ToInt32(eplist.Element("Konyvtar").Value);
            ep.Raktar = Convert.ToInt32(eplist.Element("Raktar").Value);
            ep.Banyak = Convert.ToInt32(eplist.Element("Banyak").Value);
            ep.Ortorony = Convert.ToInt32(eplist.Element("Ortorony").Value);
            ep.Kocsma = Convert.ToInt32(eplist.Element("Kocsma").Value);
            ep.Templom = Convert.ToInt32(eplist.Element("Templom").Value);
            ep.Korhaz = Convert.ToInt32(eplist.Element("Korhaz").Value);
            ep.Piac = Convert.ToInt32(eplist.Element("Piac").Value);
            ep.Bank = Convert.ToInt32(eplist.Element("Bank").Value);

            ep.Fatelep = Convert.ToInt32(eplist.Element("Fatelep").Value);
            ep.Kobanya = Convert.ToInt32(eplist.Element("Kobanya").Value);
            ep.Fembanya = Convert.ToInt32(eplist.Element("Fembanya").Value);
            ep.Agyagbanya = Convert.ToInt32(eplist.Element("Agyagbanya").Value);
            ep.Dragakobanya = Convert.ToInt32(eplist.Element("Dragakobanya").Value);

            ep.Erdo = Convert.ToInt32(eplist.Element("Erdo").Value);
            ep.Kolelohely = Convert.ToInt32(eplist.Element("Kolelohely").Value);
            ep.Femlelohely = Convert.ToInt32(eplist.Element("Femlelohely").Value);
            ep.Agyaglelohely = Convert.ToInt32(eplist.Element("Agyaglelohely").Value);
            ep.Dragakolelohely = Convert.ToInt32(eplist.Element("Dragakolelohely").Value);

            try
            {
                ep.Csoport = eplist.Element("Csoport").Value;
            }
            catch { }

            ep.Date = Convert.ToDateTime(eplist.Element("Date").Value);
            return ep;
        }

        private void SaveEpListToXml(Eplist ep, string[] szintCsop)
        {
            try
            {
                XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "EplistLista.xml"));
                XElement newElement = new XElement("Eplist",
                    new XElement("Nev", ep.Nev),
                    new XElement("Sorszam", ep.Sorszam),
                    new XElement("Szint", szintCsop[0]),
                    new XElement("Csoport", szintCsop[0] + "/" + szintCsop[1]),
                    new XElement("SzabadTerulet", ep.SzabadTerulet),
                    new XElement("Haz", ep.Haz),
                    new XElement("Barakk", ep.Barakk),
                    new XElement("Kovacsmuhely", ep.Kovacsmuhely),
                    new XElement("Tanya", ep.Tanya),
                    new XElement("Konyvtar", ep.Konyvtar),
                    new XElement("Raktar", ep.Raktar),
                    new XElement("Banyak", ep.Banyak),
                    new XElement("Ortorony", ep.Ortorony),
                    new XElement("Kocsma", ep.Kocsma),
                    new XElement("Templom", ep.Templom),
                    new XElement("Korhaz", ep.Korhaz),
                    new XElement("Piac", ep.Piac),
                    new XElement("Bank", ep.Bank),

                    new XElement("Fatelep", ep.Fatelep),
                    new XElement("Kobanya", ep.Kobanya),
                    new XElement("Fembanya", ep.Fembanya),
                    new XElement("Agyagbanya", ep.Agyagbanya),
                    new XElement("Dragakobanya", ep.Dragakobanya),

                    new XElement("Erdo", ep.Erdo),
                    new XElement("Kolelohely", ep.Kolelohely),
                    new XElement("Femlelohely", ep.Femlelohely),
                    new XElement("Agyaglelohely", ep.Agyaglelohely),
                    new XElement("Dragakolelohely", ep.Dragakolelohely),

                    new XElement("Date", ep.Date));

                xDoc.Element("ArrayOfEplist").Add(newElement);
                xDoc.Save(Path.Combine(Environment.CurrentDirectory, "EplistLista.xml"));
            }
            catch (Exception ex)
            {
                string s = ex.Message;
            }
        }

        private Eplist ParseEplist(string dataString)
        {
            try
            {
                Eplist ep = new Eplist();

                List<string> lines = dataString.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None).ToList();
                if (string.IsNullOrWhiteSpace(lines[0]))
                    lines.RemoveAt(0);
                List<string> columns;
                string col = "";
                string line = lines[0];

                ep.Nev = line.Substring(0, line.IndexOf('(') - 1);
                ep.Sorszam = line.Substring(line.IndexOf('#') + 1, line.IndexOf(')') - line.IndexOf('#') - 1);

                try
                {
                    ep.Date = Convert.ToDateTime(line.Substring(line.IndexOf('-') + 2, line.Length - line.IndexOf('-') - 2));
                }
                catch
                {
                    ep.Date = DateTime.Now;
                }



                ep.SzabadTerulet = getTheNumberOfString(lines[1]);
                ep.Haz = getTheNumberOfString(lines[2]);
                ep.Barakk = getTheNumberOfString(lines[3]);
                ep.Kovacsmuhely = getTheNumberOfString(lines[4]);
                ep.Tanya = getTheNumberOfString(lines[5]);
                ep.Konyvtar = getTheNumberOfString(lines[6]);
                ep.Raktar = getTheNumberOfString(lines[7]);
                ep.Banyak = getTheNumberOfString(lines[8]);
                ep.Ortorony = getTheNumberOfString(lines[9]);
                ep.Kocsma = getTheNumberOfString(lines[10]);
                ep.Templom = getTheNumberOfString(lines[11]);
                ep.Korhaz = getTheNumberOfString(lines[12]);
                ep.Piac = getTheNumberOfString(lines[13]);
                ep.Bank = getTheNumberOfString(lines[14]);

                ep.Fatelep = getTheNumberOfString(lines[16]);
                ep.Kobanya = getTheNumberOfString(lines[17]);
                ep.Fembanya = getTheNumberOfString(lines[18]);
                ep.Agyagbanya = getTheNumberOfString(lines[19]);
                ep.Dragakobanya = getTheNumberOfString(lines[20]);

                ep.Erdo = getTheNumberOfString(lines[22]);
                ep.Kolelohely = getTheNumberOfString(lines[23]);
                ep.Femlelohely = getTheNumberOfString(lines[24]);
                ep.Agyaglelohely = getTheNumberOfString(lines[25]);
                ep.Dragakolelohely = getTheNumberOfString(lines[26]);

                return ep;

            }
            catch (Exception ex)
            {
                string s = ex.Message;
                return null;
            }
        }

        private Gomb ParseGomb(string clipText)
        {
            try
            {
                Gomb g = new Gomb();
                List<string> lines = clipText.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None).ToList();
                List<string> columns;
                string col = "";
                if(string.IsNullOrWhiteSpace(lines[0]))
                    lines.RemoveAt(0);
                string line = lines[0];
                g.Nev = line.Substring(0, line.LastIndexOf('(') - 1);
                g.Sorszam = line.Substring(line.LastIndexOf('#') + 1, line.LastIndexOf(')') - line.LastIndexOf('#') - 1);

                line = lines[1];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0];
                g.Fold = getTheNumberOfString(col);
                col = columns[1];
                g.Katona = getTheNumberOfString(col);

                line = lines[2];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0];
                g.Nepesseg = getTheNumberOfString(col);
                col = columns[1];
                g.Vedo = getTheNumberOfString(col);

                line = lines[3];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0].Split('%')[0];
                g.Foglalkoztatottsag = getTheNumberOfString(col);
                col = columns[1];
                g.Tamado = getTheNumberOfString(col);

                line = lines[4];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0];
                g.Penz = getTheNumberOfString(col);
                col = columns[1];
                g.Ijasz = getTheNumberOfString(col);

                line = lines[5];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0];
                g.Etel = getTheNumberOfString(col);
                col = columns[1];
                g.Lovas = getTheNumberOfString(col);

                line = lines[6];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0];
                g.Runa = getTheNumberOfString(col);
                col = columns[1];
                g.Elit = getTheNumberOfString(col);

                line = lines[7];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0];
                g.Moral = getTheNumberOfString(col);
                col = columns[1];
                g.Varazslo = getTheNumberOfString(col);

                line = lines[8];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0];
                g.Katmoral = getTheNumberOfString(col);
                col = columns[1];
                g.Tolvaj = getTheNumberOfString(col);

                line = lines[9];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0].Split(new string[] { "\t" }, StringSplitOptions.None).ToList()[1].Trim();
                g.Szovetseg = col;
                col = columns[1].Split(new string[] { "\t" }, StringSplitOptions.None).ToList()[1].Trim();
                g.Faj = col;
                if (g.Faj == "Élohalott")
                    g.Faj = "Élőhalott";

                line = lines[10];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0].Split(new string[] { "\t" }, StringSplitOptions.None).ToList()[1].Trim();
                g.Szemelyiseg = col;
                col = columns[1];
                g.Hirnev = getTheNumberOfString(col);

                line = lines[11];
                columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                col = columns[0];
                g.Ertek = getTheNumberOfString(col);
                col = columns[1];
                col = col.Split('/')[0];
                g.Helyezes = getTheNumberOfString(col);

                g.Csoport = cmbCsoport.Text;

                try
                {
                    g.Szint = Convert.ToInt32(cmbCsoport.Text.Split('/')[0]);
                }
                catch { }

                try
                {
                    line = lines[12];
                    col = line.Trim();

                    try
                    {
                        col = line.Remove(line.IndexOf("\t")).Trim();
                    }
                    catch { };
                    //columns = line.Split(new string[] { "\t\t" }, StringSplitOptions.None).ToList();
                    //col = columns[0].Trim();
                    g.Date = Convert.ToDateTime(col);
                }
                catch
                {
                    g.Date = DateTime.Now;
                }

                return g;
            }
            catch
            {
                return null;
            }
        }

        private int getTheNumberOfString(string col)
        {
            StringBuilder strNum = new StringBuilder();
            foreach (char c in col)
            {
                if (Char.IsNumber(c))
                {
                    strNum.Append(c);
                }
            }

            return Convert.ToInt32(strNum.ToString());
        }


        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private static void SaveGombToXml(Gomb g, string[] szintCsop)
        {
            try
            {

                XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "GombLista.xml"));
                XElement newElement = new XElement("Gomb",
                    new XElement("Nev", g.Nev),
                    new XElement("Sorszam", g.Sorszam),
                    new XElement("Szint", szintCsop[0]),
                    new XElement("Csoport", szintCsop[0] + "/" + szintCsop[1]),
                    new XElement("Fold", g.Fold),
                    new XElement("Nepesseg", g.Nepesseg),
                    new XElement("Foglalkoztatottsag", g.Foglalkoztatottsag),
                    new XElement("Penz", g.Penz),
                    new XElement("Etel", g.Etel),
                    new XElement("Runa", g.Runa),
                    new XElement("Moral", g.Moral),
                    new XElement("Katmoral", g.Katmoral),
                    new XElement("Szovetseg", g.Szovetseg),
                    new XElement("Szemelyiseg", g.Szemelyiseg),
                    new XElement("Ertek", g.Ertek),

                    new XElement("Katona", g.Katona),
                    new XElement("Vedo", g.Vedo),
                    new XElement("Tamado", g.Tamado),
                    new XElement("Ijasz", g.Ijasz),
                    new XElement("Lovas", g.Lovas),
                    new XElement("Elit", g.Elit),
                    new XElement("Varazslo", g.Varazslo),
                    new XElement("Tolvaj", g.Tolvaj),
                    new XElement("Faj", g.Faj),
                    new XElement("Hirnev", g.Hirnev),
                    new XElement("Helyezes", g.Helyezes),

                    new XElement("Date", g.Date));

                xDoc.Element("ArrayOfGomb").Add(newElement);
                xDoc.Save(Path.Combine(Environment.CurrentDirectory, "GombLista.xml"));



                //            XElement customersElement = new XElement("customers",
                //customers.Select(c => new XElement("customer",
                //    new XAttribute("name", c.Name),
                //    new XAttribute("lastSeen", c.LastOrder)
                //    new XElement("address",
                //        new XAttribute("town", c.Town),
                //        new XAttribute("firstline", c.Address1),
                //        // etc
                //));
            }
            catch (Exception ex)
            {
                string s = ex.Message;
            }
        }

        private static void SavePontListaToXml(PontLista plist, string Csop)
        {
            try
            {


                DeletePontlistByCsop(Csop);

                XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "PontLista.xml"));
                XElement newElement = new XElement("PontList",
                     new XAttribute("Csoport", plist.Csoport), new XAttribute("Date", plist.Date), new XAttribute("RegiDate", plist.RegiDate));

                foreach (Pont p in plist.Pontok)
                {
                    XElement newPontElement = new XElement("Pont",
                    new XElement("Hely", p.Hely),
                    new XElement("RegiHely", p.RegiHely),
                    new XElement("Sorszam", p.Sorszam),
                    new XElement("Nev", p.Nev),
                    new XElement("Ertek", p.Ertek),
                    new XElement("RegiErtek", p.RegiErtek),
                    new XElement("Hirnev", p.Hirnev),
                    new XElement("RegiHirnev", p.RegiHirnev),
                    new XElement("Tav", p.Tav),
                    new XElement("RegiTav", p.RegiTav),
                    new XElement("Faj", p.Faj)
                        );

                    newElement.Add(newPontElement);
                }

                xDoc.Element("ArrayOfPontList").Add(newElement);
                xDoc.Save(Path.Combine(Environment.CurrentDirectory, "PontLista.xml"));
            }
            catch (Exception ex)
            {
                string s = ex.Message;
            }
        }

        private static void DeletePontlistByCsop(string Csop)
        {
            try
            {
                XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "PontLista.xml"));
                IEnumerable<XElement> el = xDoc.Element("ArrayOfPontList").Elements();

                XElement pontLista = el.First(x => (string)x.Attribute("Csoport") == Csop);
                pontLista.Remove();
                xDoc.Save(Path.Combine(Environment.CurrentDirectory, "PontLista.xml"));
            }
            catch (Exception ex)
            {
                string s = ex.Message;
            }
        }

        private void drgGombok_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {

            string columsToSkip = Properties.Settings.Default.HideGombColumns;
            var colToSkip = Properties.Settings.Default.HideGombColumns.Split(';');

            if (colToSkip.Contains(e.PropertyName))
                e.Cancel = true;

            e.Column.IsReadOnly = true;

            e.Column.MinWidth = 40;
            //e.PropertyType
            if (e.PropertyType == typeof(int))
            {
                DataGridTextColumn dataGridTextColumn = e.Column as DataGridTextColumn;
                if (dataGridTextColumn != null)
                {
                    dataGridTextColumn.Binding.StringFormat = "{0:N0}";
                    Style alignStyle = new Style(typeof(TextBlock));
                    Setter s = new Setter();
                    s.Property = TextBlock.HorizontalAlignmentProperty;
                    s.Value = HorizontalAlignment.Right;
                    alignStyle.Setters.Add(s);
                    dataGridTextColumn.ElementStyle = alignStyle;
                }
            }

            if (e.PropertyType == typeof(DateTime))
            {
                DataGridTextColumn dataGridTextColumn = e.Column as DataGridTextColumn;
                if (dataGridTextColumn != null)
                {
                    dataGridTextColumn.Binding.StringFormat = "{0:yyyy.MM.dd HH:mm:ss}";
                    Style alignStyle = new Style(typeof(TextBlock));
                    Setter s = new Setter();
                    s.Property = TextBlock.HorizontalAlignmentProperty;
                    s.Value = HorizontalAlignment.Right;
                    alignStyle.Setters.Add(s);
                    dataGridTextColumn.ElementStyle = alignStyle;
                }
            }

        }

        private void drgEplist_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            string columsToSkip = Properties.Settings.Default.HideEplistColumns;

            if (columsToSkip.Contains(e.PropertyName))
                e.Cancel = true;

            e.Column.IsReadOnly = true;

            if (e.PropertyType == typeof(int))
            {
                DataGridTextColumn dataGridTextColumn = e.Column as DataGridTextColumn;
                if (dataGridTextColumn != null)
                {
                    dataGridTextColumn.Binding.StringFormat = "{0:N0}";
                    Style alignStyle = new Style(typeof(TextBlock));
                    Setter s = new Setter();
                    s.Property = TextBlock.HorizontalAlignmentProperty;
                    s.Value = HorizontalAlignment.Right;
                    alignStyle.Setters.Add(s);
                    dataGridTextColumn.ElementStyle = alignStyle;
                }
            }

            if (e.PropertyType == typeof(DateTime))
            {
                DataGridTextColumn dataGridTextColumn = e.Column as DataGridTextColumn;
                if (dataGridTextColumn != null)
                {
                    dataGridTextColumn.Binding.StringFormat = "{0:yyyy.MM.dd HH:mm:ss}";
                    Style alignStyle = new Style(typeof(TextBlock));
                    Setter s = new Setter();
                    s.Property = TextBlock.HorizontalAlignmentProperty;
                    s.Value = HorizontalAlignment.Right;
                    alignStyle.Setters.Add(s);
                    dataGridTextColumn.ElementStyle = alignStyle;
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Functions.SimplifySettings();
            cmbCsoport.Text = Properties.Settings.Default.DefaultCsopId;
            LoadAllListBySelectedCsop(cmbCsoport.Text);

            SelectedCsop = cmbCsoport.Text;
        }


        private void Window_Closing(object sender, CancelEventArgs e)
        {
            try
            {
                //GÖMB
                StringBuilder sb = new StringBuilder();
                foreach (DataGridColumn c in drgGombok.Columns.OrderBy(x => x.DisplayIndex))
                {
                    sb.Append(c.Header);
                    sb.Append(";");
                }
                try
                {
                    sb.Remove(sb.Length - 1, 1);

                }
                catch (Exception)
                {

                }
                Properties.Settings.Default.GombColumnOrder = sb.ToString();

                //ÉPLIST
                sb = new StringBuilder();
                foreach (DataGridColumn c in drgEplist.Columns.OrderBy(x => x.DisplayIndex))
                {
                    sb.Append(c.Header);
                    sb.Append(";");
                }
                try
                {
                    sb.Remove(sb.Length - 1, 1);

                }
                catch (Exception)
                {
                }

                Properties.Settings.Default.EplistColumnOrder = sb.ToString();

                Properties.Settings.Default.Save();

                Functions.SimplifySettings();
            }
            catch { }

        }

        private void drgGombok_AutoGeneratedColumns(object sender, EventArgs e)
        {
            try
            {
                List<string> columnsInOrder = Properties.Settings.Default.GombColumnOrder.Split(';').ToList();

                for (int i = 0; i < columnsInOrder.Count; i++)
                {
                    DataGridColumn c = FindColumnBayHeader(drgGombok.Columns, columnsInOrder[i]);
                    if (c != null)
                        c.DisplayIndex = i;
                }
            }
            catch (Exception ex)
            {
                string s = ex.Message;
            }

        }

        private DataGridColumn FindColumnBayHeader(System.Collections.ObjectModel.ObservableCollection<DataGridColumn> DataGridColumns, string header)
        {
            foreach (DataGridColumn c in DataGridColumns)
            {
                if (c.Header.ToString() == header)
                    return c;
            }

            return null;
        }

        private void drgEplist_AutoGeneratedColumns(object sender, EventArgs e)
        {
            try
            {
                List<string> columnsInOrder = Properties.Settings.Default.EplistColumnOrder.Split(';').ToList();

                for (int i = 0; i < columnsInOrder.Count; i++)
                {
                    DataGridColumn c = FindColumnBayHeader(drgEplist.Columns, columnsInOrder[i]);
                    if (c != null)
                        c.DisplayIndex = i;
                }
            }
            catch (Exception ex)
            {
                string s = ex.Message;
            }
        }

        private void txtTamadoSorszam_LostFocus(object sender, RoutedEventArgs e)
        {
            RefreshTamado();
        }

        public void RefreshTamado()
        {
            try
            {
                Gomb gTamado = null;
                string sorszam = txtTamadoSorszam.Text;
                if (sorszam.Length < 10)
                    gTamado = FindLatestGombBySorszam(sorszam);
                else
                {
                    string clipText = Clipboard.GetData(DataFormats.Text) as string;
                    gTamado = ParseGomb(clipText);
                    txtTamadoSorszam.Text = gTamado.Sorszam;
                }

                cmbTamadoFaj.Text = gTamado.Faj;

                if (gTamado.Szemelyiseg.Contains("Tudós"))
                    chbTamadoTudos.IsChecked = true;

                txtTamadoKatmoral.Text = gTamado.Katmoral.ToString();

                if (gTamado.Szovetseg == "magányos farkas")
                    chbTamadoMf.IsChecked = true;
                else
                    chbTamadoMf.IsChecked = false;

                txtTamadoElit.Text = gTamado.Elit.ToString();
                txtTamadoKatona.Text = gTamado.Katona.ToString();
                txtTamadoTamado.Text = gTamado.Tamado.ToString();
                txtTamadoLovas.Text = gTamado.Lovas.ToString();

                try
                {
                    if (!string.IsNullOrEmpty(gTamado.Csoport))
                        cmbCsoport2.Text = gTamado.Csoport.Split('/')[0];
                }
                catch { }

                CalculateTamado();

            }
            catch (Exception)
            {

            }
        }

        private void txtVedoSorszam_LostFocus(object sender, RoutedEventArgs e)
        {
            RefreshVedo();
        }

        public void RefreshVedo()
        {
            try
            {
                Gomb gVedo = null;
                string sorszam = txtVedoSorszam.Text;
                if (sorszam.Length < 10)
                    gVedo = FindLatestGombBySorszam(sorszam);
                else
                {
                    string clipText = Clipboard.GetData(DataFormats.Text) as string;
                    gVedo = ParseGomb(clipText);
                    txtVedoSorszam.Text = gVedo.Sorszam;
                }

                txtVedoKatona.Text = gVedo.Katona.ToString();
                txtVedoVedo.Text = gVedo.Vedo.ToString();
                txtVedoIjasz.Text = gVedo.Ijasz.ToString();
                txtVedoLovas.Text = gVedo.Lovas.ToString();
                txtVedoElit.Text = gVedo.Elit.ToString();

                cmbVedoFaj.Text = gVedo.Faj;

                if (gVedo.Szemelyiseg.Contains("Tudós"))
                    chbVedoTudos.IsChecked = true;

                txtVedoKatmoral.Text = gVedo.Katmoral.ToString();

                if (gVedo.Szovetseg == "magányos farkas")
                    chbVedoMf.IsChecked = true;
                else
                    chbVedoMf.IsChecked = false;

                txtVedoFold.Text = gVedo.Fold.ToString();

                try
                {
                    if (!string.IsNullOrEmpty(gVedo.Csoport))
                        cmbCsoport2.Text = gVedo.Csoport.Split('/')[0];
                }
                catch { }

                CalculateVedoErtek();
            }
            catch (Exception)
            {

            }
            try
            {
                Eplist epVedo = FindLatestEplistBySorszam(txtVedoSorszam.Text);
                txtVedoTorony.Text = epVedo.Ortorony.ToString();
            }
            catch (Exception)
            {

            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SzamolHadi();
        }

        private void SzamolHadi()
        {
            double tamadoertek = CalculateTamado();
            double vedoertek = CalculateVedoErtek();

            txtEredmeny1.Text = "Támadó érték: " + tamadoertek.ToString();

            txtEredmeny2.Text = "Védő érték: " + vedoertek.ToString();

            if (tamadoertek > vedoertek)
            {
                txtEredmeny1.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF182A22"));
                txtEredmeny2.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF990000"));
            }
            else
            {
                txtEredmeny1.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF990000"));
                txtEredmeny2.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF182A22"));
            }
        }

        private double CalculateVedoErtek()
        {
            int katona = getIntFromText(txtVedoKatona.Text);
            int vedo = getIntFromText(txtVedoVedo.Text);
            int ijasz = getIntFromText(txtVedoIjasz.Text);
            int ijaszSzovetseges = getIntFromText(txtVedoIjaszSzovetseges.Text);
            int lovas = getIntFromText(txtVedoLovas.Text);
            int elit = getIntFromText(txtVedoElit.Text);

            double katmoral = (double)getIntFromText(txtVedoKatmoral.Text) / 100;

            double mf = 1;
            if (chbVedoMf.IsChecked.Value)
            {
                mf = 1.4;
            }
            else
            {
                switch (cmbVedoSzabadsag.SelectedIndex)
                {
                    case 1:
                        mf = 1.1;
                        break;
                    case 2:
                        mf = 1.2;
                        break;
                    case 3:
                        mf = 1.3;
                        break;
                }
            }

            double vedelem = 1;
            if (chbVedoVedelem.IsChecked.Value && cmbVedoFaj.Text != "Élőhalott")
                vedelem = 1.3;

            int szint = 1;
            double halottSzintKatEro = 1;
            double halottSzintFerohely = 1.2;
            try
            {
                szint = Convert.ToInt32(cmbCsoport2.Text.Split('/')[0]);

                switch (szint)
                {
                    case 1: halottSzintKatEro = 1.4;
                        halottSzintFerohely = 1.6;
                        break;
                    case 2: halottSzintKatEro = 1.3;
                        halottSzintFerohely = 1.5;
                        break;
                    case 3: halottSzintKatEro = 1.2;
                        halottSzintFerohely = 1.4;
                        break;
                    case 4: halottSzintKatEro = 1.1;
                        halottSzintFerohely = 1.3;
                        break;
                }
            }
            catch (Exception)
            {
                if (cmbVedoFaj.Text == "Élőhalott")
                {
                    MessageBox.Show("Élőhalottnál számít a szint is.");
                }
            }

            double toronyEro = 1;
            int toronySzam = getIntFromText(txtVedoTorony.Text);
            int fold = getIntFromText(txtVedoFold.Text);

            double toronyszazalek = 0;
            if (toronySzam != 0 && fold != 0)
                toronyszazalek = (double)toronySzam / (double)fold;

            double toronyhely = 40;
            int tornyosijaszero = 12;
            double faj = 1;
            double haditek = 1;
            double lakitek = 1.3;
            int toronyszorzo = 2;
            switch (cmbVedoFaj.Text)
            {
                case "Elf":
                    haditek = 1.4;
                    tornyosijaszero = 14;
                    faj = 1.3;
                    break;
                case "Ork":
                    if (chbOrkKikuldottMagasabb.IsChecked.Value)
                        faj = 1.2;
                    haditek = 1.4;
                    break;
                case "Félelf":
                    faj = 1.1;
                    haditek = 1.3;
                    lakitek = 1.4;
                    break;
                case "Törpe":
                    haditek = 1.4;
                    toronyhely = toronyhely*1.2;
                    break;
                case "Gnóm":
                    haditek = 1.5;
                    lakitek = 1.5;
                    toronyszorzo = 3;
                    break;
                case "Óriás":
                    faj = 1.15;
                    haditek = 1.3;
                    lakitek = 1.4;
                    break;
                case "Élőhalott":
                    faj = halottSzintKatEro;
                    toronyhely = toronyhely * halottSzintFerohely;
                    lakitek = 1;
                    break;
                case "Ember":
                    haditek = 1.3;
                    break;
            }

            toronyszazalek = toronyszazalek * toronyszorzo;
            if ((toronyszazalek) > 0.3)
                toronyszazalek = 0.3;

            toronyEro = toronyEro + toronyszazalek;


            toronyhely = (int)(toronySzam * toronyhely * lakitek);

            int tornyosijasz = 0;
            if (toronyhely >= ijasz)
            {
                tornyosijasz = ijasz;
                ijasz = 0;
            }
            if (toronyhely < ijasz)
            {
                tornyosijasz = (int)toronyhely;
                ijasz = ijasz - tornyosijasz;
            }



            double tudos = 1;
            if (chbVedoTudos.IsChecked.Value)
                tudos = 1.05;

            
            ijasz += ijaszSzovetseges;

            double vedoertek = (katona + vedo * 4 + ijasz * 6 + tornyosijasz * tornyosijaszero + lovas * 2 + elit * 5) * katmoral * mf * haditek * toronyEro * tudos * faj * vedelem;

            if (vedoertek < fold)
                vedoertek = fold;
            return vedoertek;
        }


        private double CalculateTamado()
        {
            int katona = getIntFromText(txtTamadoKatona.Text);
            int tamado = getIntFromText(txtTamadoTamado.Text);
            int ijasz = getIntFromText(txtTamadoIjasz.Text);
            int lovas = getIntFromText(txtTamadoLovas.Text);
            int elit = getIntFromText(txtTamadoElit.Text);

            double katmoral = (double)getIntFromText(txtTamadoKatmoral.Text) / 100;

            double mf = 1;
            if (chbTamadoMf.IsChecked.Value)
                mf = 1.4;

            double erosebb = 1;
            if (chbTamadoFelfele.IsChecked.Value)
                erosebb = 1.1;

            double tabornok = 1;
            int tabNum = getIntFromText(cmbTamadoTabornokok.Text, 1);
            switch (tabNum)
            {
                case 2: tabornok = 1.03;
                    break;
                case 3: tabornok = 1.05;
                    break;
                case 4: tabornok = 1.06;
                    break;
                case 5: tabornok = 1.07;
                    break;
                case 6: tabornok = 1.08;
                    break;
                case 7: tabornok = 1.1;
                    break;
                case 8: tabornok = 1.2;
                    break;
            }

            double verszomj = 1;
            if (chbTamadoVerszomj.IsChecked.Value)
                verszomj = 1.3;

            int szint = 1;
            double halottszint = 1;
            try
            {
                szint = Convert.ToInt32(cmbCsoport2.Text.Split('/')[0]);

                switch (szint)
                {
                    case 1: halottszint = 1.4;
                        break;
                    case 2: halottszint = 1.3;
                        break;
                    case 3: halottszint = 1.2;
                        break;
                    case 4: halottszint = 1.1;
                        break;
                }
            }
            catch (Exception)
            {
                if (cmbTamadoFaj.Text == "Élőhalott")
                {
                    MessageBox.Show("Élőhalottnál állíts szintet is :)");
                }
            }

            double faj = 1;
            double haditek = 1;
            switch (cmbTamadoFaj.Text)
            {
                case "Elf":
                    haditek = 1.4;
                    break;
                case "Ork":
                    faj = 1.3;
                    haditek = 1.4;
                    break;
                case "Félelf":
                    faj = 0.9;
                    haditek = 1.3;
                    break;
                case "Törpe":
                    haditek = 1.4;
                    break;
                case "Gnóm":
                    haditek = 1.5;
                    break;
                case "Óriás":
                    faj = 1.15;
                    haditek = 1.4;
                    break;
                case "Élőhalott":
                    faj = halottszint;
                    break;
                case "Ember":
                    haditek = 1.3;
                    break;
            }


            double tudos = 1;
            if (chbTamadoTudos.IsChecked.Value)
                tudos = 1.05;

            //kopas

            double tamadoertek = (katona + tamado * 4 + ijasz * 2 + lovas * 6 + elit * 5) * katmoral * mf * erosebb * tabornok * verszomj * faj * haditek * tudos;
            return tamadoertek;
        }

        private int getIntFromText(string text, int errorValue = 0)
        {
            try
            {
                return Convert.ToInt32(text);
            }
            catch (Exception)
            {
                return errorValue;
            }
        }

        private void drg_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            int index = e.Row.GetIndex();
            if (index % 2 == 0)
            {

                e.Row.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF8D6243"));
                e.Row.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE4D9C3"));
            }
            else
            {
                e.Row.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE3C79C"));
                e.Row.Foreground = Brushes.Black;
            }

            if (tcType.SelectedIndex == 2)
            {
                try
                {
                    Pont p = drgPontList.Items[index] as Pont;

                    if (p.Tav == 0)
                    {
                        e.Row.Background = Brushes.Black;// new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE3C79C"));
                        e.Row.Foreground = Brushes.WhiteSmoke;// new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE4D9C3"));
                    }



                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }
        }


        private void drg_LoadingRowHirnev(object sender, DataGridRowEventArgs e)
        {
            int index = e.Row.GetIndex();
            if (index % 2 == 0)
            {

                e.Row.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF8D6243"));
                e.Row.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE4D9C3"));
            }
            else
            {
                e.Row.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE3C79C"));
                e.Row.Foreground = Brushes.Black;
            }

            if (tcType.SelectedIndex == 2)
            {
                try
                {
                    Pont p = drgPontList.Items[index] as Pont;

                    if (p.Tav == 0)
                    {
                        e.Row.Background = Brushes.Black;// new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE3C79C"));
                        e.Row.Foreground = Brushes.WhiteSmoke;// new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE4D9C3"));
                    }



                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }
        }

        private void MenuItemVedo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Gomb g;
                if (tcType.SelectedIndex == 2)
                {
                    Pont p = drgPontList.SelectedItem as Pont;
                    g = FindLatestGombBySorszam(p.Sorszam);
                }
                else
                {
                    g = drgGombok.SelectedItem as Gomb;
                }
                txtVedoSorszam.Text = g.Sorszam;
                RefreshVedo();
                txtStatusInfo.Text = "A " + g.Sorszam + " sorszámú ország beállítva Védőnek";
            }
            catch { }
        }

        private void MenuItemTamado_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Gomb g;
                if (tcType.SelectedIndex == 2)
                {
                    Pont p = drgPontList.SelectedItem as Pont;
                    g = FindLatestGombBySorszam(p.Sorszam);
                }
                else
                {
                    g = drgGombok.SelectedItem as Gomb;
                }

                txtTamadoSorszam.Text = g.Sorszam;
                RefreshTamado();
                txtStatusInfo.Text = "A " + g.Sorszam + " sorszámú ország beállítva Támadónak";
            }
            catch { }
        }

        private void MenuItemSorszam_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (tcType.SelectedIndex == 2)
                {
                    Pont p = drgPontList.SelectedItem as Pont;
                    Clipboard.SetText(p.Sorszam);
                    txtStatusInfo.Text = "A " + p.Sorszam + " sorszám a vágólapra másolva";
                }
                else
                {
                    Gomb g = drgGombok.SelectedItem as Gomb;
                    Clipboard.SetText(g.Sorszam);
                    txtStatusInfo.Text = "A " + g.Sorszam + " sorszám a vágólapra másolva";
                }
            }
            catch { }
        }

        private void drgGombokRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {

                if (drgGombok.SelectedItems.Count > 0)
                {
                    Gomb g = drgGombok.SelectedItem as Gomb;

                    txtStatusInfo.Text = g.Sorszam;
                    Eplist ep = FindLatestEplistBySorszam(g.Sorszam);
                    GombWindow gombWindow = new GombWindow(g, ep, this);
                    gombWindow.Show();
                }
            }
            catch { }
        }

        private void Grid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F5)
            {
                SzamolHadi();
            }
        }



        private void LoadAllListBySelectedCsop(string csop)
        {
            LoadGombokByCsop(csop);
            LoadEplistByCsop(csop);
            LoadPontListByCsop(csop);
        }

        private void LoadEplistByCsop(string csop)
        {
            XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "EplistLista.xml"));
            var eplistek = from g in xDoc.Element("ArrayOfEplist").Elements()
                           where (string)g.Element("Csoport") == csop || !g.Descendants("Csoport").Any()
                           select g;

            LstEplist.Clear();

            foreach (XElement eplist in eplistek)
            {
                try
                {
                    Eplist newEplist = EplistFromElement(eplist);
                    LstEplist.Add(newEplist);
                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }

            LstEplist = LstEplist.OrderByDescending(x => x.Date).ToList();
            refreshEplist();
        }

        private void LoadGombokByCsop(string csop)
        {
            XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "GombLista.xml"));
            var gombok = from g in xDoc.Element("ArrayOfGomb").Elements()
                         where (string)g.Element("Csoport") == csop || !g.Descendants("Csoport").Any()
                         select g;

            LstGomb.Clear();

            foreach (XElement gomb in gombok)
            {
                try
                {
                    Gomb newGomb = GombFromElement(gomb);
                    LstGomb.Add(newGomb);
                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }

            LstGomb = LstGomb.OrderByDescending(x => x.Date).ToList();
            refreshGomb();
        }


        private void LoadPontListByCsop(string csop)
        {

            try
            {
                XDocument xDoc = XDocument.Load(Path.Combine(Environment.CurrentDirectory, "PontLista.xml"));
                IEnumerable<XElement> el = xDoc.Element("ArrayOfPontList").Elements();

                XElement pontLista = el.First(x => (string)x.Attribute("Csoport") == csop);


                //XElement pontLista = (from p in xDoc.Element("ArrayOfPontList").Elements()
                //                      where (string)p.Attribute("Csoport") == cmbCsoport.Text
                //                      select p) as XElement;

                if (pontLista == null)
                    return;

                Pontok = new PontLista();
                Pontok.Csoport = csop;

                try
                {
                    Pontok.Date = Convert.ToDateTime(pontLista.Attribute("Date").Value);
                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }

                Pontok.Pontok = new List<Pont>();
                foreach (XElement p in pontLista.Elements())
                {
                    try
                    {
                        Pont pont = PontFromElement(p);
                        Pontok.Pontok.Add(pont);
                    }
                    catch (Exception ex)
                    {
                        string s = ex.Message;
                    }
                }

                Pontok.Pontok = Pontok.Pontok.OrderBy(x => x.Hely).ToList();
                UjPontok = Pontok;

            }
            catch (Exception ex)
            {
                UjPontok = new PontLista();
                string s = ex.Message;
            }
            finally
            {
                refreshPontLista();
            }
        }

        private Pont PontFromElement(XElement p)
        {
            Pont newPont = new Pont();
            newPont.Hely = Convert.ToInt32(p.Element("Hely").Value);
            newPont.RegiHely = Convert.ToInt32(p.Element("RegiHely").Value);
            newPont.Sorszam = p.Element("Sorszam").Value;
            newPont.Nev = p.Element("Nev").Value;
            newPont.Ertek = Convert.ToInt32(p.Element("Ertek").Value);
            newPont.RegiErtek = Convert.ToInt32(p.Element("RegiErtek").Value);
            newPont.Hirnev = Convert.ToInt32(p.Element("Hirnev").Value);
            newPont.RegiHirnev = Convert.ToInt32(p.Element("RegiHirnev").Value);
            newPont.Tav = Convert.ToInt32(p.Element("Tav").Value);
            newPont.RegiTav = Convert.ToInt32(p.Element("RegiTav").Value);
            newPont.Faj = p.Element("Faj").Value;

            if (string.IsNullOrWhiteSpace(newPont.Faj))
            {
                try
                {
                    newPont.Faj = LstGomb.OrderByDescending(x => x.Date).First(x => x.Sorszam == newPont.Sorszam).Faj;

                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }


            return newPont;
        }




        private void mnuOszlopok_Click(object sender, RoutedEventArgs e)
        {
            //ColumnSettingWindow colWin = new ColumnSettingWindow(this);
            //colWin.Closed += colWin_Closed;
            //colWin.ShowDialog();
        }



        private void GombColumnHeaderHide_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataGridColumnHeader header = GetClickedHeader(e);

                if (header == null)
                    return;

                Properties.Settings.Default.HideGombColumns += ";" + header.Column.Header;

                Properties.Settings.Default.Save();

                Functions.SimplifySettings();

                LoadGombokByCsop(cmbCsoport.Text);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

        }

        private DataGridColumnHeader GetClickedHeader(RoutedEventArgs e)
        {
            //move thru the visual tree to get the context menu
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) && !(dep is ContextMenu))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null) { }
            else
            {
                //we have a context menu, cast it
                ContextMenu contextMenu = (ContextMenu)dep;
                if (contextMenu.PlacementTarget is DataGridColumnHeader)
                {
                    DataGridColumnHeader header = contextMenu.PlacementTarget as DataGridColumnHeader;
                    return header;

                }
            }

            return null;
        }

        private void GombColumnHeaderAdd_Click(object sender, RoutedEventArgs e)
        {
            ColumnSettingWindow colWin = new ColumnSettingWindow("Gomb");
            ColWin = colWin;
            ColWin.Closing += colWin_Closing;

            ColWin.Top = System.Windows.Forms.Control.MousePosition.Y;
            ColWin.Left = System.Windows.Forms.Control.MousePosition.X;
            ColWin.ShowDialog();

        }

        void colWin_Closing(object sender, CancelEventArgs e)
        {
            switch (ColWin.Type)
            {
                case "Gomb":
                    LoadGombokByCsop(cmbCsoport.Text);
                    break;
                case "Eplist":
                    LoadEplistByCsop(cmbCsoport.Text);
                    break;
            }
        }

        private void EplistColumnHeaderHide_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataGridColumnHeader header = GetClickedHeader(e);

                if (header == null)
                    return;

                Properties.Settings.Default.HideEplistColumns += ";" + header.Column.Header;

                Properties.Settings.Default.Save();

                Functions.SimplifySettings();

                LoadEplistByCsop(cmbCsoport.Text);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void EplistColumnHeaderAdd_Click(object sender, RoutedEventArgs e)
        {
            ColumnSettingWindow colWin = new ColumnSettingWindow("Eplist");
            ColWin = colWin;
            ColWin.Closing += colWin_Closing;

            ColWin.ShowDialog();
        }



        private void cmbCsoport_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (e.AddedItems != null && e.RemovedItems != null &&
                    e.AddedItems.Count > 0 && e.RemovedItems.Count > 0)
                {
                    string textOld = (e.RemovedItems[0] as ComboBoxItem).Content as string;
                    string textNew = (e.AddedItems[0] as ComboBoxItem).Content as string;

                    if (textOld != textNew)
                    {
                        LoadAllListBySelectedCsop(textNew);

                    }
                }
            }
            catch (Exception ex)
            {
                string s = ex.Message;
            }
        }

        private void drgPontList_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {

            List<string> columnsToSkip = new List<string>() { "RegiTav", "RegiHely", "RegiErtek", "RegiHirnev" };
            if (columnsToSkip.Contains(e.PropertyName))
            {
                e.Cancel = true;
            }
            DataGridTextColumn dataGridTextColumn = e.Column as DataGridTextColumn;

            if (dataGridTextColumn != null)
            {
                if (e.PropertyType == typeof(int))
                {
                    dataGridTextColumn.Binding.StringFormat = "{0:N0}";
                }

                List<string> columnsToMod = new List<string>() { "ErtekValtozas", "HelyValtozas", "HirnevValtozas", "TavValtozas" };
                if (columnsToMod.Contains(e.PropertyName))
                {
                    e.Column.Header = "?";
                    e.Column.MinWidth = 20;

                    Style alignStyle = new Style(typeof(TextBlock));
                    Setter s = new Setter();
                    s.Property = TextBlock.HorizontalAlignmentProperty;
                    s.Value = HorizontalAlignment.Center;
                    alignStyle.Setters.Add(s);
                    dataGridTextColumn.ElementStyle = alignStyle;


                    //Binding b = new Binding();
                    //ValueToBrushConverter conv = new ValueToBrushConverter();
                    //b.Converter = conv;
                    //Setter s2 = new Setter();
                    //s2.Property = TextBlock.BackgroundProperty;
                    //s2.Value = b;
                    //alignStyle.Setters.Add(s2);
                    //dataGridTextColumn.ElementStyle = alignStyle;
                }
                else
                {
                    e.Column.MinWidth = 50;

                    Style alignStyle = new Style(typeof(TextBlock));
                    Setter s = new Setter();
                    s.Property = TextBlock.HorizontalAlignmentProperty;
                    s.Value = HorizontalAlignment.Center;
                    alignStyle.Setters.Add(s);
                    dataGridTextColumn.ElementStyle = alignStyle;
                }
            }




        }

        public IEnumerable<DataGridRow> GetDataGridRows(DataGrid grid)
        {
            var itemsSource = grid.ItemsSource as IEnumerable;
            if (null == itemsSource) yield return null;
            foreach (var item in itemsSource)
            {
                var row = grid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                if (null != row) yield return row;
            }
        }

        private void drgPontList_DisplayValtozas()
        {

            if (drgPontList.Columns == null || drgPontList.Columns.Count < 1)
                return;

            if (drgPontList.Items == null || drgPontList.Items.Count < 1)
                return;


            //for(int r = 0; r < drgPontList.Items.Count; r++)
            //{
            //    for(int c = 0; c < drgPontList.Columns.Count; c++)
            //    {
            //        //DataGridCell cell = drgPontList.GetCell(r, c);

            //    }
            //}


            SolidColorBrush BackGround;
            SolidColorBrush ForeGround;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < drgPontList.Items.Count; i++)
            {
                try
                {

                    if (i % 2 == 0)
                    {
                        BackGround = Brushes.WhiteSmoke;
                        ForeGround = Brushes.Black;
                        //BackGround = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF8D6243"));
                        //ForeGround = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE4D9C3"));
                    }
                    else
                    {
                        BackGround = Brushes.WhiteSmoke;
                        ForeGround = Brushes.Black;
                        //BackGround = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE3C79C"));
                        //ForeGround = Brushes.Black;
                    }

                    Pont p = drgPontList.Items[i] as Pont;
                    DataGridRow row = drgPontList.GetRow(i);
                    /////// HELY
                    int ColIndex = drgPontList.Columns.Single(c => c.Header.ToString() == "Hely").DisplayIndex + 1;

                    if (p.HelyValtozas > 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);

                        c.Background = Brushes.Green;
                    }

                    if (p.HelyValtozas < 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = Brushes.Red;

                        sb.Append(i + ".sor, " + ColIndex + ".oszlop: red" + Environment.NewLine);
                    }

                    if (p.HelyValtozas == 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = BackGround;
                        c.Foreground = ForeGround;
                    }


                    /////// Érték
                    ColIndex = drgPontList.Columns.Single(c => c.Header.ToString() == "Ertek").DisplayIndex + 1;
                    if (p.ErtekValtozas > 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = Brushes.Green;
                    }

                    if (p.ErtekValtozas < 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = Brushes.Red;
                    }

                    if (p.ErtekValtozas == 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = BackGround;
                        c.Foreground = ForeGround;
                    }

                    /////// Hirnev
                    ColIndex = drgPontList.Columns.Single(c => c.Header.ToString() == "Hirnev").DisplayIndex + 1;
                    if (p.HirnevValtozas > 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = Brushes.Green;
                    }

                    if (p.HirnevValtozas < 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = Brushes.Red;
                    }

                    if (p.HirnevValtozas == 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = BackGround;
                        c.Foreground = ForeGround;
                    }
                    /////// Táv
                    ColIndex = drgPontList.Columns.Single(c => c.Header.ToString() == "Tav").DisplayIndex + 1;
                    if (p.TavValtozas > 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = Brushes.Green;
                    }

                    if (p.TavValtozas < 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = Brushes.Red;
                    }

                    if (p.TavValtozas == 0)
                    {
                        DataGridCell c = Helper.GetCell(drgPontList, row, ColIndex);
                        c.Background = BackGround;
                        c.Foreground = ForeGround;
                    }
                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
            }

            MessageBox.Show(sb.ToString());
        }

        private void drgPontList_LayoutUpdated(object sender, EventArgs e)
        {
            //drgPontList_DisplayValtozas();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            drgPontList_DisplayValtozas();
        }

        private void drgPontList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {

                if (drgPontList.SelectedItems.Count > 0)
                {
                    Pont p = drgPontList.SelectedItem as Pont;

                    txtStatusInfo.Text = p.Sorszam;
                    Eplist ep = FindLatestEplistBySorszam(p.Sorszam);
                    Gomb g = FindLatestGombBySorszam(p.Sorszam);

                    if (ep == null && g == null)
                        return;
                    GombWindow gombWindow = new GombWindow(g, ep, this);
                    gombWindow.Show();
                }
            }
            catch { }
        }


        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.V && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                AddTextFromClipboard();
            }
        }



    }
}
