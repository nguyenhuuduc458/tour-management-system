using BUS.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Linq.Expressions;
//using DAO.UnitOfWork;
using DAO.Repository;
using DAO.Interface;
using BUS.Services;

namespace BUS.Services
{ 
    public class ExpenseServices : Services<Expense>, IExpenseServices
    {
        private static ExpenseServices instance;
        private ExpenseRepository expenseRepository;

        private ExpenseServices() : base()
        {
            expenseRepository = new ExpenseRepository();
        }

        public static ExpenseServices getInstance()
        {
            if(instance == null)
            {
                instance = new ExpenseServices();
            }
            return instance;
        }
        public IEnumerable<Expense> GetByGITId(string gitId)
        {
            return expenseRepository.GetByGITId(gitId);
        }
    }
}
