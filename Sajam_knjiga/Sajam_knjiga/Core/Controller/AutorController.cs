using Sajam_knjiga.Core.DAO;
using Sajam_knjiga.Core.Model;
using Sajam_knjiga.Core.Observer;

namespace Sajam_knjiga.Core.Controller
{
    // Po uzoru na VehiclesController iz MVCExample (vjezbe 7).
    // Razlika: DAO-e prima kroz konstruktor umjesto da ih sam pravi,
    // jer AdresaDAO dijele autori i posetioci (jedna lista adresa u memoriji).
    public class AutorController
    {
        private readonly AutorDAO _autorDao;
        private readonly AdresaDAO _adresaDao;
        private readonly PosetilacKnjigaDAO _listaZeljaDao;


        public AutorController(AutorDAO autorDao, AdresaDAO adresaDao, PosetilacKnjigaDAO listaZeljaDao)
        {
            _autorDao = autorDao;
            _adresaDao = adresaDao;
            _listaZeljaDao = listaZeljaDao;
        }

        public List<Autor> GetAllAutori()
        {
            return _autorDao.GetAllAutori();
        }

        public Autor? GetAutorById(int id)
        {
            return _autorDao.GetAutorById(id);
        }

        public void Add(Autor autor, Adresa adresa)
        {
            _adresaDao.AddAdresa(adresa);
            autor.AdresaId = adresa.Id;
            autor.Adresa = adresa;
            _autorDao.AddAutor(autor);
        }

        public void Update(Autor autor, Adresa adresa)
        {
            _adresaDao.UpdateAdresa(adresa);
            _autorDao.UpdateAutor(autor);
        }

        public void Delete(int autorId)
        {
            _autorDao.RemoveAutor(autorId);
        }

        public void Subscribe(IObserver observer)
        {
            _autorDao.AutorSubject.Subscribe(observer);
        }

        public void Save()
        {
            _autorDao.Save();
        }

        public List<Autor> Search(string upit)
        {
            return _autorDao.SearchAutori(upit);
        }

        public List<Autor> GetAutori(string upit, string sortCriteria, SortDirection sortDirection, int page, int pageSize)
        {
            return _autorDao.GetAutori(upit, sortCriteria, sortDirection, page, pageSize);
        }

        public int CountAutori(string upit)
        {
            return _autorDao.CountAutori(upit);
        }

        // autori cije knjige posetilac ima na listi zelja
        public List<Autor> GetAutoriSaListeZelja(int posetilacId, string upit)
        {
            List<int> knjigaIds = _listaZeljaDao.GetAllVeze()
                .Where(v => v.PosetilacId == posetilacId)
                .Select(v => v.KnjigaId)
                .ToList();

            return _autorDao.GetAutoriZaKnjige(knjigaIds, upit);
        }

        public Autor? GetAutorKnjige(int knjigaId)
        {
            return _autorDao.GetAutorKnjige(knjigaId);
        }

        public void DodajAutoraNaKnjigu(int autorId, int knjigaId)
        {
            _autorDao.DodajAutoraNaKnjigu(autorId, knjigaId);
        }

        public void UkloniAutoraSaKnjige(int autorId, int knjigaId)
        {
            _autorDao.UkloniAutoraSaKnjige(autorId, knjigaId);
        }
    }
}
