namespace DataPrivacyConsentManagement.Entity
{
    public class DataPrincipal
    {
        public int PrincipalID { get; set; }

        public string FullName
        {
            get;
            set => field = value;
        } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public DateTime CreatedAt { get; set; }

        public DataPrincipal()
        {
        }

        public DataPrincipal(
            int principalID,
            string fullName,
            string email,
            string? phoneNumber,
            DateTime createdAt)
        {
            PrincipalID = principalID;
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            CreatedAt = createdAt;
        }
    }
}