
namespace DataPrivacyConsentManagement.Entity
{
    public class RightsRequest
    {
        private int _requestID;
        private int _principalID;
        private string _requestType = string.Empty;
        private string _requestStatus = string.Empty;
        private DateTime _requestedAt;
        private DateTime _dueDate;
        private DateTime? _completedAt;
        private string? _rejectionReason;

        public int RequestID
        {
            get { return _requestID; }
            set { _requestID = value; }
        }

        public int PrincipalID
        {
            get { return _principalID; }
            set { _principalID = value; }
        }

        public string RequestType
        {
            get { return _requestType; }
            set { _requestType = value; }
        }

        public string RequestStatus
        {
            get { return _requestStatus; }
            set { _requestStatus = value; }
        }

        public DateTime RequestedAt
        {
            get { return _requestedAt; }
            set { _requestedAt = value; }
        }

        public DateTime DueDate
        {
            get { return _dueDate; }
            set { _dueDate = value; }
        }

        public DateTime? CompletedAt
        {
            get { return _completedAt; }
            set { _completedAt = value; }
        }

        public string? RejectionReason
        {
            get { return _rejectionReason; }
            set { _rejectionReason = value; }
        }

        public RightsRequest()
        {
        }

        public RightsRequest(
            int requestID,
            int principalID,
            string requestType,
            string requestStatus,
            DateTime requestedAt,
            DateTime dueDate,
            DateTime? completedAt,
            string? rejectionReason)
        {
            _requestID = requestID;
            _principalID = principalID;
            _requestType = requestType;
            _requestStatus = requestStatus;
            _requestedAt = requestedAt;
            _dueDate = dueDate;
            _completedAt = completedAt;
            _rejectionReason = rejectionReason;
        }
    }
}
