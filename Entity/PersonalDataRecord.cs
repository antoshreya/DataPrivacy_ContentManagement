
namespace DataPrivacyConsentManagement.Entity
{
    public class PersonalDataRecord
    {
        private int _recordID;
        private int _principalID;
        private int _categoryID;
        private int _policyID;
        private string? _recordDescription;
        private DateTime _createdAt;
        private DateTime _retentionEndDate;
        private bool _isErased;

        public int RecordID
        {
            get { return _recordID; }
            set { _recordID = value; }
        }

        public int PrincipalID
        {
            get { return _principalID; }
            set { _principalID = value; }
        }

        public int CategoryID
        {
            get { return _categoryID; }
            set { _categoryID = value; }
        }

        public int PolicyID
        {
            get { return _policyID; }
            set { _policyID = value; }
        }

        public string? RecordDescription
        {
            get { return _recordDescription; }
            set { _recordDescription = value; }
        }

        public DateTime CreatedAt
        {
            get { return _createdAt; }
            set { _createdAt = value; }
        }

        public DateTime RetentionEndDate
        {
            get { return _retentionEndDate; }
            set { _retentionEndDate = value; }
        }

        public bool IsErased
        {
            get { return _isErased; }
            set { _isErased = value; }
        }

        public PersonalDataRecord()
        {
        }

        public PersonalDataRecord(
            int recordID,
            int principalID,
            int categoryID,
            int policyID,
            string? recordDescription,
            DateTime createdAt,
            DateTime retentionEndDate,
            bool isErased)
        {
            _recordID = recordID;
            _principalID = principalID;
            _categoryID = categoryID;
            _policyID = policyID;
            _recordDescription = recordDescription;
            _createdAt = createdAt;
            _retentionEndDate = retentionEndDate;
            _isErased = isErased;
        }
    }
}
