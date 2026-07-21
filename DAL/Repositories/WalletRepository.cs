using DAL.Interfaces;
using Microsoft.Data.SqlClient;
using Presentation_Layer.Dtos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private readonly string _connectionString;
        public WalletRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public bool AddWallet(Wallet wallet)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_AddWallet", connection))
                {
                    try
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@CustomerName", wallet.CustomerName);
                        cmd.Parameters.AddWithValue("@Balance", wallet.Balance);
                        cmd.Parameters.AddWithValue("@Currency", wallet.Currency);
                        cmd.Parameters.AddWithValue("@CreatedAt", wallet.CreatedAt);

                        var isSuccessParam = cmd.Parameters.Add("@IsSuccess", System.Data.SqlDbType.Bit);
                        isSuccessParam.Direction = ParameterDirection.Output;

                        connection.Open();
                        cmd.ExecuteNonQuery();

                        return (bool)isSuccessParam.Value;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }

        public List<Wallet> GetAllWallets()
        {
            List<Wallet> Wallets = new List<Wallet>();

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetAllWallets", connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Wallets.Add(new Wallet
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                CustomerName = reader["CustomerName"].ToString(),
                                Balance = Convert.ToDecimal(reader["Balance"]),
                                Currency = reader["Currency"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            });
                        }
                    }
                }
            }
            return Wallets;
        }

        public Wallet GetWalletById(int id)
        {
            Wallet? Wallet = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("SP_GetWalletById", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ID", id);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Wallet = new Wallet();
                            Wallet.Id = Convert.ToInt32(reader["Id"]);
                            Wallet.CustomerName = reader["CustomerName"].ToString();
                            Wallet.Balance = Convert.ToDecimal(reader["Balance"]);
                            Wallet.Currency = reader["Currency"].ToString();
                            Wallet.CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
                        }
                    }
                }
            }
            return Wallet;
        }

        public bool TransferMoney(int senderId, int receiverId, decimal amount)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_TransferMoney", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SenderId", senderId);
                    cmd.Parameters.AddWithValue("@ReceiverId", receiverId);
                    cmd.Parameters.AddWithValue("@Amount", amount);

                    var isSuccessParam = cmd.Parameters.Add("@IsSuccess", SqlDbType.Bit);
                    isSuccessParam.Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    return (bool)isSuccessParam.Value;
                }
            }
        }

        public List<TransactionDto> GetWalletTransactions(int walletId)
        {
            List<TransactionDto> transactions = new List<TransactionDto>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetWalletTransactions", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@WalletId", walletId);

                    connection.Open();
                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            transactions.Add(new TransactionDto
                            {
                                Id = (int)reader["Id"],
                                SenderWalletId = (int)reader["SenderWalletId"],
                                ReceiverWalletId = (int)reader["ReceiverWalletId"],
                                Amount = (decimal)reader["Amount"],
                                TransactionDate = (DateTime)reader["TransactionDate"]
                            });
                        }
                    }
                }
            }
            return transactions;
        }
    }
}
