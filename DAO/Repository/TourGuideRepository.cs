using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class TourGuideRepository : Repository<TourGuide>
    {
        public TourGuideRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        //public bool isICNumberExists(string icNumber)
        //{
        //    if (context.TourGuides.Where(t => t.ICNumber.Equals(icNumber)) == null)
        //        return false;
        //    return true;
        //}

    }
}
