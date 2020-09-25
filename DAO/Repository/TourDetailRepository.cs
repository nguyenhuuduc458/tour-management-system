using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class TourDetailRepository : Repository<TourDetail>, ITourDetailRepository
    {
        public TourDetailRepository() : base() { }
        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }


    }
}
