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
    public class TourTypeServices : Services<TourType>, ITourTypeServices
    {
        private static TourTypeServices instance;
        private TourTypeRepository tourTypeRepository;

        private TourTypeServices() : base()
        {
            tourTypeRepository = new TourTypeRepository();
        }

        public static TourTypeServices getInstance()
        {
            if(instance == null)
            {
                instance = new TourTypeServices();
            }
            return instance;
        }

        public IEnumerable<TourType> searchName(string request)
        {
            return tourTypeRepository.GetAll()
                                     .Where(x => x.TourTypeName.ToUpper().Contains(request.ToUpper())
                                     || x.TourTypeId.ToUpper().Contains(request.ToUpper())).ToList();
        }
    }
}
