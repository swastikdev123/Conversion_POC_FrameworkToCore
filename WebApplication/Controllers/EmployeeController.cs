using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;


namespace WebApplication.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        private static List<Employee> employees = new List<Employee>();

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(string Name, string Email, string Department)
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Department))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            var emp = new Employee
            {
                Id = employees.Count + 1,
                Name = Name,
                Email = Email,
                Department = Department
            };

            employees.Add(emp);
            return RedirectToAction("List");
        }

        public ActionResult List()
        {
            ViewBag.Employees = employees;
            return View();
        }
    }
}