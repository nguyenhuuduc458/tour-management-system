//using DAO.Interface;
//using DAO.Repository;
//using DTO;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DAO.UnitOfWork
//{
//    public class UnitOfWork
//    {
//        private readonly TourManagementEntities context = new TourManagementEntities();
//        public UnitOfWork(TourManagementEntities context)
//        {
//            this.context = context;
//            Customers = new CustomerRepository(context);
//        }

//        public CustomerRepository Customers { get; private set; }
//        public ExpenseRepository Expenses { get; private set; }
//        public ExpenseTypeRepository ExpenseTypes { get; private set; }
//        public GITDetailRepository GitDetails { get; private set; }
//        public GroupInclusiveTourRepository GroupInclusiveTours { get; private set; }
//        public CustomerRepository Customers { get; private set; }
//        public CustomerRepository Customers { get; private set; }
//        public CustomerRepository Customers { get; private set; }
//        public CustomerRepository Customers { get; private set; }
//        public CustomerRepository Customers { get; private set; }

//        public int Complete()
//        {
//            return context.SaveChanges();
//        }

//        public void Dispose()
//        {
//            context.Dispose();
//        }
//    }
//}
