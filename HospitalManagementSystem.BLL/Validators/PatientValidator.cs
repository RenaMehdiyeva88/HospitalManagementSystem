using HospitalManagementSystem.BLL.DTOs;

namespace HospitalManagementSystem.BLL.Validators
{
    public static class PatientValidator
    {
        public static Dictionary<string, string[]> Validate(CreatePatientDto dto)
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                errors["FirstName"] = ["First name is required."];
            else if (dto.FirstName.Length > 100)
                errors["FirstName"] = ["First name cannot exceed 100 characters."];

            if (string.IsNullOrWhiteSpace(dto.LastName))
                errors["LastName"] = ["Last name is required."];
            else if (dto.LastName.Length > 100)
                errors["LastName"] = ["Last name cannot exceed 100 characters."];

            if (string.IsNullOrWhiteSpace(dto.Email))
                errors["Email"] = ["Email is required."];
            else if (!dto.Email.Contains('@'))
                errors["Email"] = ["Invalid email address."];

            if (string.IsNullOrWhiteSpace(dto.Phone))
                errors["Phone"] = ["Phone number is required."];

            if (dto.DateOfBirth > DateTime.Today)
                errors["DateOfBirth"] = ["Date of birth cannot be in the future."];

            if (dto.DateOfBirth < DateTime.Today.AddYears(-150))
                errors["DateOfBirth"] = ["Invalid date of birth."];

            if (string.IsNullOrWhiteSpace(dto.Gender))
                errors["Gender"] = ["Gender is required."];

            return errors;
        }
    }
}
