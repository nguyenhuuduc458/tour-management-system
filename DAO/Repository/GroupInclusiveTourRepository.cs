using DAO.Interface;
using DTO;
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
                         where git.GITName.Contains(name)
                         select git;
            return result.ToList();
        }
    }
}
