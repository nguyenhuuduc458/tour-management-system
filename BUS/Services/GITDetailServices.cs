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
    public class GITDetailServices : Services<GITDetail>, IGITDetailServices
    {
        private static GITDetailServices instance;
        private GITDetailRepository GITDetailServicesRepository;

        private GITDetailServices() : base()
        {
            GITDetailServicesRepository = new GITDetailRepository();
        }

        public static GITDetailServices getInstance()
        {
            if(instance == null)
            {
                instance = new GITDetailServices();
            }
            return instance;
        }
    }
}
