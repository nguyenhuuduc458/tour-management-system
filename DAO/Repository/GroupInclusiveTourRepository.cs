using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class GroupInclusiveTourRepository : Repository<GroupInclusiveTour>, IGroupInclusiveTourRepository
    {
        public GroupInclusiveTourRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
    }
}
