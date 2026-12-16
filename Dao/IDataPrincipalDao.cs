
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IDataPrincipalDao
    {
        int AddPrincipal(DataPrincipal principal);

        DataPrincipal? GetPrincipalById(int principalID);

        List<DataPrincipal> GetAllPrincipals();
    }
}
