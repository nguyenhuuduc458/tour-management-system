using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class TourGuideWithGITRepository : Repository<TourGuideWithGIT>
    {
        public TourGuideWithGITRepository() : base() { }
        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        public List<TourGuideWithGIT> getByTourGuideId(String id)
        {
            var result = from t in context.TourGuideWithGITs
                         where t.TourGuideId.Equals(id)
                         select t;
            return result.ToList();
        }
    }
}
