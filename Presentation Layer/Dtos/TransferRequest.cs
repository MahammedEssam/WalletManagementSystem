namespace Presentation_Layer.Dtos
{
    public class TransferRequest
    {
        public int SenderId { set; get; }
        public int ReceiverId { set; get; }
        public decimal Amount { set; get; }
    }
}
