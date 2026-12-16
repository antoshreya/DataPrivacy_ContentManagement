
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IDataPrincipalService
    {
        int RegisterPrincipal(DataPrincipal principal);

        DataPrincipal? GetPrincipalById(int principalID);

        List<DataPrincipal> GetAllPrincipals();
    }
}
