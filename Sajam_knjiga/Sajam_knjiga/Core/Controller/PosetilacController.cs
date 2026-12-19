using System;
using System.Collections.Generic;
using System.Text;
using Sajam_knjiga.Core.DAO;
using Sajam_knjiga.Core.Model;
using Sajam_knjiga.Core.Observer;

namespace Sajam_knjiga.Core.Controller
{
    public class PosetilacController
    {
        private readonly PosetilacDAO _posetilacDao;
        private readonly AdresaDAO _adresaDao;

        public PosetilacController(PosetilacDAO posetilacDAO, AdresaDAO adresaDao)
        {
            _posetilacDao = posetilacDAO;
            _adresaDao = adresaDao;
        }

        public List<Posetilac> GetAllPosetioci()
        {
            return _posetilacDao.GetAllPosetioci();
        }

        public Posetilac? GetPosetilacById(int id)
        {
            return _posetilacDao.GetPosetilacById(id);
        }

        public void Add(Posetilac posetilac, Adresa adresa)
        {
            _adresaDao.AddAdresa(adresa);
            posetilac.AdresaId = adresa.Id;
            posetilac.Adresa = adresa;
            _posetilacDao.AddPosetilac(posetilac);
            
        }

        public void Update(Posetilac posetilac, Adresa adresa)
        {
            _adresaDao.UpdateAdresa(adresa);
            _posetilacDao.UpdatePosetilac(posetilac);
        }

        public void Delete(int posetilacId)
        {
            _posetilacDao.RemovePosetilac(posetilacId);
        }

        public void Subscribe(IObserver observer)
        {
            _posetilacDao.PosetilacSubject.Subscribe(observer);
        }

        public void Save()
        {
            _posetilacDao.Save();
        }
    }
}
