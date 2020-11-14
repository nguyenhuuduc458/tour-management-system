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
    public class TourGuideWithGITServices : Services<TourGuideWithGIT>, ITourGuideWithGITServices
    {
        private static TourGuideWithGITServices instance;
        private TourGuideWithGITRepository tourGuideWithGITRepository;

        private TourGuideWithGITServices() : base()
        {
            tourGuideWithGITRepository = new TourGuideWithGITRepository();
        }

        public static TourGuideWithGITServices getInstance()
        {
            if(instance == null)
            {
                instance = new TourGuideWithGITServices();
            }
            return instance;
        }

        public List<TourGuideWithGITModel> getByTourGuideId(int id)
        {
            return tourGuideWithGITRepository.getByTourGuideId(id);
        }

        public IEnumerable<TourGuideWithGITModel> search(string text)
        {
            return tourGuideWithGITRepository.search(text);
        }

        public List<TourGuideWithGIT> getByGITId(int id)
        {
            return tourGuideWithGITRepository.getGetByGITid(id);
        }
    }
}
