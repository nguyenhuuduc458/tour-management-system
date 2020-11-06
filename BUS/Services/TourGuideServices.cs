using BUS.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Linq.Expressions;
//using DAO.UnitOfWork;
using DAO.Repository;
using DAO.Interface;

namespace BUS.Services
{ 
    public class TourGuideServices : Services<TourGuide>, ITourGuideServices
    {
        private static TourGuideServices instance;
        private TourGuideRepository TourGuideRepository;

        private TourGuideServices() : base()
        {
            TourGuideRepository = new TourGuideRepository();
        }

        public static TourGuideServices getInstance()
        {
            if(instance == null)
            {
                instance = new TourGuideServices();
            }
            return instance;
        }

        public bool isICNumberExists(String icNumber)
        {
            Expression<Func<TourGuide, bool>> predicate = m => m.ICNumber.Equals(icNumber);
            var tourGuide = TourGuideRepository.Find(predicate);
            return tourGuide.FirstOrDefault() == null ? false : true;
        }

        public List<TourGuide> search(String request)
        {
            return TourGuideRepository.GetAll()
                                      .Where(x => (x.TourGuideId.ToLower().Contains(request.ToLower()) 
                                      || x.LastName.ToLower().Contains(request.ToLower())
                                      || x.FirstName.ToLower().Contains(request.ToLower())))
                                      .ToList();
        }

    }
}
