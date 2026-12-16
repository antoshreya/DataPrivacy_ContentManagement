
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public class DataPrincipalService : IDataPrincipalService
    {
        private readonly IDataPrincipalDao _dataPrincipalDao;

        public DataPrincipalService(IDataPrincipalDao dataPrincipalDao)
        {
            _dataPrincipalDao = dataPrincipalDao;
        }

        public int RegisterPrincipal(DataPrincipal principal)
        {
            if (principal == null)
            {
                throw new ArgumentNullException(nameof(principal));
            }

            if (string.IsNullOrWhiteSpace(principal.FullName))
            {
                throw new ArgumentException("Customer name is required.");
            }

            if (string.IsNullOrWhiteSpace(principal.Email))
            {
                throw new ArgumentException("Customer email is required.");
            }

            return _dataPrincipalDao.AddPrincipal(principal);
        }

        public DataPrincipal? GetPrincipalById(int principalID)
        {
            if (principalID <= 0)
            {
                throw new ArgumentException("Customer ID must be greater than zero.");
            }

            return _dataPrincipalDao.GetPrincipalById(principalID);
        }

        public List<DataPrincipal> GetAllPrincipals()
        {
            return _dataPrincipalDao.GetAllPrincipals();
        }
    }
}
