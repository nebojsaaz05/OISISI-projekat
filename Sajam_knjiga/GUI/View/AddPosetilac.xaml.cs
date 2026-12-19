using GUI.DTO;
using Sajam_knjiga.Core.Controller;
using Sajam_knjiga.Core.Model;
using System;
using System.Windows;
using System.Windows.Controls;

// Po uzoru na AddVehicle iz MVCExample (vjezbe 7)
namespace GUI.View
{
    public partial class AddPosetilac : Window
    {
        public PosetilacDTO Posetilac { get; set; }
        public Array StatusiPosetioca { get; } = Enum.GetValues(typeof(StatusPosetioca));

        private PosetilacController posetilacController;

        public AddPosetilac(PosetilacController posetilacController)
        {
            InitializeComponent();
            Posetilac = new PosetilacDTO();
            this.posetilacController = posetilacController;
            DataContext = this;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (Posetilac.IsValid)
            {
                posetilacController.Add(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
                Close();
            }
            else
            {
                MessageBox.Show("Posetilac ne može biti dodat. Nisu sva polja validno popunjena.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}