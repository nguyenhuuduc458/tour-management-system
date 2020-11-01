using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class ExpenseTypeRepository : Repository<ExpenseType>
    {
        public ExpenseTypeRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
        public string GetIdFromName(string id)
        {
            var result = from e in context.ExpenseTypes
                         where e.ExpenseTypeName == id
                         select e;
            return result.Single().ExpenseTypeId;
        }
    }
}
