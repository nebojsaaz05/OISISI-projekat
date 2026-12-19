using Sajam_knjiga.Core.Model;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Controls;

// Po uzoru na VehicleDTO iz CRUDExample (vjezbe 5 i 6)
namespace GUI.DTO
{
    public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }
        public int IzdavacId { get; set; }

        private string isbn = string.Empty;
        public string Isbn
        {
            get { return isbn; }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged("Isbn");
                }
            }
        }

        private string naziv = string.Empty;
        public string Naziv
        {
            get { return naziv; }
            set
            {
                if (value != naziv)
                {
                    naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        private string zanr = string.Empty;
        public string Zanr
        {
            get { return zanr; }
            set
            {
                if (value != zanr)
                {
                    zanr = value;
                    OnPropertyChanged("Zanr");
                }
            }
        }

        private int godinaIzdanja;
        public int GodinaIzdanja
        {
            get { return godinaIzdanja; }
            set
            {
                if (value != godinaIzdanja)
                {
                    godinaIzdanja = value;
                    OnPropertyChanged("GodinaIzdanja");
                }
            }
        }

        private int brojStrana;
        public int BrojStrana
        {
            get { return brojStrana; }
            set
            {
                if (value != brojStrana)
                {
                    brojStrana = value;
                    OnPropertyChanged("BrojStrana");
                }
            }
        }

        private decimal cena;
        public decimal Cena
        {
            get { return cena; }
            set
            {
                if (value != cena)
                {
                    cena = value;
                    OnPropertyChanged("Cena");
                }
            }
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Isbn" && string.IsNullOrEmpty(Isbn)) return "Isbn je obavezan";
                if (columnName == "Naziv" && string.IsNullOrEmpty(Naziv)) return "Naziv je obavezan";
                if (columnName == "Zanr" && string.IsNullOrEmpty(Zanr)) return "Zanr je obavezan";

                if (columnName == "GodinaIzdanja")
                {
                    if (GodinaIzdanja > DateTime.Today.Year)
                        return "Godina izdanja ne može biti u budućnosti";
                }
                else if (columnName == "BrojStrana")
                {
                    if (BrojStrana <= 0)
                    {
                        return "Broj strana mora biti veci od 0";
                    }
                }
                else if (columnName == "Cena")
                {
                    if (Cena <= 0)
                    {
                        return "Cena mora biti veca od 0";
                    }
                }

                return null;
            }
        }

        private readonly string[] _validatedProperties =
        {
            "Isbn", "Naziv", "Zanr", "GodinaIzdanja", "BrojStrana", "Cena"
        };

        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != null)
                        return false;
                }
                return true;
            }
        }

        public KnjigaDTO()
        {
        }

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            IzdavacId = knjiga.IzdavacId;
            Isbn = knjiga.Isbn;
            Naziv = knjiga.Naziv;
            Zanr = knjiga.Zanr;
            GodinaIzdanja = knjiga.GodinaIzdanja;
            BrojStrana = knjiga.BrojStrana;
            Cena = knjiga.Cena;
        }

        public Knjiga ToKnjiga()
        {
            return new Knjiga(Id, Isbn, Naziv, Zanr, GodinaIzdanja, Cena, BrojStrana, IzdavacId);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}