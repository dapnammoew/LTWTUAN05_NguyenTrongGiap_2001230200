using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Bai1.Models;

namespace Bai1.ViewModels
{
    public class DepartmentViewModel
    {
        public Department Department {  get; set; }
        public List<Employee> Employees { get; set; }
    }
}