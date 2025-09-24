namespace EmployeeManagement.Models
{
    // Request DTO - for creating/updating employee
    public class EmployeeRequestDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfJoining { get; set; }
        public int DepartmentId { get; set; }
        public int? ManagerId { get; set; }
    }


    public class EmployeeResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfJoining { get; set; }

       
        public string DepartmentName { get; set; }

        
        public string ManagerName { get; set; }
    }
}
