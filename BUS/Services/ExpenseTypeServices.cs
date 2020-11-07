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
    public class ExpenseTypeServices : Services<ExpenseType>, IExpenseTypeServices
    {
        private static ExpenseTypeServices instance;
        private ExpenseTypeRepository expenseTypeRepository;

        private ExpenseTypeServices() : base()
        {
            expenseTypeRepository = new ExpenseTypeRepository();
        }

        public static ExpenseTypeServices getInstance()
        {
            if(instance == null)
            {
                instance = new ExpenseTypeServices();
            }
            return instance;
        }
        public int GetIdFromName(string name)
        {
            return expenseTypeRepository.GetIdFromName(name);
        }
        public string GetTypeIdFromName(string name)
        {
            return expenseTypeRepository.GetTypeIdFromName(name);
        }
        public IEnumerable<ExpenseType> searchName(string name)
        {
            return expenseTypeRepository.GetAll()
                                        .Where(x => x.ExpenseTypeId.ToLower().Contains(name.ToLower()) 
                                        || x.ExpenseTypeName.ToLower().Contains(name.ToLower()));
        }
    }
}
