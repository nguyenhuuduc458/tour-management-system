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
        private ILocationRepository locationRepository;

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
    }
}
