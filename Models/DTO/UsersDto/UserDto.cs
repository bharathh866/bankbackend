namespace Infinity_Bank.Models.DTO.UsersDto
{
    public class UserDto
    {

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }   // Only set for new or changed password
        public List<string> Roles { get; set; } = new List<string>();
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsApproved { get; set; }
    }
}
