using DAO.Interface;
using DTO;
using DTO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class GroupInclusiveTourRepository : Repository<GroupInclusiveTour>
    {
        public GroupInclusiveTourRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
        public bool isGITIDExist(string gitID)
        {
            var result = from g in context.GroupInclusiveTours
                         where g.GITId == gitID
                         select g;
            if (result.Count() == 0) return false;
            return true;
        }
        public IEnumerable<GroupInclusiveTour> SearchByName(string name)
        {
            var result = from git in context.GroupInclusiveTours
                         where git.GITId.Contains(name) || git.GITName.Contains(name)
                         select git;
            return result.ToList();
        }
        public IEnumerable<GITModel> SearchModelByName(string name)
        {
            var result = from git in context.GroupInclusiveTours
                         join t in context.Tours
                         on git.TourId equals t.Id
                         where git.GITId.Contains(name) || git.GITName.Contains(name)
                         select new GITModel
                         {
                             TourName = t.TourName,
                             Id = git.Id,
                             GITId = git.GITId,
                             GITName = git.GITName,
                             TourId = git.TourId,
                             EndDate = git.EndDate,
                             StartDate = git.StartDate,
                             TourIdName = t.TourId
                         };
            return result.ToList();
        }
        public IEnumerable<GITModel> getModel()
        {
            var result = from git in context.GroupInclusiveTours
                         join t in context.Tours
                         on git.TourId equals t.Id
                         select new GITModel
                         {
                             TourName = t.TourName,
                             Id = git.Id,
                             GITId = git.GITId,
                             GITName = git.GITName,
                             TourId = git.TourId,
                             EndDate = git.EndDate,
                             StartDate = git.StartDate,
                             TourIdName = t.TourId
                         };
            return result.ToList();
        }

        public IEnumerable<GroupInclusiveTour> GetByTourId(int tourId)
        {
            var results = from g in context.GroupInclusiveTours
                          where g.TourId == tourId
                          select g;
            return results;
        }

        public IEnumerable<GroupInclusiveTour> getFromTo(DateTime start, DateTime end)
        {
            var results = from git in context.GroupInclusiveTours
                          where git.StartDate >= start && git.EndDate <= end
                          select git;
            return results;
        }
    }
}
