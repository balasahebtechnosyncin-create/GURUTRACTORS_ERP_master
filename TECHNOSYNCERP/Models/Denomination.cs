namespace TECHNOSYNCERP.Models
{
    public class Denomination
    {

    }
    public class DenominationHead
    {
        public int DenoHId { get; set; }
        public int? UserID { get; set; }
        public string? UserName { get; set; }
        public int? CounterId { get; set; }
        public string CounterName { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }

        public string? LoginType { get; set; }

        public decimal? OpeningBalance { get; set; }
        public decimal? ClosingBalance { get; set; }

        public string? OpeningRemark { get; set; }
        public string? ClosingRemark { get; set; }

        public decimal? TOTALAMT { get; set; }

        public string? CreatedByUId { get; set; }
        public string? CreatedByUName { get; set; }
        public DateTime? CreatedDate { get; set; }

        public string? UpdatedByUId { get; set; }
        public string? UpdatedByUName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? CheckInId { get; set; }
        public List<DenominationRow>? Rows { get; set; } = new List<DenominationRow>();
    }
    public class DenominationRow
    {
        public int ID { get; set; }
        public string CounterID { get; set; }
        public string BranchID { get; set; }

        public int? DenoHId { get; set; }
        public int? DenoId { get; set; }

        public string? Currency { get; set; }
        public decimal? Denomination { get; set; }
        public int? DenoCount { get; set; }
        public decimal? TOTAL { get; set; }

        public string? CreatedByUId { get; set; }
        public string? CreatedByUName { get; set; }
        public DateTime? CreatedDate { get; set; }

        public string? UpdatedByUId { get; set; }
        public string? UpdatedByUName { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
