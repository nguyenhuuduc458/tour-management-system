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
    public class LocationServices : Services<Location>, ILocationServices
    {
        private static LocationServices instance;
        private LocationRepository locationRepository;

        private LocationServices() : base()
        {
            locationRepository = new LocationRepository();
        }

        public static LocationServices getInstance()
        {
            if(instance == null)
            {
                instance = new LocationServices();
            }
            return instance;
        }

        public Location getLocation(string id)
        {
            Expression<Func<Location, bool>> predicate = m => m.LocationId.Equals(id);
            var location = locationRepository.Find(predicate).FirstOrDefault();
            return location == null ? null : (Location)location;
        }

        public bool isLocationIdExist(string id)
        {
            Expression<Func<Location, bool>> predicate = m => m.LocationId.Equals(id);
            var location = locationRepository.Find(predicate);
            return location.FirstOrDefault() == null ? false : true;
        }

        public IEnumerable<Location> searchName(string text)
        {
            return locationRepository.GetAll()
                                     .Where(x => x.LocationName.ToLower().Contains(text.ToLower()))
                                     .ToList();
        }
    }
}
