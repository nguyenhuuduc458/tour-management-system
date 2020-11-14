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
    public class TourGuideWithGITRepository : Repository<TourGuideWithGIT>
    {
        public TourGuideWithGITRepository() : base() { }
        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        public List<TourGuideWithGITModel> getByTourGuideId(int id)
        {
            var result = from t in context.TourGuideWithGITs
                         join git in context.GroupInclusiveTours
                         on t.GITId equals git.Id
                         where t.TourGuideId.Equals(id)
                         select new TourGuideWithGITModel
                         {
                             Duty = t.Duty,
                             TourGuideId = t.TourGuideId,
                             GITId = t.GITId,
                             GITName = git.GITName,
                             Id = t.Id
                         };
            return result.ToList();
        }

        public IEnumerable<TourGuideWithGITModel> search(string text)
        {
            return null;
        }

        public List<TourGuideWithGIT> getGetByGITid(int id)
        {
            var result = from tg in context.TourGuideWithGITs
                         where tg.GITId == id
                         select tg;
            return result.ToList();
        }
    }
}
