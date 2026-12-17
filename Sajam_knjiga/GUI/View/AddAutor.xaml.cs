using GUI.DTO;
using Sajam_knjiga.Core.Controller;
using Sajam_knjiga.Core.DAO;
using Sajam_knjiga.Core.Model;
using System.Windows;

// Po uzoru na AddVehicle iz MVCExample (vjezbe 7)
namespace GUI.View
{
    public partial class AddAutor : Window
    {
        public AutorDTO Autor { get; set; }

        private AutorController autorController;

        public AddAutor(AutorController autorController)
        {
            InitializeComponent();
            DataContext = this;
            Autor = new AutorDTO();
            this.autorController = autorController;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            // redoslijed adresa -> autor je sada u AutorController.Add
            autorController.Add(Autor.ToAutor(), Autor.ToAdresa());
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}