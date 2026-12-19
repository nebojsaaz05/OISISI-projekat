using System;
using System.Collections.Generic;
using System.Text;
using Sajam_knjiga.Core.Model;
using Sajam_knjiga.Core.Storage;

namespace Sajam_knjiga.Core.DAO;

public class IzdavacAutorDAO
{
    private readonly List<IzdavacAutor> _veze;
    private readonly Storage<IzdavacAutor> _storage;

    public IzdavacAutorDAO()
    {
        _storage = new Storage<IzdavacAutor>("IzdavacAutor.txt");
        _veze = _storage.Load();
    }

    public void AddVeza(int izdavacId, int autorId)
    {
        // ista veza se ne upisuje dva puta
        bool postoji = _veze.Any(v => v.IzdavacId == izdavacId && v.AutorId == autorId);
        if (postoji) return;

        _veze.Add(new IzdavacAutor(izdavacId, autorId));
        _storage.Save(_veze);
    }

    public void RemoveVeza(int izdavacId, int autorId)
    {
        _veze.RemoveAll(v => v.IzdavacId == izdavacId && v.AutorId == autorId);
        _storage.Save(_veze);
    }

    public void RemoveByIzdavac(int izdavacId)
    {
        _veze.RemoveAll(v => v.IzdavacId == izdavacId);
        _storage.Save(_veze);
    }
    // brise sve veze knjige - koristi se pri brisanju knjige
    public void RemoveByAutor(int autorId)
    {
        _veze.RemoveAll(v => v.AutorId == autorId);
        _storage.Save(_veze);
    }

    public List<IzdavacAutor> GetAllVeze()
    {
        return _veze;
    }

    public void Save()
    {
        _storage.Save(_veze);
    }
}
