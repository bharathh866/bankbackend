namespace Infinity_Bank.Models.DTO
{
    public class CreateUserDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }    // as per your requirement, no hashing
        public List<string> Roles { get; set; } = new List<string> { "Customer" };
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsApproved { get; set; } = false;
    }
}
