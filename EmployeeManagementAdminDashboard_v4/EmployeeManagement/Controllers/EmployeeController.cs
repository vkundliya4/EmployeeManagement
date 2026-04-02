using EmployeeManagement.Interface;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{

    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        //[HttpGet]
        //public IActionResult GetAll(int pageNumber=1, int pageSize=10, string? search=null)
        //{
        //    var data= _employeeRepository.GetAll(pageNumber, pageSize, search);
        //    return Ok(data);
        //}
        [HttpGet]
        public IActionResult GetAllEmployees(int pageNumber = 1, int pageSize = 10, string? search = null)
        {
            var (employees, totalRecords) = _employeeRepository.GetAllEmployees(pageNumber, pageSize, search);

            var response = new PageResponse<Employee>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),
                Data = employees
            };

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmpById(int id)
        {
            var employee = _employeeRepository.GetEmpById(id);
            if (employee==null) 
                return NotFound();

            return Ok(employee);
        }

        [HttpPost]
        //public IActionResult AddEmployee([FromBody] Employee employee)
        //{
        //    _employeeRepository.AddEmployee(employee);
        //    return CreatedAtAction(nameof(GetEmpById), new { id = employee.Id }, employee);
        //}
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            _employeeRepository.AddEmployee(employee);
            return Created("", "Data Inserted Successfully");

        }
        [HttpPut]
        public IActionResult UpdateEmployee([FromBody] Employee employee)
        {
            _employeeRepository.UpdateEmployee(employee);
            return Ok("Data Updated Successfully");
        }
    }
}
