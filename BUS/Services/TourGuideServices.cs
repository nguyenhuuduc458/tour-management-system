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
        private ITourGuideRepository TourGuideRepository;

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
    }
}
