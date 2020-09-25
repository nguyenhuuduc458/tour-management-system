using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class TourGuideWithGITRepository : Repository<TourGuideWithGIT>, ITourGuideWithGITRepository
    {
        public TourGuideWithGITRepository() : base() { }
        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
    }
}
