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
    public class GITDetaijlServicesServices : Services<GITDetail>, IGITDetailServices
    {
        private static GITDetaijlServicesServices instance;
        private IGITDetailRepository GITDetaijlServicesRepository;

        private GITDetaijlServicesServices() : base()
        {
            GITDetaijlServicesRepository = new GITDetailRepository();
        }

        public static GITDetaijlServicesServices getInstance()
        {
            if(instance == null)
            {
                instance = new GITDetaijlServicesServices();
            }
            return instance;
        }
    }
}
