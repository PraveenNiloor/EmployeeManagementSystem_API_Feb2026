using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    [Authorize]
    public class DesignationMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public DesignationMasterController(EmployeeDbContext employeeDbContext)
        {
            _context = employeeDbContext;
        }


        [HttpGet("GetDesignations")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.Designations
                    .Include(d => d.Department) // include the related Department
                    .Select(d => new
                    {
                        d.DesignationId,
                        d.DesignationName,
                        d.DeptId,
                        DepartmentName = d.Department.DeptName // select the department name
                    })
                    .ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server Error: {ex.Message}");
            }
        }


        //[HttpGet("GetDesignations")]
        //public async Task<IActionResult> GetAll()
        //{
        //    try
        //    {
        //        var data = await (from d in _context.Designations
        //                          join dept in _context.Departments on d.DeptId equals dept.DeptId
        //                          select new
        //                          {
        //                              d.DesignationId,
        //                              d.DesignationName,
        //                              d.DeptId,
        //                              DepartmentName = dept.DeptName
        //                          }).ToListAsync();

        //        return Ok(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Server Error: {ex.Message}");
        //    }
        //}

        // =============================
        // GET: api/Designation/5
        // =============================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var designation = await _context.Designations
                                                .FirstOrDefaultAsync(x => x.DesignationId == id);

                if (designation == null)
                    return NotFound("Designation not found.");

                return Ok(designation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =============================
        // GET: api/Designation/filter/2
        // Filter By DeptId
        // =============================
        [HttpGet("filter/{deptId}")]
        public async Task<IActionResult> GetByDepartment(int deptId)
        {
            try
            {
                var data = await _context.Designations
                                         .Where(x => x.DeptId == deptId)
                                         .ToListAsync();

                if (!data.Any())
                    return NotFound("No records found for this Department.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =============================
        // POST: api/Designation
        // =============================
        [HttpPost("AddDesignation")]
        public async Task<IActionResult> Create([FromBody] Designation model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _context.Designations.AddAsync(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById),
                    new { id = model.DesignationId },
                    model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // =============================
        // PUT: api/Designation/5
        // =============================
        [HttpPut("UpdateDesignation/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Designation model)
        {
            var existing = await _context.Designations.FindAsync(id);
            if (existing == null) return NotFound();

            existing.DesignationName = model.DesignationName;
            existing.DeptId = model.DeptId;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Updated successfully" });
        }

        // =============================
        // DELETE: api/Designation/5
        // =============================
        [HttpDelete("DeleteDesignation/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var designation = await _context.Designations
                                                .FirstOrDefaultAsync(x => x.DesignationId == id);

                if (designation == null)
                    return NotFound("Designation not found.");

                _context.Designations.Remove(designation);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
