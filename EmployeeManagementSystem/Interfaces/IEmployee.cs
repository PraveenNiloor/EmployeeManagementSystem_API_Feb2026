using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IEmployee
    {
        public Task<List<EmployeeManageModel>> RegisteredStudentDetails();

        public Task<List<Department>> GetDepartments();
        public Task<string> SaveStudentDetails(List<EmployeeManageModel> students);
    }
}
