using GUI.DTO;
using GUI.Localization;
using Sajam_knjiga.Core.Controller;
using Sajam_knjiga.Core.Model;
using System.Collections.ObjectModel;
using System.Windows;

// #posetilac_autori (8.28). MainWindow i AddVehicle (controller kroz konstruktor)
namespace GUI.View
{
    public partial class AutoriPosetioca : Window
    {
        public ObservableCollection<AutorDTO> Autori { get; set; } = new();

        private AutorController autorController;
        private int posetilacId;

        public AutoriPosetioca(AutorController autorController, Posetilac posetilac)
        {
            InitializeComponent();
            DataContext = this;
            this.autorController = autorController;
            posetilacId = posetilac.Id;

            NaslovText.Text = string.Format(TranslationSource.Instance["PosetilacNaslov"], posetilac.Ime, posetilac.Prezime);
            Prikazi("");   // na pocetku svi autori sa liste zelja
        }

        private void Prikazi(string upit)
        {
            Autori.Clear();
            foreach (Autor autor in autorController.GetAutoriSaListeZelja(posetilacId, upit))
                Autori.Add(new AutorDTO(autor));
        }

        private void Pretraga_Click(object sender, RoutedEventArgs e)
        {
            Prikazi(PretragaTextBox.Text);
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}