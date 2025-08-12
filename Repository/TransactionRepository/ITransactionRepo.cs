using Infinity_Bank.Models.DTO;

namespace Infinity_Bank.Repository.TransactionRepository
{
    public interface ITransactionRepo
    {
        Task Transfer(TransferRequestDto request, int currentUserId);

        public Task<string> Deposit(DepositDto dto);

        public  Task<string> Withdraw(WithdrawDto dto);
    }
}
