using GUI.DTO;
using GUI.View;
using Sajam_knjiga.Core.Controller;
using Sajam_knjiga.Core.DAO;      
using Sajam_knjiga.Core.Model;      
using Sajam_knjiga.Core.Observer;
using Sajam_knjiga.Core.Utils;      
using System.Collections.ObjectModel;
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

        public MainWindow()
        {
            InitializeComponent();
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

            _autorController = new AutorController(_autorDao, _adresaDao);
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
            Autori.Clear();
            foreach (Autor autor in _autorController.Search(_upitAutori))
                Autori.Add(new AutorDTO(autor));

            Knjige.Clear();
            foreach (Knjiga knjiga in _knjigaController.Search(_upitKnjige))
                Knjige.Add(new KnjigaDTO(knjiga));

            Posetioci.Clear();
            foreach(Posetilac posetioc in _posetilacController.GetAllPosetioci())
                Posetioci.Add(new PosetilacDTO(posetioc));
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
                    MessageBox.Show("Izaberite autora kog želite da izmijenite!");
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
                    MessageBox.Show("Izaberite knjigu koju želite da izmijenite!");
                }
                else
                {
                    Knjiga? knjiga = _knjigaController.GetKnjigaById(SelectedKnjiga.Id);
                    if (knjiga != null)
                    {
                        UpdateKnjiga updateKnjiga = new UpdateKnjiga(_knjigaController, knjiga);
                        updateKnjiga.Owner = this;
                        updateKnjiga.ShowDialog();
                    }
                }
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
                    MessageBox.Show("Izaberite autora kog želite da obrišete!");
                }
                else
                {
                    // Dijalog potvrde po uzoru na vjezbe 8 (Dijalozi)
                    MessageBoxResult result = MessageBox.Show(
                        "Da li ste sigurni da želite da obrišete autora?",
                        "Brisanje autora",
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
                    MessageBox.Show("Izaberite knjigu koju želite da obrišete!");
                }
                else
                {
                    // Dijalog potvrde po uzoru na vjezbe 8 (Dijalozi)
                    MessageBoxResult result = MessageBox.Show(
                        "Da li ste sigurni da želite da obrišete knjigu?",
                        "Brisanje knjige",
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
                _upitAutori = PretragaTextBox.Text;
            else if (Tabovi.SelectedIndex == 2)
                _upitKnjige = PretragaTextBox.Text;

            Update();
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
            MessageBox.Show("Svi podaci su sacuvani, YUPII");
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

    }
}