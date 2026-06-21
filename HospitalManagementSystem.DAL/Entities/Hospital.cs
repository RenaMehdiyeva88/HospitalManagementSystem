namespace HospitalManagementSystem.DAL.Entities
{
    public class Hospital : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;

        // Navigation properties
        public ICollection<Department> Departments { get; set; } = new List<Department>();
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
