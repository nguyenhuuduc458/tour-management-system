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
    public class TourDetailServices : Services<TourDetail>, ITourDetailServices
    {
        private static TourDetailServices instance;
        private TourDetailRepository tourDetailRepository;

        private TourDetailServices() : base()
        {
            tourDetailRepository = new TourDetailRepository();
        }

        public static TourDetailServices getInstance()
        {
            if(instance == null)
            {
                instance = new TourDetailServices();
            }
            return instance;
        }

        public IEnumerable<TourDetailModel> getTDByTourId(string id)
        {
            return tourDetailRepository.getTDByTourId(id).ToList();
        }
    }
}
