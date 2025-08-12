using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO.UsersDto;


namespace Infinity_Bank.Repository.AdminRepository
{
    public class AdminRepo:IAdminRepo
    {
        private readonly BankDbContext _dbContext;


        public AdminRepo(BankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<string> ApproveUser(int userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);

            if (user == null)
                throw new Exception("User not found.");

            if (user.IsApproved)
                return "User is already approved.";

            user.IsApproved = true;
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();

            return "User approved successfully.";
        }
       //WORKINGG
        //public async Task<ActionResult<User>> CreateUser(UserDto userDto)
        //{
        //    // (hash password before saving, validate input, etc.)
        //    var user = new User
        //    {
        //        FullName = userDto.FullName,
        //        Email = userDto.Email,
        //        Password = userDto.Password, 
        //        PhoneNumber = userDto.PhoneNumber,
        //        Address = userDto.Address,
        //      Roles = userDto.Roles,
        //        Gender = userDto.Gender,
        //        DateOfBirth = (DateTime)userDto.DateOfBirth,
        //        IsApproved = userDto.IsApproved,
        //        IsDeleted = false
        //    };
        //    // Set roles
          
        //    _dbContext.Users.Add(user);
        //    await _dbContext.SaveChangesAsync();
            
        //}

    }
}
