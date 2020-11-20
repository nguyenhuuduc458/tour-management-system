using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO.Models.Statistical;

namespace DAO.Repository
{
    public class TourGuideRepository : Repository<TourGuide>
    {
        public TourGuideRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        public IEnumerable<TourGuide> getFromTo(DateTime start, DateTime end)
        {
            var results = from tg in context.TourGuides
                          join tgwg in context.TourGuideWithGITs
                          on tg.Id equals tgwg.TourGuideId
                          join g in context.GroupInclusiveTours
                          on tgwg.GITId equals g.Id
                          where g.StartDate >= start && g.EndDate <= end
                          select tg;
            return results.GroupBy(x => x.Id).Select(x => x.FirstOrDefault());
        }

        public IEnumerable<TourGuideDetailStatistical> getStatisticalModelFromToById(DateTime start, DateTime end, int tourGuideId)
        {
            var results = from tg in context.TourGuides
                          join tgwg in context.TourGuideWithGITs
                          on tg.Id equals tgwg.TourGuideId
                          join g in context.GroupInclusiveTours
                          on tgwg.GITId equals g.Id
                          where g.StartDate >= start && g.EndDate <= end
                          && tgwg.TourGuideId == tourGuideId
                          select new TourGuideDetailStatistical
                          {
                              GITName = g.GITName,
                              GITId = g.Id,
                              Duty = tgwg.Duty,
                              GITIdString = g.GITId
                          };
            return results.ToList();
        }

        //public bool isICNumberExists(string icNumber)
        //{
        //    if (context.TourGuides.Where(t => t.ICNumber.Equals(icNumber)) == null)
        //        return false;
        //    return true;
        //}

    }
}
