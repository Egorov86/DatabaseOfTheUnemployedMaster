using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication10.Data.Entities;
using WebApplication10.Services;
using WebApplication10.Services.Implementations;

namespace WebApplication10.Controllers
{
    //[Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public IActionResult AddNewEmployee()
        {
            //CheckAuthentication();
            return View(); 
        }
        [HttpPost]
        public IActionResult SaveNewEmployee(Employee newEmployee)
        {
            try
            {
                _employeeService.CreateEmployee(newEmployee);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ae)
            {
                ModelState.AddModelError("", ae.Message);
                return View(nameof(AddNewEmployee), newEmployee);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Ошибка: {ex.Message}");
                return View(nameof(AddNewEmployee), newEmployee);
            }
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetById([FromRoute] int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Employee? employee = _employeeService.GetEmployeeById((int)id);

            if (employee == null)
                return RedirectToAction("Index");

            return View(employee);
        }

        public IActionResult DeleteEmployee([FromRoute] int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            _employeeService.DeleteEmployeeById((int)id);

            return RedirectToAction("Index");
        }
        public IActionResult UpdateEmployee([FromRoute] int id, [FromBody] Employee updatedEmployee)
        {
            try
            {
                var existingEmployee = _employeeService.GetEmployeeById(id);

                if (existingEmployee == null)
                {
                    return NotFound(); 
                }


                updatedEmployee.Id = id; 
                _employeeService.UpdateEmployee(updatedEmployee);

                return Ok(new { message = $"Данные работника успешно обновлены." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        public IActionResult EditEmployee(int id, Employee updatedEmployee)
        {
            try
            {
                var existingEmployee = _employeeService.GetEmployeeById(id);

                if (existingEmployee == null)
                {
                    return NotFound(); 
                }


                updatedEmployee.Id = id;
                _employeeService.UpdateEmployee(updatedEmployee);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(nameof(GetById), updatedEmployee); 
            }
        }
        [HttpGet]
        public IActionResult Index(string? sortOrder = null)
        {
            IList<Employee> employees = _employeeService.GetEmployees();


            if (sortOrder == "lastname_asc")
            {
                employees = employees.OrderBy(e => e.LastName).ToList();
            }
            else if (sortOrder == "lastname_desc")
            {
                employees = employees.OrderByDescending(e => e.LastName).ToList();
            }

            ViewData["SortOrder"] = sortOrder;
            return View(employees);
        }        

    }
}
