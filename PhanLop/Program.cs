
using BUS.Services;
using DTO;
using PhanLop.UI.CustomerUI;
using PhanLop.UI.ExpenseUI;
using PhanLop.UI.GroupInclusiveTourUI;
using PhanLop.UI.TourGuideUI;
using PhanLop.UI.TourUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanLop
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new ExpenseFRM());

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GroupInclusiveTourFRM());

            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new TourGuideFRM());

            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new CustomerFRM());
            //Application.EnableVisualStyles();

            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new TourFRM());

            //CustomerServices service = CustomerServices.getInstance();
            //IEnumerable<Customer> test = service.GetAll();

            //Customer hien = service.GetById(1);
            //Console.WriteLine(hien.FirstName);
            ////Console.WriteLine(test.ToList().ToString()); 

            //IEnumerable<Customer> test = service.searchByName("Minh");
            //foreach (Customer c in test)
            //{
            //    Console.WriteLine(c.FirstName + " " + c.LastName);
            //}

            //TourServices tourServices = TourServices.getInstance();
            ////Tour t = tourServices.GetById("TOUR01");
            //Tour t = new Tour();
            //Console.WriteLine(typeof(Tour).FullName);

        }
    }
}
