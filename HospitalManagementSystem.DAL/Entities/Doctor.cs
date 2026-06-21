namespace HospitalManagementSystem.DAL.Entities
{
    public class Doctor : BaseEntity
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public string LicenseNumber { get; set; } = null!;
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
