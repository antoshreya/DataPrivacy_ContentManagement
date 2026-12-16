
namespace DataPrivacyConsentManagement.Exception
{
    public class DataPrivacyException : System.Exception
    {
        public DataPrivacyException()
        {
        }

        public DataPrivacyException(string message)
            : base(message)
        {
        }

        public DataPrivacyException(string message, System.Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
