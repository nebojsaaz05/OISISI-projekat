using System;
using System.Collections.Generic;
using System.Text;
using Sajam_knjiga.Core.Model;
using Sajam_knjiga.Core.Observer;
using Sajam_knjiga.Core.Storage;


namespace Sajam_knjiga.Core.DAO;

public class IzdavacDAO
{
    private readonly List<Izdavac> _izdavaci;
    private readonly Storage<Izdavac> _storage;
    // private readonly AutorDAO _autorDao; Verovatno ce trebati zbog sefa izdavaca
    private readonly IzdavacAutorDAO _izdavacAutorDao;
    private readonly IzdavacKnjigaDAO _izdavacKnjigaDao;

    public IzdavacDAO(IzdavacAutorDAO izdavacAutorDao, IzdavacKnjigaDAO izdavacKnjigaDao)
    {
        _izdavacAutorDao = izdavacAutorDao;
        _izdavacKnjigaDao = izdavacKnjigaDao;
        _storage = new Storage<Izdavac>("izdavac.txt");
        _izdavaci = _storage.Load();
    }

    private int GenerateId()
    {
        if (_izdavaci.Count == 0) return 0;
        return _izdavaci.Max(k => k.Id) + 1;
    }

    public Izdavac AddIzdavac(Izdavac izdavac)
    {
        izdavac.Id = GenerateId();
        _izdavaci.Add(izdavac);
        _storage.Save(_izdavaci);
        return izdavac;
    }

    public Izdavac? UpdateIzdavac(Izdavac izdavac)
    {
        Izdavac? stariIzdavac = GetIzdavacById(izdavac.Id);
        if (stariIzdavac is null) return null;

        stariIzdavac.Naziv = izdavac.Naziv;
        stariIzdavac.Sifra = izdavac.Sifra;
        stariIzdavac.SefIzdavacaId = izdavac.SefIzdavacaId;

        _storage.Save(_izdavaci);
        return stariIzdavac;
    }

    public Izdavac? RemoveIzdavac(int id)
    {
        Izdavac? izdavac = GetIzdavacById(id);
        if (izdavac is null) return null;

        _izdavacKnjigaDao.RemoveByKnjiga(id); // brise veze knjige sa autorima
        _izdavacAutorDao.RemoveByIzdavac(id);  // brise knjigu sa liste zelja posetilaca

        _izdavaci.Remove(izdavac);
        _storage.Save(_izdavaci);
        return izdavac;
    }

    public Izdavac? GetIzdavacById(int id)
    {
        return _izdavaci.Find(i => i.Id == id);
    }

    public List<Izdavac> GetAllIzdavaci()
    {
        return _izdavaci;
    }

    public void Save()
    {
        _izdavacKnjigaDao.Save();
        _izdavacAutorDao.Save();
        _storage.Save(_izdavaci);
    }
}
