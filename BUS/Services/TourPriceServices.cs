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
    public class TourPriceServices : Services<TourPrice>, ITourPriceServices
    {
        private static TourPriceServices instance;
        private TourPriceRepository tourPriceRepository;

        private TourPriceServices() : base()
        {
            tourPriceRepository = new TourPriceRepository();
        }

        public static TourPriceServices getInstance()
        {
            if(instance == null)
            {
                instance = new TourPriceServices();
            }
            return instance;
        }
        public override IEnumerable<TourPrice> GetAll()
        {
            return tourPriceRepository.GetAll().OrderByDescending(x => x.StartDate.Date);
        }
    }
}
