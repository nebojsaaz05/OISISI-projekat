using GUI.DTO;
using GUI.Localization;
using Sajam_knjiga.Core.Controller;
using Sajam_knjiga.Core.Model;
using System.Windows;

// Po uzoru na AddVehicle iz MVCExample (vjezbe 7)
namespace GUI.View
{
    public partial class UpdateAutor : Window
    {
        public AutorDTO Autor { get; set; }

        private AutorController autorController;

        public UpdateAutor(AutorController autorController, Autor autor)
        {
            InitializeComponent();
            DataContext = this;
            Autor = new AutorDTO(autor);   // forma se popuni podacima autora (konstruktor iz vjezbi 5)
            this.autorController = autorController;
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (Autor.IsValid)
            {
                autorController.Update(Autor.ToAutor(), Autor.ToAdresa());
                Close();
            }
            else
            {
                MessageBox.Show(TranslationSource.Instance["AutorNijeIzmijenjen"]);
            }
            
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}