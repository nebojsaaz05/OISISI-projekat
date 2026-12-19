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

namespace GUI.View
{
    
    public partial class UpdateKnjiga : Window
    {
        public KnjigaDTO Knjiga { get; set; }
        private KnjigaController knjigaController;
        public UpdateKnjiga(KnjigaController knjigaController, Knjiga knjiga)
        {
            InitializeComponent();
            Knjiga = new KnjigaDTO(knjiga);
            this.knjigaController = knjigaController;
            DataContext = this;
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
    }
}
