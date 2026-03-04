using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Dapper;
using EmployeeManagementSystem.Interfaces;
using Microsoft.AspNetCore.Cors;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    [Authorize]
    public class EmployeeManageController : ControllerBase
    {

        private readonly IDbConnection _db;
        public EmployeeManageController(IConfiguration config)
        {
            _db = new SqlConnection(config.GetConnectionString("DBcon"));
        }


        [HttpGet("get-employeeDetails")]
        //[AllowAnonymous]
        //[Authorize]
        public async Task<List<Employee>> RegisteredStudentDetails()
        {
            using (var connection = _db)
            {
                connection.Open();
                Task<IEnumerable<Employee>> task = connection.QueryAsync<Employee>(
                    "[dbo].[usp_GetStudentData]",
                    commandType: CommandType.StoredProcedure
                );
                var employees = await task;

                return employees.ToList();
            }
        }
        [HttpPost("save-employee")]
        [AllowAnonymous]
        public async Task<string> SaveStudentDetails([FromBody] List<Employee> students)

        {
            string json = JsonConvert.SerializeObject(students);
            var par = new DynamicParameters();
            par.Add("@inputjson", json, DbType.String, ParameterDirection.Input);

            using (var connection = _db)
            {
                connection.Open();
                var res = await connection.QueryFirstAsync<string>(
                    "[dbo].[usp_SaveStudentData]", par, null, 0,
                    commandType: CommandType.StoredProcedure);

                return res;
            }

        }
        [HttpGet("departmentdetails")]
        public async Task<List<Department>> GetDepartments()
        {
            using (var connection = _db)
            {
                connection.Open();
                var employees = await connection.QueryAsync<Department>(
                    "[dbo].[usp_GetDepartmentDetails]",
                    commandType: CommandType.StoredProcedure
                );

                return employees.ToList();
            }
        }
    }
}
