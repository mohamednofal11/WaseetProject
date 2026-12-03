using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaseetProject.BLL.ViewModels.DashboardViewModel
{
    public  class Notifications
    {
        public int id { get; set; }

        public List<String> Maseges { get; set; } = new List<String>();


    }
}
