namespace EmployeeManagement.models
{
    public class Department
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public ICollection<Employee> Employees { get; set; }

    }

    public class Employee
    {
        public int Id { get; set; }

        public string name {  get; set; }

        public string email {  get; set; }

        public DateTime DateOfJoining { get; set; }

        public int DepartmentId {  get; set; }

        public Department Department { get; set; }

        public int? ManagerId { get; set; }
        public Employee Manager { get; set; }
        public ICollection<Employee> Subordinates { get; set; }

    }
}
