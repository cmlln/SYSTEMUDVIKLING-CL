using Himmelbar.Models;
using Himmelbar.Repositories;

namespace Himmelbar.Services
{
    public class EmployeeService
    {
        private readonly EmployeeRepo employeeRepo;

        public EmployeeService(EmployeeRepo employeeRepo)
        {
            this.employeeRepo = employeeRepo;
        }

        public EmployeeProfile? GetEmployeeProfileById(int employeeId)
        {
            return employeeRepo.ReadEmployeeProfile(employeeId);
        }

        public List<EmployeeDirectoryEntry> GetEmployeesForAdmin()
        {
            return employeeRepo.ReadEmployeesForAdmin();
        }
    }
}
