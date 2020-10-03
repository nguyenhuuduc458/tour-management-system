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
using DTO.Models;

namespace BUS.Services
{
    public class TourServices : Services<Tour>, ITourServices
    {
        private static TourServices instance;
        private TourRepository tourRepository;

        private TourServices() : base()
        {
            tourRepository = new TourRepository();
        }

        public static TourServices getInstance()
        {
            if (instance == null)
            {
                instance = new TourServices();
            }
            return instance;
        }

        public IEnumerable<TourModel> getModel()
        {
            return tourRepository.getModel();
        }

    }
}
