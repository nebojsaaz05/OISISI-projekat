using Sajam_knjiga.Core.Model;
using Sajam_knjiga.Core.Observer;
using Sajam_knjiga.Core.Storage;

namespace Sajam_knjiga.Core.DAO;

/*
 * Po uzoru na VehiclesDAO iz CRUDExample (vjezbe)
 * Klasa za pristup podacima o autorima (Data Access Object).
 * Pruza metode za dodavanje, izmjenu, brisanje i pregled autora.
 * Pri brisanju autora brise i njegovu adresu i veze sa knjigama.
 * Koristi Storage za ucitavanje i cuvanje u fajl autori.txt.
 */
public class AutorDAO
{
    private readonly List<Autor> _autori;
    private readonly Storage<Autor> _storage;
    private readonly AdresaDAO _adresaDao;
    private readonly AutorKnjigaDAO _autorKnjigaDao;
    public Subject AutorSubject { get; } = new();

    public AutorDAO(AdresaDAO adresaDao, AutorKnjigaDAO autorKnjigaDao) // kad brisem autora moram obrisati i njegovu adresu i njegove veze sa knjigama
    {
        _adresaDao = adresaDao;
        _autorKnjigaDao = autorKnjigaDao;
        _storage = new Storage<Autor>("autori.txt");
        _autori = _storage.Load();
    }

    // vraca sljedeci slobodan ID (najveci postojeci + 1)
    private int GenerateId()
    {
        if (_autori.Count == 0) return 0;
        return _autori.Max(a => a.Id) + 1;
    }

    public Autor AddAutor(Autor autor)
    {
        autor.Id = GenerateId();
        _autori.Add(autor);
        _storage.Save(_autori);
        AutorSubject.NotifyObservers();
        return autor;
    }

    public Autor? UpdateAutor(Autor autor)
    {
        Autor? stariAutor = GetAutorById(autor.Id);
        if (stariAutor is null) return null;

        stariAutor.Ime = autor.Ime;
        stariAutor.Prezime = autor.Prezime;
        stariAutor.DatumRodjenja = autor.DatumRodjenja;
        stariAutor.AdresaId = autor.AdresaId;
        stariAutor.Telefon = autor.Telefon;
        stariAutor.Email = autor.Email;
        stariAutor.BrojLicneKarte = autor.BrojLicneKarte;
        stariAutor.GodineIskustva = autor.GodineIskustva;

        _storage.Save(_autori);
        AutorSubject.NotifyObservers();
        return stariAutor;
    }

    public Autor? RemoveAutor(int id)
    {
        Autor? autor = GetAutorById(id);
        if (autor is null) return null;

        _autorKnjigaDao.RemoveByAutor(id);  // brise veze autora sa knjigama
        _adresaDao.RemoveAdresa(autor.AdresaId); // brise adresu autora

        _autori.Remove(autor);
        _storage.Save(_autori);
        AutorSubject.NotifyObservers();
        return autor;
    }

    public Autor? GetAutorById(int id)
    {
        return _autori.Find(a => a.Id == id);
    }

    public List<Autor> GetAllAutori()
    {
        return _autori;
    }

    public void Save()
    {
        _adresaDao.Save();
        _autorKnjigaDao.Save();
        _storage.Save(_autori);
    }

    // Pretraga (8.19) VehiclesDAO
    // Where, Split, Trim, ToLower i Contains: Microsoft dok.
    public List<Autor> SearchAutori(string upit)
    {
        if (string.IsNullOrWhiteSpace(upit)) return _autori;

        string[] rijeci = upit.Split(',');
        string prezime = rijeci[0].Trim().ToLower();

        if (rijeci.Length == 1)
            return _autori.Where(a => a.Prezime.ToLower().Contains(prezime)).ToList(); // a => radi isto kao Find, samo vraca sve koji odgovaraju, a ne prvog

        string ime = rijeci[1].Trim().ToLower();
        return _autori.Where(a => a.Prezime.ToLower().Contains(prezime)
                           && a.Ime.ToLower().Contains(ime)).ToList();
    }

    // Sortiranje i paginacija (8.20), po uzoru na GetAllVehicles iz VehiclesDAO
    // Razlika: krece od rezultata pretrage, da pretraga, sortiranje i paginacija rade zajedno.
    public List<Autor> GetAutori(string upit, string sortCriteria, SortDirection sortDirection, int page, int pageSize)
    {
        IEnumerable<Autor> autori = SearchAutori(upit);

        switch (sortCriteria)
        {
            case "Ime":
                autori = autori.OrderBy(x => x.Ime);
                break;
            case "Prezime":
                autori = autori.OrderBy(x => x.Prezime);
                break;
            case "Email":
                autori = autori.OrderBy(x => x.Email);
                break;
        }

        if (sortDirection == SortDirection.Descending)
            autori = autori.Reverse();

        autori = autori.Skip((page - 1) * pageSize).Take(pageSize);

        return autori.ToList();
    }

    public int CountAutori(string upit)
    {
        return SearchAutori(upit).Count;
    }

    // autori koji su napisali bar jednu od zadatih knjiga uz pretragu po istim pravilima
    // Where, Select, Distinct i Contains: Microsoft dok.
    public List<Autor> GetAutoriZaKnjige(List<int> knjigaIds, string upit)
    {
        List<int> autorIds = _autorKnjigaDao.GetAllVeze()
            .Where(v => knjigaIds.Contains(v.KnjigaId))
            .Select(v => v.AutorId)
            .Distinct()
            .ToList();

        return SearchAutori(upit).Where(a => autorIds.Contains(a.Id)).ToList();
    }

    // 8.24 i 8.25 - autor knjige, po uzoru na VehiclesDAO
    // FirstOrDefault: microsoft dok.
    public Autor? GetAutorKnjige(int knjigaId)
    {
        AutorKnjiga? veza = _autorKnjigaDao.GetAllVeze().FirstOrDefault(v => v.KnjigaId == knjigaId);
        if (veza == null) return null;
        return GetAutorById(veza.AutorId);
    }

    public void DodajAutoraNaKnjigu(int autorId, int knjigaId)
    {
        _autorKnjigaDao.AddVeza(autorId, knjigaId);
        AutorSubject.NotifyObservers();
    }

    public void UkloniAutoraSaKnjige(int autorId, int knjigaId)
    {
        _autorKnjigaDao.RemoveVeza(autorId, knjigaId);
        AutorSubject.NotifyObservers();
    }
}