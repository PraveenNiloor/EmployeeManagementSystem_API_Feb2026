using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    [Authorize]
    public class DepartmentMasterController : ControllerBase
    {
        private readonly EmployeeDbContext employeeDbContext;

        public DepartmentMasterController(EmployeeDbContext employeeDbContext)
        {
            this.employeeDbContext = employeeDbContext;
        }

        [HttpGet("GetDepartments")]
        public IActionResult GetDepartments()
        {
            var departments = employeeDbContext.Departments.ToList();
            return Ok(departments);
        }
        [HttpPost("AddDepartment")]
        public IActionResult AddnewDepartment([FromBody] Department department)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid data",
                        errors = ModelState
                    });

                var exists = employeeDbContext.Departments
                    .Any(d => d.DeptName.ToLower() == department.DeptName.ToLower());

                if (exists)
                    return Conflict(new
                    {
                        success = false,
                        message = "Department already exists."
                    });

                employeeDbContext.Departments.Add(department);
                employeeDbContext.SaveChanges();

                return Ok(new
                {
                    success = true,
                    message = "Department added successfully.",
                    data = department
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Server Error",
                    error = ex.Message
                });
            }
        }


        [HttpPost("UpdateDepartment")]
        public IActionResult UpdateDepartment([FromBody] Department department)
        {
            var existingDepartment = employeeDbContext.Departments.Find(department.DeptId);

            if (existingDepartment == null)
            {
                return NotFound(new { message = "Department not found" });
            }

            existingDepartment.DeptName = department.DeptName;
            employeeDbContext.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "Department updated successfully",
                data = existingDepartment
            });
        }

        [HttpPost("DeleteDepartment")]
        public IActionResult DeleteDepartment([FromQuery] int deptId)
        {
            var existingDepartment = employeeDbContext.Departments.Find(deptId);

            if (existingDepartment == null)
            {
                return NotFound(new { message = "Department not found" });
            }

            employeeDbContext.Departments.Remove(existingDepartment);
            employeeDbContext.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "Department deleted successfully"
            });
        }
    }
}
