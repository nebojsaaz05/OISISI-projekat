using GUI.DTO;
using GUI.Localization;
using Sajam_knjiga.Core.Controller;
using Sajam_knjiga.Core.Model;
using System.Collections.ObjectModel;
using System.Windows;

// #dodavanje_autora_na_knjigu (8.24) AutoriPosetioca i MainWindow (SelectedItem)
namespace GUI.View
{
    public partial class OdaberiAutora : Window
    {
        public ObservableCollection<AutorDTO> Autori { get; set; } = new();
        public AutorDTO? SelectedAutor { get; set; }

        public OdaberiAutora(AutorController autorController)
        {
            InitializeComponent();
            DataContext = this;

            foreach (Autor autor in autorController.GetAllAutori())
                Autori.Add(new AutorDTO(autor));
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show(TranslationSource.Instance["IzaberiAutoraIzListe"]);
                return;
            }
            // DialogResult zatvara prozor,
            // a ShowDialog() u UpdateKnjiga vraca true
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}