namespace Infinity_Bank.Repository.AdminRepository
{
    public interface IAdminRepo
    {
        Task<string> ApproveUser(int userId);


    }
}
