using Sajam_knjiga.Core.DAO;
using Sajam_knjiga.Core.Model;
using Sajam_knjiga.Core.Observer;

namespace Sajam_knjiga.Core.Controller
{
    // Po uzoru na VehiclesController iz MVCExample (vjezbe 7).
    // Razlika: KnjigaDAO prima kroz konstruktor umjesto da ga sam pravi,
    // jer KnjigaDAO i AutorDAO dijele isti AutorKnjigaDAO (jedna lista veza u memoriji).
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjigaDao;

        public KnjigaController(KnjigaDAO knjigaDao)
        {
            _knjigaDao = knjigaDao;
        }

        public List<Knjiga> GetAllKnjige()
        {
            return _knjigaDao.GetAllKnjige();
        }

        public Knjiga? GetKnjigaById(int id)
        {
            return _knjigaDao.GetKnjigaById(id);
        }

        public void Add(Knjiga knjiga)
        {
            _knjigaDao.AddKnjiga(knjiga);
        }

        public void Update(Knjiga knjiga)
        {
            _knjigaDao.UpdateKnjiga(knjiga);
        }

        public void Delete(int knjigaId)
        {
            _knjigaDao.RemoveKnjiga(knjigaId);
        }

        public void Subscribe(IObserver observer)
        {
            _knjigaDao.KnjigaSubject.Subscribe(observer);
        }

        public void Save()
        {
            _knjigaDao.Save();
        }

        public List<Knjiga> Search(string upit)
        {
            return _knjigaDao.SearchKnjige(upit);
        }

        public List<Knjiga> GetKnjige(string upit, string sortCriteria, SortDirection sortDirection, int page, int pageSize)
        {
            return _knjigaDao.GetKnjige(upit, sortCriteria, sortDirection, page, pageSize);
        }

        public int CountKnjige(string upit)
        {
            return _knjigaDao.CountKnjige(upit);
        }
    }
}