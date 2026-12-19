using System;
using System.Collections.Generic;
using System.Text;
using Sajam_knjiga.Core.Model;
using Sajam_knjiga.Core.Storage;

namespace Sajam_knjiga.Core.DAO;

public class IzdavacKnjigaDAO
{
    private readonly List<IzdavacKnjiga> _veze;
    private readonly Storage<IzdavacKnjiga> _storage;

    public IzdavacKnjigaDAO()
    {
        _storage = new Storage<IzdavacKnjiga>("IzdavacKnjiga.txt");
        _veze = _storage.Load();
    }

    public void AddVeza(int izdavacId, int knjigaId)
    {
        // ista veza se ne upisuje dva puta
        bool postoji = _veze.Any(v => v.IzdavacId == izdavacId && v.KnjigaId == knjigaId);
        if (postoji) return;

        _veze.Add(new IzdavacKnjiga(izdavacId, knjigaId));
        _storage.Save(_veze);
    }

    public void RemoveVeza(int izdavacId, int knjigaId)
    {
        _veze.RemoveAll(v => v.IzdavacId == izdavacId && v.KnjigaId == knjigaId);
        _storage.Save(_veze);
    }

    public void RemoveByIzdavac(int izdavacId)
    {
        _veze.RemoveAll(v => v.IzdavacId == izdavacId);
        _storage.Save(_veze);
    }
    // brise sve veze knjige - koristi se pri brisanju knjige
    public void RemoveByKnjiga(int knjigaId)
    {
        _veze.RemoveAll(v => v.KnjigaId == knjigaId);
        _storage.Save(_veze);
    }

    public List<IzdavacKnjiga> GetAllVeze()
    {
        return _veze;
    }

    public void Save()
    {
        _storage.Save(_veze);
    }
}