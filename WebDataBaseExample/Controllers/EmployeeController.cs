using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebDataBaseExample.Models;

namespace WebDataBaseExample.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: EmployeeController
        public ActionResult Index()
        {
            List<Employee> emps = Employee.GetAllEmp();
            return View(emps);
        }

        // GET: EmployeeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: EmployeeController/Create
        public ActionResult Create()
        {
            return View();//"Display the View associated with this Create method."
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Employee obj, IFormCollection collection)
        {
            try
            {

                Employee.Create(obj);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                {
                    ViewBag.Message = ex.Message;
                    return View();
                }
            }
        }

        // GET: EmployeeController/Edit/5
        public ActionResult Edit(int Id)
        {
             Employee obj=Employee.GetSingleEmp(Id);

            return View(obj);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Employee obj)
        {
            try
            {
                Employee.Update(obj);
                return RedirectToAction(nameof(Index));
            }
            catch(Exception e)
            {
                ViewBag.mess = e.Message;
                return View();
            }
        }

        // GET: EmployeeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
