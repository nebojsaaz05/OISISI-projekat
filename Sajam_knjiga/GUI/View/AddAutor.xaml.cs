using GUI.DTO;
using Sajam_knjiga.Core.Controller;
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
            if (Autor.IsValid)
            {
                autorController.Add(Autor.ToAutor(), Autor.ToAdresa());
                Close();
            }
            else
            {
                MessageBox.Show("Autor ne može biti dodat. Nisu sva polja validno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}