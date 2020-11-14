using BUS.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Linq.Expressions;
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
        public bool isTourIdExist(string id)
        {
            Expression<Func<Tour, bool>> predicate = m => m.TourId.Equals(id);
            var result = tourRepository.Find(predicate);
            return result.FirstOrDefault() == null ? false : true;
        }
        public int GetIdFromTourId(string tourId)
        {
            return tourRepository.GetIdFromTourId(tourId);
        }
        public string GetTourIdFromId(int id)
        {
            return tourRepository.GetTourIdFromId(id);
        }
        public object searchName(string request)
        {
            return tourRepository.getModel()
                                 .Where(x => x.TourName.ToLower().Contains(request.ToLower()) 
                                 || x.TourId.ToLower().Contains(request.ToLower()));
        }

        public List<Tour> getFromTo(DateTime start, DateTime end)
        {
            return tourRepository.GetIdFromTourId(start, end);
        }
    }
}
