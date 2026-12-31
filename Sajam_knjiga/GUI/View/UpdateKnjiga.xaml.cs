using GUI.DTO;
using Sajam_knjiga.Core.Controller;
using Sajam_knjiga.Core.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GUI.Localization;

namespace GUI.View
{
    
    public partial class UpdateKnjiga : Window
    {
        public KnjigaDTO Knjiga { get; set; }
        private KnjigaController knjigaController;
        private AutorController autorController;
        private Autor? autor;      // trenutni autor knjige, null ako ga nema
        private int knjigaId;

        public UpdateKnjiga(KnjigaController knjigaController, AutorController autorController, Knjiga knjiga)
        {
            InitializeComponent();
            Knjiga = new KnjigaDTO(knjiga);
            this.knjigaController = knjigaController;
            DataContext = this;

            this.autorController = autorController;
            knjigaId = knjiga.Id;
            autor = autorController.GetAutorKnjige(knjigaId);
            PrikaziAutora();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (Knjiga.IsValid)
            {
                knjigaController.Update(Knjiga.ToKnjiga());
                Close();
            }
            else
            {
                MessageBox.Show("Knjiga ne može biti izmenjena. Nisu sva polja validno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // polje Autor i dugmad +/–
        private void PrikaziAutora()
        {
            AutorTextBox.Text = autor == null ? "" : autor.Ime + " " + autor.Prezime;
            DodajAutoraButton.IsEnabled = autor == null;   // + samo kad knjiga nema autora
            UkloniAutoraButton.IsEnabled = autor != null;  // – samo kad ima
        }

        private void DodajAutora_Click(object sender, RoutedEventArgs e)
        {
            OdaberiAutora odaberiAutora = new OdaberiAutora(autorController);
            odaberiAutora.Owner = this;     // centriran u odnosu na Izmeni knjigu
                                            // ShowDialog vraca true kad je u dijalogu DialogResult = true 
            if (odaberiAutora.ShowDialog() == true && odaberiAutora.SelectedAutor != null)
            {
                autorController.DodajAutoraNaKnjigu(odaberiAutora.SelectedAutor.Id, knjigaId);
                autor = autorController.GetAutorKnjige(knjigaId);
                PrikaziAutora();
            }
        }

        private void UkloniAutora_Click(object sender, RoutedEventArgs e)
        {
            if (autor == null) return;

            // dijalog potvrde po uzoru na vjezbe 8 
            MessageBoxResult result = MessageBox.Show(
                TranslationSource.Instance["PotvrdaUklanjanjaAutora"],
                TranslationSource.Instance["UklanjanjeAutora"],
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                autorController.UkloniAutoraSaKnjige(autor.Id, knjigaId);
                autor = null;
                PrikaziAutora();
            }
        }
    }
}
