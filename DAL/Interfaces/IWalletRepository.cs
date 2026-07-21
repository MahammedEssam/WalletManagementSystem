using Presentation_Layer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IWalletRepository
    {
        List<Wallet> GetAllWallets();
        Wallet GetWalletById(int id);
        bool AddWallet(Wallet wallet);
        bool TransferMoney(int senderId, int receiverId, decimal amount);
        public List<TransactionDto> GetWalletTransactions(int walletId);
    }
}
