namespace FifoPlApi.Models
{
    public enum TxnType { Buy, Sell }
    public class TransactionDto
    {
        public DateTime Date { get; set; }
        public string Product { get; set; } = string.Empty;
        public  TxnType TxnType{ get; set; }
        public int Quantity { get; set; }
        public decimal PricePerUnit { get; set; } 

    }
}
