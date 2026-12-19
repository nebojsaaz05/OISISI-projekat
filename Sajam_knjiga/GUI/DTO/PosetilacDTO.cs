using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel;
using Sajam_knjiga.Core.Model;
using System.Text.RegularExpressions;

namespace GUI.DTO
{
    public class PosetilacDTO: INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }
        public int AdresaId { get; set; }

        private string ime = string.Empty;
        public string Ime
        {
            get { return ime; }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }

        private string prezime = string.Empty;
        public string Prezime
        {
            get { return prezime; }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private DateTime datumRodjenja = DateTime.Today;
        public DateTime DatumRodjenja
        {
            get { return datumRodjenja; }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private string kontaktTelefon = String.Empty;
        public string KontaktTelefon
        {
            get { return kontaktTelefon; }
            set
            {
                if (value != kontaktTelefon)
                {
                    kontaktTelefon = value;
                    OnPropertyChanged("KontaktTelefon");
                }
            }
        }

        private string eMail = String.Empty;
        public string EMail
        {
            get { return eMail; }
            set
            {
                if (value != eMail)
                {
                    eMail = value;
                    OnPropertyChanged("EMail");
                }
            }
        }

        private string brClanske = String.Empty;
        public string BrClanske
        {
            get { return  brClanske; }
            set
            {
                if (value !=  brClanske)
                {
                    brClanske = value;
                    OnPropertyChanged("BrClanske");
                }
            }
        }

        private int trenutnaGodinaClanstva;
        public int TrenutnaGodinaClanstva
        {
            get { return trenutnaGodinaClanstva;  }
            set
            {
                if (value != trenutnaGodinaClanstva)
                {
                    trenutnaGodinaClanstva = value;
                    OnPropertyChanged("TrenutnaGodinaClanstva");
                }
            }
        }

        private StatusPosetioca? status;
        public StatusPosetioca? Status
        {
            get { return status;  }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        private double prosecnaOcena;
        public double ProsecnaOcena
        {
            get { return prosecnaOcena;  }
            set
            {
                if (value !=  prosecnaOcena)
                {
                    prosecnaOcena = value;
                    OnPropertyChanged("ProsecnaOcena");
                }
            }
        }

        // Adresa posetioca
        private string ulica = string.Empty;
        public string Ulica
        {
            get { return ulica; }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                    OnPropertyChanged("PunaAdresa");
                }
            }
        }

        private string broj = string.Empty;
        public string Broj
        {
            get { return broj; }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                    OnPropertyChanged("PunaAdresa");
                }
            }
        }

        private string grad = string.Empty;
        public string Grad
        {
            get { return grad; }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                    OnPropertyChanged("PunaAdresa");
                }
            }
        }

        private string drzava = string.Empty;
        public string Drzava
        {
            get { return drzava; }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
                    OnPropertyChanged("PunaAdresa");
                }
            }
        }

        public string PunaAdresa => $"{Ulica} {Broj}, {Grad}, {Drzava}";

        public string Error => null;

        private Regex _EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Ime" && string.IsNullOrEmpty(Ime)) return "Ime je obavezno";
                if (columnName == "Prezime" && string.IsNullOrEmpty(Prezime)) return "Prezime je obavezno";
                if (columnName == "KontaktTelefon" && string.IsNullOrEmpty(KontaktTelefon)) return "Kontakt telefon je obavezan";
                if (columnName == "BrClanske" && string.IsNullOrEmpty(BrClanske)) return "Broj clanske karte je obavezan";
                if (columnName == "Ulica" && string.IsNullOrEmpty(Ulica)) return "Ulica je obavezna";
                if (columnName == "Broj" && string.IsNullOrEmpty(Broj)) return "Broj je obavezan";
                if (columnName == "Grad" && string.IsNullOrEmpty(Grad)) return "Grad je obavezan";
                if (columnName == "Drzava" && string.IsNullOrEmpty(Drzava)) return "Država je obavezna";

                if (columnName == "EMail")
                {
                    if (string.IsNullOrEmpty(EMail))
                        return "E-mail je obavezan";

                    Match match = _EmailRegex.Match(EMail);
                    if (!match.Success)
                        return "E-mail nije u ispravnom formatu";
                }
                else if (columnName == "ProsecnaOcena")
                {
                    if (ProsecnaOcena < 0)
                    {
                        return "Prosecna ocena mora biti >= 0";
                    }
                }
                else if (columnName == "TrenutnaGodinaClanstva")
                {
                    if (TrenutnaGodinaClanstva < 0)
                    {
                        return "Trenutna godina clanstva ne moze biti negativna";
                    }
                }
                else if (columnName == "DatumRodjenja")
                {
                    if (DatumRodjenja > DateTime.Today)
                        return "Datum rođenja ne može biti u budućnosti";
                }
                else if (columnName == "Status")
                {
                    if (status == null)
                    {
                        return "Morate izabrati status";
                    }
                }

                return null;
            }
        }

        private readonly string[] _validatedProperties =
        {
            "Ime", "Prezime", "DatumRodjenja", "KontaktTelefon", "EMail", "BrClanske",
            "ProsecnaOcena", "Ulica", "Broj", "Grad", "Drzava", "Status", "TrenutnaGodinaClanstva"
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

        public PosetilacDTO() 
        {
        }

        public PosetilacDTO(Posetilac posetilac)
        {
            Id = posetilac.Id;
            AdresaId = posetilac.AdresaId;
            Ime = posetilac.Ime;
            Prezime = posetilac.Prezime;
            DatumRodjenja = posetilac.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            KontaktTelefon = posetilac.KontaktTelefon;
            EMail = posetilac.EMail;
            BrClanske = posetilac.BrClanske;
            TrenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
            Status = posetilac.Status;
            ProsecnaOcena = posetilac.ProsecnaOcena;

            if (posetilac.Adresa != null)
            {
                Ulica = posetilac.Adresa.Ulica;
                Broj = posetilac.Adresa.Broj;
                Grad = posetilac.Adresa.Grad;
                Drzava = posetilac.Adresa.Drzava;
            }
        }

        public Posetilac ToPosetilac()
        {
            return new Posetilac(Id, Ime, Prezime, DateOnly.FromDateTime(DatumRodjenja), AdresaId, KontaktTelefon, EMail, BrClanske, TrenutnaGodinaClanstva, Status.Value, ProsecnaOcena);
        }

        public Adresa ToAdresa()
        {
            return new Adresa(AdresaId, Ulica, Broj, Grad, Drzava);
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
