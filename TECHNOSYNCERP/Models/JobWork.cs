namespace TECHNOSYNCERP.Models
{
    public class JobWork
    {
    }
    public class JOBWORKIN
    {
        public JOBWORKINHEAD header { get; set; }
        public JOBWORKINITEM[] lines { get; set; }
    }
    public class JOBWORKINHEAD
    {
        public string DocEntry { get; set; }
        public string Docnum { get; set; }
        public string DocStatus { get; set; }
        public string PostingDate { get; set; }
        public string DeliveryDate { get; set; }
        public string DocumentDate { get; set; }
        public string ProcessID { get; set; }
        public string FYearId { get; set; }
        public string RefNo { get; set; }
        public string Remarks { get; set; }
        public string LedgerID { get; set; }
        public string LedgerCode { get; set; }
        public string LedgerName { get; set; }
        public string AddID { get; set; }
        public string AddressId { get; set; }
        public string PONo { get; set; }
        public string VehicleNo { get; set; }
        public string TransMode { get; set; }
        public string VendorCode { get; set; }
        public decimal TotalWeight { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal GSTTotal { get; set; }
        public decimal NETTotal { get; set; }
        public decimal TotalAftBillDisc { get; set; }
        public decimal DisPer { get; set; }
        public decimal DisAmount { get; set; }
        public decimal Rounding { get; set; }


        public string? UpdatedByUName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CretedByUId { get; set; }
        public string? UpdatedByUId { get; set; }
        public string? CretedByUName { get; set; }
    }
    public class JOBWORKINITEM
    {
        public string ID { get; set; }
        public int LineNum { get; set; }
        public string DocEntry { get; set; }
        public string? ItemID { get; set; }
        public string? EanCode { get; set; }
        public string? Status { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public decimal Quantity { get; set; }
        public decimal OpenQuantity { get; set; }
        public decimal ItemCost { get; set; }
        public decimal UnitePrice { get; set; }
        public decimal DisPer { get; set; }
        public decimal DisAmount { get; set; }
        public decimal TaxableAmt { get; set; }
        public decimal AftBillDisc { get; set; }
        public string TaxCodeId { get; set; }
        public string TaxCode { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal CGSTAmt { get; set; }
        public decimal CGSTRate { get; set; }
        public decimal SGSTAmt { get; set; }
        public decimal SGSTRate { get; set; }
        public decimal IGSTAmt { get; set; }
        public decimal IGSTRate { get; set; }
        public decimal UTGSTAmt { get; set; }
        public decimal UTGSTRate { get; set; }
        public decimal Weight1 { get; set; }
        public string? UOMID { get; set; }
        public string? UOMCode { get; set; }
        public string HSNID { get; set; }
        public string? HSNCode { get; set; }
        public string WHSID { get; set; }
        public string? WhsCode { get; set; }
        public string? StockInWhs { get; set; }
        public string? AcctCode { get; set; }
        public string? Remarks { get; set; }
        public string? UpdatedByUName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CretedByUId { get; set; }
        public string? UpdatedByUId { get; set; }
        public string? CretedByUName { get; set; }

    }
    public class JOBWORKOUT
    {
        public JOBWORKOUTHEAD header { get; set; }
        public JOBWORKOUTITEM[] lines { get; set; }
    }
    public class JOBWORKOUTHEAD
    {
        public string DocEntry { get; set; }
        public string Docnum { get; set; }
        public string DocStatus { get; set; }
        public string PostingDate { get; set; }
        public string DeliveryDate { get; set; }
        public string DocumentDate { get; set; }
        public string ProcessID { get; set; }
        public string FYearId { get; set; }
        public string RefNo { get; set; }
        public string Remarks { get; set; }
        public string LedgerID { get; set; }
        public string LedgerCode { get; set; }
        public string LedgerName { get; set; }
        public string AddID { get; set; }
        public string AddressId { get; set; }
        public string PONo { get; set; }
        public string VehicleNo { get; set; }
        public string TransMode { get; set; }
        public string VendorCode { get; set; }
        public decimal TotalWeight { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal GSTTotal { get; set; }
        public decimal NETTotal { get; set; }
        public decimal TotalAftBillDisc { get; set; }
        public decimal DisPer { get; set; }
        public decimal DisAmount { get; set; }
        public decimal Rounding { get; set; }


        public string? UpdatedByUName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CretedByUId { get; set; }
        public string? UpdatedByUId { get; set; }
        public string? CretedByUName { get; set; }
    }
    public class JOBWORKOUTITEM
    {
        public string ID { get; set; }
        public int LineNum { get; set; }
        public string DocEntry { get; set; }
        public string? ItemID { get; set; }
        public string? EanCode { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public decimal Quantity { get; set; }
        public decimal OpenQuantity { get; set; }
        public decimal BaseQuantity { get; set; }

        public decimal ItemCost { get; set; }
        public decimal UnitePrice { get; set; }
        public decimal DisPer { get; set; }
        public decimal DisAmount { get; set; }
        public decimal TaxableAmt { get; set; }
        public decimal AftBillDisc { get; set; }
        public string TaxCodeId { get; set; }
        public string TaxCode { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }

        public string? Status { get; set; }
        public string? BaseObjType { get; set; }
        public string? BaseDocEntry { get; set; }
        public string? BaseLine { get; set; }

        public decimal CGSTAmt { get; set; }
        public decimal CGSTRate { get; set; }
        public decimal SGSTAmt { get; set; }
        public decimal SGSTRate { get; set; }
        public decimal IGSTAmt { get; set; }
        public decimal IGSTRate { get; set; }
        public decimal UTGSTAmt { get; set; }
        public decimal UTGSTRate { get; set; }
        public decimal Weight1 { get; set; }
        public string? UOMID { get; set; }
        public string? UOMCode { get; set; }
        public string HSNID { get; set; }
        public string? HSNCode { get; set; }
        public string WHSID { get; set; }
        public string? WhsCode { get; set; }
        public string? StockInWhs { get; set; }
        public string? AcctCode { get; set; }
        public string? Remarks { get; set; }
        public string? UpdatedByUName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CretedByUId { get; set; }
        public string? UpdatedByUId { get; set; }
        public string? CretedByUName { get; set; }

    }
}
