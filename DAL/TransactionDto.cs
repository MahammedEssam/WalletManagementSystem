namespace Presentation_Layer.Dtos
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public int SenderWalletId { get; set; }
        public int ReceiverWalletId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
