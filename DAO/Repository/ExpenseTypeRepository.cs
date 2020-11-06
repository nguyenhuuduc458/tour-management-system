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
        public int GetIdFromName(string name)
        {
            var result = from e in context.ExpenseTypes
                         where e.ExpenseTypeName == name
                         select e;
            return result.Single().Id;
        }
        public string GetTypeIdFromName(string name)
        {
            var result = from e in context.ExpenseTypes
                         where e.ExpenseTypeName == name
                         select e;
            return result.Single().ExpenseTypeId;
        }
    }
}
