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
using DTO.Models;

namespace BUS.Services
{ 
    public class GITDetailServices : Services<GITDetail>, IGITDetailServices
    {
        private static GITDetailServices instance;
        private GITDetailRepository gITDetailRepository;

        private GITDetailServices() : base()
        {
            gITDetailRepository = new GITDetailRepository();
        }

        public static GITDetailServices getInstance()
        {
            if(instance == null)
            {
                instance = new GITDetailServices();
            }
            return instance;
        }
        public IEnumerable<GITDetailModel> searchCustomerIDfromGITID(int gitID, string value)
        {
            return gITDetailRepository.searchCustomerIDfromGITID(gitID, value);
        }
        public bool isExists(int gitID, int customerId)
        {
            return gITDetailRepository.isExists(gitID, customerId);
        }
        public IEnumerable<GITDetailModel> getCustomerIDfromGITID(int gitID)
        {
            return gITDetailRepository.getCustomerIDfromGITID(gitID);
        }

        public IEnumerable<GITDetail> getByGITId(int id)
        {
            return gITDetailRepository.getByGITId(id);
        }
    }
}
