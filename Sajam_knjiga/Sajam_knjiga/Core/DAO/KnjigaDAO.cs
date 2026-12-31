using Sajam_knjiga.Core.Model;
using Sajam_knjiga.Core.Storage;
using Sajam_knjiga.Core.Observer;

namespace Sajam_knjiga.Core.DAO;

/*
 * Po uzoru na VehiclesDAO iz CRUDExample (vjezbe)
 * Klasa za pristup podacima o knjigama (Data Access Object).
 * Pruza metode za dodavanje, izmjenu, brisanje i pregled knjiga.
 * Pri brisanju knjige brise i njene veze sa autorima.
 * Koristi Storage za ucitavanje i cuvanje u fajl knjige.txt.
 */
public class KnjigaDAO
{
    private readonly List<Knjiga> _knjige;
    private readonly Storage<Knjiga> _storage;
    private readonly AutorKnjigaDAO _autorKnjigaDao;
    public Subject KnjigaSubject { get; } = new();
    private readonly PosetilacKnjigaDAO _listaZeljaDao;
    private readonly PosetilacKnjigaDAO _kupovineDao;

    public KnjigaDAO(AutorKnjigaDAO autorKnjigaDao, PosetilacKnjigaDAO listaZeljaDao, PosetilacKnjigaDAO kupovineDao) // kad brisem knjigu moram obrisati i njene veze sa autorima
    {
        _autorKnjigaDao = autorKnjigaDao;
        _listaZeljaDao = listaZeljaDao;
        _kupovineDao = kupovineDao;
        _storage = new Storage<Knjiga>("knjige.txt");
        _knjige = _storage.Load();
    }

    // vraca sljedeci slobodan ID (najveci postojeci + 1)
    private int GenerateId()
    {
        if (_knjige.Count == 0) return 0;
        return _knjige.Max(k => k.Id) + 1;
    }

    public Knjiga AddKnjiga(Knjiga knjiga)
    {
        knjiga.Id = GenerateId();
        _knjige.Add(knjiga);
        _storage.Save(_knjige);
        KnjigaSubject.NotifyObservers();
        return knjiga;
    }

    public Knjiga? UpdateKnjiga(Knjiga knjiga)
    {
        Knjiga? staraKnjiga = GetKnjigaById(knjiga.Id);
        if (staraKnjiga is null) return null;

        staraKnjiga.Isbn = knjiga.Isbn;
        staraKnjiga.Naziv = knjiga.Naziv;
        staraKnjiga.Zanr = knjiga.Zanr;
        staraKnjiga.GodinaIzdanja = knjiga.GodinaIzdanja;
        staraKnjiga.Cena = knjiga.Cena;
        staraKnjiga.BrojStrana = knjiga.BrojStrana;
        staraKnjiga.IzdavacId = knjiga.IzdavacId;

        _storage.Save(_knjige);
        KnjigaSubject.NotifyObservers();
        return staraKnjiga;
    }

    //Pri brisanju knjige brise i njene veze sa autorima, listama zelja i kupovinama
    public Knjiga? RemoveKnjiga(int id)
    {
        Knjiga? knjiga = GetKnjigaById(id);
        if (knjiga is null) return null;

        _autorKnjigaDao.RemoveByKnjiga(id); // brise veze knjige sa autorima
        _listaZeljaDao.RemoveByKnjiga(id);  // brise knjigu sa liste zelja posetilaca
        _kupovineDao.RemoveByKnjiga(id);    // brise knjigu iz kupovina posetilaca

        _knjige.Remove(knjiga);
        _storage.Save(_knjige);
        KnjigaSubject.NotifyObservers();
        return knjiga;
    }

    public Knjiga? GetKnjigaById(int id)
    {
        return _knjige.Find(k => k.Id == id);
    }

    public List<Knjiga> GetAllKnjige()
    {
        return _knjige;
    }

    public void Save()
    {
        _storage.Save(_knjige);
    }

    // Pretraga (8.19) VehiclesDAO
    // Where, Split, Trim, ToLower i Contains: Microsoft dok.
    public List<Knjiga> SearchKnjige(string upit)
    {
        if (string.IsNullOrWhiteSpace(upit)) return _knjige;

        string tekst = upit.Trim().ToLower();

        return _knjige.Where(k => k.Naziv.ToLower().Contains(tekst)
                                || k.Isbn.ToLower().Contains(tekst)).ToList();
    }

    // Sortiranje i paginacija (8.20), po uzoru na GetAllVehicles iz VehiclesDAO (vjezbe 1-3).
    // Razlika: krece od rezultata pretrage, da pretraga, sortiranje i paginacija rade zajedno.
    public List<Knjiga> GetKnjige(string upit, string sortCriteria, SortDirection sortDirection, int page, int pageSize)
    {
        IEnumerable<Knjiga> knjige = SearchKnjige(upit);

        switch (sortCriteria)
        {
            case "Isbn":
                knjige = knjige.OrderBy(x => x.Isbn);
                break;
            case "Naziv":
                knjige = knjige.OrderBy(x => x.Naziv);
                break;
            case "Cena":
                knjige = knjige.OrderBy(x => x.Cena);
                break;
            case "GodinaIzdanja":
                knjige = knjige.OrderBy(x => x.GodinaIzdanja);
                break;
            case "Zanr":
                knjige = knjige.OrderBy(x => x.Zanr);
                break;
        }

        if (sortDirection == SortDirection.Descending)
            knjige = knjige.Reverse();

        knjige = knjige.Skip((page - 1) * pageSize).Take(pageSize);

        return knjige.ToList();
    }

    public int CountKnjige(string upit)
    {
        return SearchKnjige(upit).Count;
    }
}