using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class TourTypeRepository : Repository<TourType>
    {
        public TourTypeRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }

        public TourType GetById(string id)
        {
            Expression<Func<TourType, bool>> predicate = m => m.TourTypeId.Equals(id);
            var tourType = context.TourTypes.Where(predicate).FirstOrDefault();
            return tourType == null ? null : tourType; 
        }
    }
}
