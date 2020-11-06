using DAO.Interface;
using DTO;
using DTO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class TourDetailRepository : Repository<TourDetail>
    {
        public TourDetailRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        public IEnumerable<TourDetailModel> getTDByTourId(int id)
        {
            var result = from td in context.TourDetails
                         join l in context.Locations
                         on td.LocationId equals l.Id
                         where td.TourId.Equals(id)
                         select new TourDetailModel
                         {
                             LocationName = l.LocationName,
                             Id = td.Id,
                             TourId = td.TourId.ToString(),
                             OrderNumber = td.OrderNumber,
                             LocationId = td.LocationId.ToString()
                         };
            return result;
        }

    }
}
