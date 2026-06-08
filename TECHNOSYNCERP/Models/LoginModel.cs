namespace TECHNOSYNCERP.Models
{
    public class LoginModel
    {
        public string User { get; set; }
        public string Password { get; set; }
    }
    public class UserModel
    {
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }
        public string Plan { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string CompName { get; set; }
        public string ParentUserID { get; set; }
        public string UpiId { get; set; }
        public string BranchPin { get; set; }
        public string BranchId { get; set; }
        public string CounterId { get; set; }
        public string CheckStatus { get; set; }
        public string CheckInId { get; set; }
        public string CreatedBy { get; set; }
        public string ProfileImage { get; set; }
        public string CompanyLogo { get; set; }
    }
    public class AuthModel
    {
        public List<Dictionary<string, string>> MenuAuth { get; set; }
        public List<Dictionary<string, string>> BtnAuth { get; set; }
    }
}
