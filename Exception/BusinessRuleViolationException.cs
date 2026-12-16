
namespace DataPrivacyConsentManagement.Exception
{
    public class BusinessRuleViolationException : DataPrivacyException
    {
        public BusinessRuleViolationException(string message)
            : base(message)
        {
        }
    }
}
