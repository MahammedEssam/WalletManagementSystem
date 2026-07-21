using DAL;
using DAL.Interfaces;
using DAL.Repositories;
using Presentation_Layer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class WalletService
    {
        private readonly IWalletRepository _walletRepository;
        public WalletService(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public bool CreateWallet(Wallet wallet)
        {
            if (wallet == null) return false;
            if (wallet.Balance < 0) return false;
            
            return _walletRepository.AddWallet(wallet);
        }

        public List<Wallet> GetAll()
        {
            return _walletRepository.GetAllWallets();
        }

        public Wallet GetById(int id)
        {
            return _walletRepository.GetWalletById(id);
        }

        public bool TransferMoney(int senderId, int receiverId, decimal amount)
        {
            if (amount <= 0) return false;

            if (senderId == receiverId) return false;

            return _walletRepository.TransferMoney(senderId, receiverId, amount);
        }

        public List<TransactionDto> GetTransactionsByWalletId (int walletId)
        {
            if (walletId <= 0) return new List<TransactionDto>();
            return _walletRepository.GetWalletTransactions(walletId);
        }
    }
}
