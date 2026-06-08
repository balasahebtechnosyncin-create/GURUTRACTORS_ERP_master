namespace TECHNOSYNCERP.Models
{
    public class Messaging
    {
    }
    public class TransactionViewModel
    {
        public string PlanName { get; set; }
        public string MenuName { get; set; }
        public int Debits { get; set; }
        public decimal Balance { get; set; }
        public string Username { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
