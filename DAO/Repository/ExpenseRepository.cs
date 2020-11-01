using DAO.Interface;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Repository
{
    public class ExpenseRepository : Repository<Expense>
    {
        public ExpenseRepository() : base() { }

        public TourManagementEntities context
        {
            get { return Context as TourManagementEntities; }
        }
        public IEnumerable<Expense> GetByGITId(string gitId)
        {
            var result = from e in context.Expenses
                         where e.GITId == gitId
                         select e;
            return result.ToList();
        }
    }
}
