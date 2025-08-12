namespace Infinity_Bank.Models.DTO.UsersDto
{
    public class RegisterUserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }     
        public DateTime DateOfBirth { get; set; } 
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }

        public List<string> Roles { get; set; } = new List<string> { "Customer" };
    }

}
