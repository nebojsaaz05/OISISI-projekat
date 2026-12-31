using GUI.DTO;
using GUI.Localization;
using GUI.View;
using Sajam_knjiga.Core.Controller;
using Sajam_knjiga.Core.DAO;      
using Sajam_knjiga.Core.Model;      
using Sajam_knjiga.Core.Observer;
using Sajam_knjiga.Core.Utils;      
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
// Po uzoru na MainWindow iz MVCExample (vjezbe 7)

namespace GUI
{
    public partial class MainWindow : Window, IObserver
    {
        public ObservableCollection<AutorDTO> Autori { get; set; } = new();
        public AutorDTO? SelectedAutor { get; set; }

        public ObservableCollection<KnjigaDTO> Knjige { get; set; } = new();
        public KnjigaDTO? SelectedKnjiga { get; set; }

        public ObservableCollection<PosetilacDTO> Posetioci { get; set; } = new();
        public PosetilacDTO? SelectedPosetilac { get; set; }

        private readonly AdresaDAO _adresaDao;
        private readonly AutorKnjigaDAO _autorKnjigaDao;
        private readonly AutorDAO _autorDao;
        private readonly KnjigaDAO _knjigaDao;
        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;
        private readonly PosetilacKnjigaDAO _listaZeljaDao;
        private readonly PosetilacKnjigaDAO _kupovineDao;

        private readonly PosetilacDAO _posetilacDao;
        private readonly PosetilacController _posetilacController;

        private DispatcherTimer timer;
        private string _upitAutori = "";
        private string _upitKnjige = "";

        private const int VelicinaStrane = 16;   // specifikacija 8.20: do 16 entiteta po stranici

        private string _sortAutori = "";
        private SortDirection _smjerAutori = SortDirection.Ascending;
        private int _stranaAutori = 1;

        private string _sortKnjige = "";
        private SortDirection _smjerKnjige = SortDirection.Ascending;
        private int _stranaKnjige = 1;

        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";

        public MainWindow()
        {
            InitializeComponent();

            app = (App)Application.Current;
            app.ChangeLanguage(SRB);   // aplikacija krece na srpskom

            // prozor zauzima 3/4 sirine i visine ekrana (specifikacija 8.5), Microsoft dokumentacija: SystemParameters
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            DataContext = this;

            _adresaDao = new AdresaDAO();
            _autorKnjigaDao = new AutorKnjigaDAO();
            _autorDao = new AutorDAO(_adresaDao, _autorKnjigaDao);
            _listaZeljaDao = new PosetilacKnjigaDAO("posetilacKnjigaLP.txt");
            _kupovineDao = new PosetilacKnjigaDAO("posetilacKnjigaSK.txt");
            _knjigaDao = new KnjigaDAO(_autorKnjigaDao, _listaZeljaDao, _kupovineDao);
            Povezivanje.PoveziAutore(_autorDao, _adresaDao, _knjigaDao, _autorKnjigaDao);

            _autorController = new AutorController(_autorDao, _adresaDao, _listaZeljaDao);
            _autorController.Subscribe(this);

            _knjigaController = new KnjigaController(_knjigaDao);
            _knjigaController.Subscribe(this);

            _posetilacDao = new PosetilacDAO(_adresaDao, _listaZeljaDao, _kupovineDao);
            Povezivanje.PoveziPosetioce(_adresaDao, _posetilacDao);

            _posetilacController = new PosetilacController(_posetilacDao, _adresaDao);
            _posetilacController.Subscribe(this);


            AzurirajVreme();
            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) => AzurirajVreme();
            timer.Start();
            Update();
        }

        public void Update()
        {
            int straneAutori = BrojStranica(_autorController.CountAutori(_upitAutori));
            if (_stranaAutori > straneAutori) _stranaAutori = straneAutori;

            Autori.Clear();
            foreach (Autor autor in _autorController.GetAutori(_upitAutori, _sortAutori, _smjerAutori, _stranaAutori, VelicinaStrane))
                Autori.Add(new AutorDTO(autor));
            StranaAutoriText.Text = string.Format(TranslationSource.Instance["Strana"], _stranaAutori, straneAutori);

            int straneKnjige = BrojStranica(_knjigaController.CountKnjige(_upitKnjige));
            if (_stranaKnjige > straneKnjige) _stranaKnjige = straneKnjige;

            Knjige.Clear();
            foreach (Knjiga knjiga in _knjigaController.GetKnjige(_upitKnjige, _sortKnjige, _smjerKnjige, _stranaKnjige, VelicinaStrane))
                Knjige.Add(new KnjigaDTO(knjiga));
            StranaKnjigeText.Text = string.Format(TranslationSource.Instance["Strana"], _stranaKnjige, straneKnjige);

            Posetioci.Clear();
            foreach(Posetilac posetioc in _posetilacController.GetAllPosetioci())
                Posetioci.Add(new PosetilacDTO(posetioc));
        }

        private void PrethodnaAutori_Click(object sender, RoutedEventArgs e)
        {
            if (_stranaAutori > 1)
            {
                _stranaAutori--;
                Update();
            }
        }
        private void SledecaAutori_Click(object sender, RoutedEventArgs e)
        {
            if (_stranaAutori < BrojStranica(_autorController.CountAutori(_upitAutori)))
            {
                _stranaAutori++;
                Update();
            }
        }

        private void SledecaKnjige_Click(object sender, RoutedEventArgs e)
        {
            if (_stranaKnjige < BrojStranica(_knjigaController.CountKnjige(_upitKnjige)))
            {
                _stranaKnjige++;
                Update();
            }
        }

        private void PrethodnaKnjige_Click(object sender, RoutedEventArgs e)
        {
            if (_stranaKnjige > 1)
            {
                _stranaKnjige--;
                Update();
            }
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {   
            if (Tabovi.SelectedIndex == 0)
            {
                AddPosetilac addPosetilac = new AddPosetilac(_posetilacController);
                addPosetilac.Owner = this;
                addPosetilac.ShowDialog();
            }
            else if (Tabovi.SelectedIndex == 1)   // Autori
            {
                AddAutor addAutor = new AddAutor(_autorController);
                addAutor.Owner = this;          // Microsoft dokumentacija: Window.Owner
                addAutor.ShowDialog();          // Microsoft dokumentacija: Window.ShowDialog (modalan dijalog)
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                AddKnjiga addKnjiga = new AddKnjiga(_knjigaController);
                addKnjiga.Owner = this;
                addKnjiga.ShowDialog();
            }
        }

        private void Izmeni_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 0)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca koga zelite da izmenite");
                }
                else
                {
                    Posetilac? posetilac = _posetilacController.GetPosetilacById(SelectedPosetilac.Id);
                    if (posetilac != null)
                    {
                        UpdatePosetilac updatePosetilac = new UpdatePosetilac(_posetilacController, posetilac);
                        updatePosetilac.Owner = this;
                        updatePosetilac.ShowDialog();
                    }
                }
            }
            else if (Tabovi.SelectedIndex == 1)
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show(TranslationSource.Instance["IzaberiAutoraIzmena"]);
                }
                else
                {
                    Autor? autor = _autorController.GetAutorById(SelectedAutor.Id);
                    if (autor != null)
                    {
                        UpdateAutor updateAutor = new UpdateAutor(_autorController, autor);
                        updateAutor.Owner = this;          // Microsoft dokumentacija: Window.Owner
                        updateAutor.ShowDialog();          // Microsoft dokumentacija: Window.ShowDialog (modalan dijalog)
                    }
                }
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show(TranslationSource.Instance["IzaberiKnjiguIzmena"]);
                }
                else
                {
                    Knjiga? knjiga = _knjigaController.GetKnjigaById(SelectedKnjiga.Id);
                    if (knjiga != null)
                    {
                        UpdateKnjiga updateKnjiga = new UpdateKnjiga(_knjigaController, _autorController, knjiga);
                        updateKnjiga.Owner = this;
                        updateKnjiga.ShowDialog();
                    }
                }
            }
        }

        // #posetilac_autori (8.28)
        private void AutoriPosetioca_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex != 0)
            {
                MessageBox.Show(TranslationSource.Instance["IzaberiTabPosetioci"]);
                return;
            }
            if (SelectedPosetilac == null)
            {
                MessageBox.Show(TranslationSource.Instance["IzaberiPosetiocaListaZelja"]);
                return;
            }

            Posetilac? posetilac = _posetilacController.GetPosetilacById(SelectedPosetilac.Id);
            if (posetilac != null)
            {
                AutoriPosetioca autoriPosetioca = new AutoriPosetioca(_autorController, posetilac);
                autoriPosetioca.Owner = this;      // microsoft dok.
                autoriPosetioca.ShowDialog();      // microsoft dok. 
            }
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 0)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca kog zelite da obrisete");
                }
                else
                {
                    MessageBoxResult result = MessageBox.Show(
                        "Da li ste sigurni da želite da obrišete posetioca?",
                        "Brisanje posetioca",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                        _posetilacController.Delete(SelectedPosetilac.Id);
                }
            }
            else if (Tabovi.SelectedIndex == 1)
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show(TranslationSource.Instance["IzaberiAutoraBrisanje"]);
                }
                else
                {
                    // Dijalog potvrde po uzoru na vjezbe 8 (Dijalozi)
                    MessageBoxResult result = MessageBox.Show(
                        TranslationSource.Instance["PotvrdaBrisanjaAutora"],
                        TranslationSource.Instance["BrisanjeAutora"],
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                        _autorController.Delete(SelectedAutor.Id);
                }
            }
            else if (Tabovi.SelectedIndex == 2)  
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show(TranslationSource.Instance["IzaberiKnjiguBrisanje"]);
                }
                else
                {
                    // Dijalog potvrde po uzoru na vjezbe 8 (Dijalozi)
                    MessageBoxResult result = MessageBox.Show(
                        TranslationSource.Instance["PotvrdaBrisanjaKnjige"],
                        TranslationSource.Instance["BrisanjeKnjige"],
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                        _knjigaController.Delete(SelectedKnjiga.Id);
                }
            }
        }

        // zapamti upit za aktivni tab i osvjezi tabelu
        private void Pretraga_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 1)
            {
                _upitAutori = PretragaTextBox.Text;
                _stranaAutori = 1;
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                _upitKnjige = PretragaTextBox.Text;
                _stranaKnjige = 1;
            }
            Update();
        }

        // Sortiranje klikom na zaglavlje kolone, microsoft dok: DataGrid.Sorting, DataGridColumn.SortMemberPath
        private void AutoriGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;   // tabela ne sortira sama (samo vidljivu stranicu), nego sortiramo sve u DAO-u

            string kriterijum = e.Column.SortMemberPath;   // ime svojstva iz binding kolone, npr. "Prezime"
            if (_sortAutori == kriterijum)
                _smjerAutori = _smjerAutori == SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending;
            else
            {
                _sortAutori = kriterijum;
                _smjerAutori = SortDirection.Ascending;
            }

            _stranaAutori = 1;
            Update();

            // strelica u zaglavlju: samo na koloni po kojoj se sortira
            foreach (DataGridColumn kolona in ((DataGrid)sender).Columns)
                kolona.SortDirection = null;
            e.Column.SortDirection = _smjerAutori == SortDirection.Ascending
                ? ListSortDirection.Ascending
                : ListSortDirection.Descending;
        }

        private void KnjigeGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;   // tabela ne sortira sama (samo vidljivu stranicu), nego sortiramo sve u DAO-u

            string kriterijum = e.Column.SortMemberPath;   // ime svojstva iz Binding-a kolone, npr. "Prezime"
            if (_sortKnjige == kriterijum)
                _smjerKnjige = _smjerKnjige == SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending;
            else
            {
                _sortKnjige = kriterijum;
                _smjerKnjige = SortDirection.Ascending;
            }

            _stranaKnjige = 1;
            Update();

            // strelica u zaglavlju: samo na koloni po kojoj se sortira
            foreach (DataGridColumn kolona in ((DataGrid)sender).Columns)
                kolona.SortDirection = null;
            e.Column.SortDirection = _smjerKnjige == SortDirection.Ascending
                ? ListSortDirection.Ascending
                : ListSortDirection.Descending;
        }

        private int BrojStranica(int ukupno)
        {
            return Math.Max(1, (ukupno + VelicinaStrane - 1) / VelicinaStrane);  
        }

        private void AboutWindow(object sender, RoutedEventArgs e)
        {
            About about = new About();
            about.Owner = this;
            about.ShowDialog();
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            _autorController.Save();
            _knjigaController.Save();
            _posetilacController.Save();
            MessageBox.Show("Svi podaci su sacuvani.");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Akceleratori po uzoru na LocalizationExample (vjezbe 8)
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.N))
                Dodaj_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.E))
                Izmeni_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.B)) // B umjesto D: D je mnemonik za _Dodaj
                Obrisi_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.F))
                Pretraga_Click(sender, e);
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D1))
            {
                Tabovi.SelectedIndex = 0;
            }
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D2))
            {
                Tabovi.SelectedIndex = 1;
            }
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.D3))
            {
                Tabovi.SelectedIndex = 2;
            }
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.A))
            {
                AboutWindow(sender, e);
            }
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.S))
            {
                Save(sender, e);
            }
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.L))
            {
                AutoriPosetioca_Click(sender, e);
            }
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.R))
            {
                Srpski_Click(sender, e);
            }
            else if (Keyboard.IsKeyDown(Key.LeftCtrl) && Keyboard.IsKeyDown(Key.G))
            {
                Engleski_Click(sender, e);
            }
        }

        private void AzurirajVreme()
        {
            txtDatumVreme.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
        }

        private void PromeniTab_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem item && int.TryParse(item.Tag?.ToString(), out int indeks))
                Tabovi.SelectedIndex = indeks;
        }

        protected override void OnClosed(EventArgs e)
        {
            timer.Stop();
            base.OnClosed(e);
        }

        private void Srpski_Click(object sender, RoutedEventArgs e)
        {
            app.ChangeLanguage(SRB);
            Update();
        }

        private void Engleski_Click(object sender, RoutedEventArgs e)
        {
            app.ChangeLanguage(ENG);
            Update();
        }

    }
}