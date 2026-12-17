
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Exception;

namespace DataPrivacyConsentManagement.Service
{
    public class RightsRequestService : IRightsRequestService
    {
        private readonly IRightsRequestDao _rightsRequestDao;
        private readonly IPersonalDataRecordDao _personalDataRecordDao;
        private readonly IRetentionPolicyDao _retentionPolicyDao;
        private readonly IDataPrincipalDao _dataPrincipalDao;

        public RightsRequestService(
            IRightsRequestDao rightsRequestDao,
            IPersonalDataRecordDao personalDataRecordDao,
            IRetentionPolicyDao retentionPolicyDao,
            IDataPrincipalDao dataPrincipalDao)
        {
            _rightsRequestDao = rightsRequestDao;
            _personalDataRecordDao = personalDataRecordDao;
            _retentionPolicyDao = retentionPolicyDao;
            _dataPrincipalDao = dataPrincipalDao;
        }

        public int SubmitRequest(int principalID, string requestType)
        {
            if (principalID <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            DataPrincipal? principal =
                _dataPrincipalDao.GetPrincipalById(principalID);

            if (principal == null)
            {
                throw new PrincipalNotFoundException(
                    "Data Principal was not found.");
            }

            if (requestType != "Access" && requestType != "Erasure")
            {
                throw new BusinessRuleViolationException(
                    "Request type must be Access or Erasure.");
            }

            RightsRequest request = new RightsRequest(
                0,
                principalID,
                requestType,
                "Received",
                DateTime.Now,
                DateTime.Now.AddDays(30),
                null,
                null
            );

            return _rightsRequestDao.AddRightsRequest(request);
        }

        public RightsRequest? GetRequestById(int requestID)
        {
            if (requestID <= 0)
            {
                throw new ArgumentException(
                    "Request ID must be greater than zero.");
            }

            return _rightsRequestDao.GetRequestById(requestID);
        }

        public List<RightsRequest> GetRequestsByPrincipalId(int principalID)
        {
            if (principalID <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            return _rightsRequestDao.GetRequestsByPrincipalId(principalID);
        }

        public List<RightsRequest> GetAllRequests()
        {
            return _rightsRequestDao.GetAllRequests();
        }

        public void UpdateRequestStatus(int requestID, string requestStatus)
        {
            UpdateRequestStatus(requestID, requestStatus, null);
        }

        public void UpdateRequestStatus(
            int requestID,
            string requestStatus,
            string? rejectionReason)
        {
            if (requestID <= 0)
            {
                throw new ArgumentException(
                    "Request ID must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(requestStatus))
            {
                throw new BusinessRuleViolationException(
                    "Invalid request status.");
            }

            string[] allowedStatuses =
            {
                "Received",
                "InProgress",
                "Completed",
                "Rejected",
                "Escalated"
            };

            string trimmedStatus = requestStatus.Trim();
            string? canonicalStatus = null;

            foreach (string allowedStatus in allowedStatuses)
            {
                if (string.Equals(
                    allowedStatus,
                    trimmedStatus,
                    StringComparison.OrdinalIgnoreCase))
                {
                    canonicalStatus = allowedStatus;
                    break;
                }
            }

            if (canonicalStatus == null)
            {
                throw new BusinessRuleViolationException(
                    "Invalid request status.");
            }

            RightsRequest? request =
                _rightsRequestDao.GetRequestById(requestID);

            if (request == null)
            {
                throw new RightsRequestNotFoundException(
                    "Rights request was not found.");
            }

            if (request.RequestStatus == "Completed" ||
                request.RequestStatus == "Rejected")
            {
                throw new BusinessRuleViolationException(
                    "Completed or Rejected rights requests cannot be modified.");
            }

            string? normalizedRejectionReason = null;

            if (canonicalStatus == "Rejected")
            {
                if (string.IsNullOrWhiteSpace(rejectionReason))
                {
                    throw new BusinessRuleViolationException(
                        "Rejection reason is required when rejecting a rights request.");
                }

                normalizedRejectionReason = rejectionReason.Trim();
            }

            DateTime? completedAt = null;

            if (canonicalStatus == "Completed")
            {
                completedAt = DateTime.Now;
            }

            bool updated = _rightsRequestDao.UpdateRequestStatus(
                requestID,
                canonicalStatus,
                completedAt,
                normalizedRejectionReason
            );

            if (!updated)
            {
                throw new BusinessRuleViolationException(
                    "Request status could not be updated.");
            }
        }

        public void ProcessOverdueRequests()
        {
            List<RightsRequest> requests =
                _rightsRequestDao.GetAllRequests();

            foreach (RightsRequest request in requests)
            {
                if ((request.RequestStatus == "Received" ||
                     request.RequestStatus == "InProgress") &&
                    request.DueDate < DateTime.Now)
                {
                    _rightsRequestDao.UpdateRequestStatus(
                        request.RequestID,
                        "Escalated",
                        null,
                        null
                    );
                }
            }
        }

        public void ProcessErasureRequest(int requestID)
        {
            if (requestID <= 0)
            {
                throw new ArgumentException(
                    "Request ID must be greater than zero.");
            }

            RightsRequest? request =
                _rightsRequestDao.GetRequestById(requestID);

            if (request == null)
            {
                throw new RightsRequestNotFoundException(
                    "Rights request was not found.");
            }

            if (request.RequestType != "Erasure")
            {
                throw new BusinessRuleViolationException(
                    "This request is not an Erasure request.");
            }

            if (request.RequestStatus != "Received" &&
                request.RequestStatus != "InProgress" &&
                request.RequestStatus != "Escalated")
            {
                throw new BusinessRuleViolationException(
                    "Only Received, InProgress, or Escalated requests can be processed.");
            }

            List<PersonalDataRecord> records =
                _personalDataRecordDao.GetRecordsByPrincipalId(
                    request.PrincipalID);

            // First check all records for legal retention.
            foreach (PersonalDataRecord record in records)
            {
                if (record.IsErased)
                {
                    continue;
                }

                RetentionPolicy? policy =
                    _retentionPolicyDao.GetPolicyById(record.PolicyID);

                if (policy == null)
                {
                    throw new BusinessRuleViolationException(
                        "Retention policy was not found.");
                }

                if (policy.LegalRetentionRequired)
                {
                    string reason =
                        "Erasure rejected because one or more personal data records must be retained for legal reasons.";

                    bool rejected = _rightsRequestDao.UpdateRequestStatus(
                        requestID,
                        "Rejected",
                        null,
                        reason
                    );

                    if (!rejected)
                    {
                        throw new BusinessRuleViolationException(
                            "Erasure request could not be rejected.");
                    }

                    return;
                }
            }

            // Erase records only after all legal checks pass.
            foreach (PersonalDataRecord record in records)
            {
                if (!record.IsErased)
                {
                    bool erased =
                        _personalDataRecordDao.MarkRecordAsErased(
                            record.RecordID);

                    if (!erased)
                    {
                        throw new BusinessRuleViolationException(
                            "A personal data record could not be erased.");
                    }
                }
            }

            bool completed = _rightsRequestDao.UpdateRequestStatus(
                requestID,
                "Completed",
                DateTime.Now,
                null
            );

            if (!completed)
            {
                throw new BusinessRuleViolationException(
                    "Erasure request could not be completed.");
            }
        }
    }
}
