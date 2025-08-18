namespace Infinity_Bank.Models.DTO
{
    public class UpdateUserDto
    {
        public int UserId { get; set; }  // for identifying which user to update
        public string FullName { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsApproved { get; set; }
    }
}
