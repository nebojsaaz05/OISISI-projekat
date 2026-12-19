using GUI.DTO;
using Sajam_knjiga.Core.Controller;
using System.Windows;
using System.Windows.Controls;
using Sajam_knjiga.Core.Model;

// Po uzoru na AddVehicle iz MVCExample (vjezbe 7)
namespace GUI.View
{
    public partial class UpdatePosetilac : Window
    {
        public PosetilacDTO Posetilac { get; set; }
        public Array StatusiPosetioca { get; } = Enum.GetValues(typeof(StatusPosetioca));

        private PosetilacController posetilacController;

        public UpdatePosetilac(PosetilacController posetilacController, Posetilac posetilac)
        {
            InitializeComponent();
            Posetilac = new PosetilacDTO(posetilac);
            this.posetilacController = posetilacController;
            DataContext = this;
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (Posetilac.IsValid)
            {
                posetilacController.Update(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
                Close();
            }
            else
            {
                MessageBox.Show("Posetilac ne može biti izmenjen. Nisu sva polja validno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if ((string)rb.Content == "VIP")
            {
                Posetilac.Status = Sajam_knjiga.Core.Model.StatusPosetioca.V;
            }
            else if((string)rb.Content == "REDOVAN")
            {
                Posetilac.Status = Sajam_knjiga.Core.Model.StatusPosetioca.R;
            }
        }
    }
}