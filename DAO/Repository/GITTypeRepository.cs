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
    public class GITTypeRepository : Repository<GITType>
    {
        public GITTypeRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
        public int GetIdFromName(string name)
        {
            var result = from g in context.GITTypes
                         where g.GITTypeId.Equals(name)
                         select g;
            return result.FirstOrDefault().Id;
        }
        public GITType GetById(string id)
        {
            Expression<Func<GITType, bool>> predicate = m => m.GITTypeId.Equals(id);
            var gitType = context.GITTypes.Where(predicate).FirstOrDefault();
            return gitType == null ? null : gitType; 
        }
    }
}
