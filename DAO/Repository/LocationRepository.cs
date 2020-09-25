using DAO.Interface;
using DAO.Repository;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAO.Repository
{
    public class LocationRepository : Repository<Location>, ILocationRepository
    {
        public LocationRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
    }
}
