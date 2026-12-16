
namespace DataPrivacyConsentManagement.Entity
{
    public class ProcessingPurpose
    {
        private int _purposeID;
        private string _purposeName = string.Empty;
        private string? _description;
        private bool _isActive = true;

        public int PurposeID
        {
            get { return _purposeID; }
            set { _purposeID = value; }
        }

        public string PurposeName
        {
            get { return _purposeName; }
            set { _purposeName = value; }
        }

        public string? Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        public ProcessingPurpose()
        {
        }

        public ProcessingPurpose(
            int purposeID,
            string purposeName,
            string? description,
            bool isActive = true)
        {
            _purposeID = purposeID;
            _purposeName = purposeName;
            _description = description;
            _isActive = isActive;
        }
    }
}
