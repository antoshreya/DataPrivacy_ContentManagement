
namespace DataPrivacyConsentManagement.Exception
{
    public class ConsentNotFoundException : DataPrivacyException
    {
        public ConsentNotFoundException(string message)
            : base(message)
        {
        }
    }
}
