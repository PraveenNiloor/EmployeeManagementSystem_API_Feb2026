using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class EmployeeMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmployeeMasterController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // GET ALL (Search + Sort + Pagination)
        // Example:
        // api/EmployeeManage?search=raj&sortBy=name&sortOrder=asc&pageNumber=1&pageSize=5
        // =====================================================
        [HttpGet("getAllEmployees")]
        public async Task<IActionResult> GetAll(
      string? search,
      string? sortBy = "EmpId",
      string? sortOrder = "asc",
      int pageNumber = 1,
      int pageSize = 10)
        {
            try
            {
                // -------------------------------------------------------
                // Join Employee -> Designation -> Department
                // -------------------------------------------------------
                var query = from e in _context.Employees
                            join d in _context.Designations on e.DesignationId equals d.DesignationId
                            join dept in _context.Departments on d.DeptId equals dept.DeptId
                            select new
                            {
                                e.EmpId,
                                e.Name,
                                e.Email,
                                e.MobileNo,
                                e.AltMobileNo,
                                e.City,
                                e.State,
                                e.Pincode,
                                e.Address,
                                e.role,
                                e.CreatedDate,
                                e.ModifiedDate,
                                DesignationName = d.DesignationName,
                                DepartmentName = dept.DeptName
                            };

                // 🔎 Search Filter
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(e =>
                        e.Name.Contains(search) ||
                        e.Email.Contains(search) ||
                        e.MobileNo.Contains(search) ||
                        e.DesignationName.Contains(search) ||
                        e.DepartmentName.Contains(search));
                }

                // 🔃 Sorting
                switch (sortBy?.ToLower())
                {
                    case "name":
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(e => e.Name)
                            : query.OrderBy(e => e.Name);
                        break;

                    case "email":
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(e => e.Email)
                            : query.OrderBy(e => e.Email);
                        break;

                    case "designationname":
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(e => e.DesignationName)
                            : query.OrderBy(e => e.DesignationName);
                        break;

                    case "departmentname":
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(e => e.DepartmentName)
                            : query.OrderBy(e => e.DepartmentName);
                        break;

                    default:
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(e => e.EmpId)
                            : query.OrderBy(e => e.EmpId);
                        break;
                }

                // 📄 Pagination
                var totalRecords = await query.CountAsync();

                var data = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server Error: {ex.Message}");
            }
        }

        // =====================================================
        // GET BY ID
        // =====================================================
        [HttpGet("getEmployeebyId/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var employee = await _context.Employees
                                             .Include(e => e.Designation)
                                             .FirstOrDefaultAsync(e => e.EmpId == id);

                if (employee == null)
                    return NotFound("Employee not found.");

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =====================================================
        // FILTER BY DESIGNATION
        // api/EmployeeManage/filter/3
        // =====================================================
        [HttpGet("filterBy-designation/{designationId}")]
        public async Task<IActionResult> FilterByDesignation(int designationId)
        {
            try
            {
                var data = await _context.Employees
                                         .Where(e => e.DesignationId == designationId)
                                         .Include(e => e.Designation)
                                         .ToListAsync();

                if (!data.Any())
                    return NotFound("No Employees found for this designation.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =====================================================
        // CREATE (Unique Email & Mobile)
        // =====================================================
        [HttpPost("save-employee")]
        public async Task<IActionResult> Create([FromBody] Employee model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Unique Email Check
                if (await _context.Employees
                    .AnyAsync(e => e.Email.ToLower() == model.Email.ToLower()))
                    return Conflict("Email already exists.");

                // Unique Mobile Check
                if (await _context.Employees
                    .AnyAsync(e => e.MobileNo == model.MobileNo))
                    return Conflict("Mobile number already exists.");

                model.CreatedDate = DateTime.Now;
                model.ModifiedDate = DateTime.Now;

                await _context.Employees.AddAsync(model);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Employee created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =====================================================
        // UPDATE
        // =====================================================
        [HttpPut("update-employee/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee model)
        {
            try
            {
                if (id != model.EmpId)
                    return BadRequest("ID mismatch.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existing = await _context.Employees
                                             .FirstOrDefaultAsync(e => e.EmpId == id);

                if (existing == null)
                    return NotFound("Employee not found.");

                // Unique Email Check (exclude current record)
                if (await _context.Employees
                    .AnyAsync(e => e.Email.ToLower() == model.Email.ToLower()
                                   && e.EmpId != id))
                    return Conflict("Email already exists.");

                // Unique Mobile Check
                if (await _context.Employees
                    .AnyAsync(e => e.MobileNo == model.MobileNo
                                   && e.EmpId != id))
                    return Conflict("Mobile number already exists.");

                existing.Name = model.Name;
                existing.MobileNo = model.MobileNo;
                existing.Email = model.Email;
                existing.City = model.City;
                existing.State = model.State;
                existing.Pincode = model.Pincode;
                existing.AltMobileNo = model.AltMobileNo;
                existing.Address = model.Address;
                existing.DesignationId = model.DesignationId;
                existing.role = model.role;
                existing.ModifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Employee Updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =====================================================
        // DELETE
        // =====================================================
        [HttpDelete("delete-employee/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var employee = await _context.Employees
                                             .FirstOrDefaultAsync(e => e.EmpId == id);

                if (employee == null)
                    return NotFound("Employee not found.");

                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Employee Deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Email.ToLower() == model.Email.ToLower()  && e.MobileNo == model.MobileNo);

                if (user == null)
                    return Unauthorized("Invalid email or password.");

                // Simple password check (Plain text - Not recommended for production)
              

                return Ok(new
                {
                    message = "Login successful",
                    UserId = user.EmpId,
                    Name = user.Name,
                    Email = user.Email,
                    MobileNo = user.MobileNo,
                    Role = user.role,
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
    // Fix the type mismatch issue by ensuring the correct type is used in the DbSet definition.
    // Update the EmployeeDbContext class to use the correct type for the Employees DbSet.

    //public class EmployeeDbContext : DbContext
    //{
    //    public DbSet<Employee> Employees { get; set; } // Change 'Employeemange' to 'Employee'
    //    public DbSet<Department> Departments { get; set; }
    //    public DbSet<Designation> Designations { get; set; }
    //}
    // "DBcon": "Server=DESKTOP-DJ7T418\\SQLEXPRESS;Database=DEVDB;Trusted_connection=true;TrustServerCertificate=true;"

}
