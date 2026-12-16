
namespace DataPrivacyConsentManagement.Entity
{
    public class PurposeDataCategory
    {
        private int _purposeID;
        private int _categoryID;

        public int PurposeID
        {
            get { return _purposeID; }
            set { _purposeID = value; }
        }

        public int CategoryID
        {
            get { return _categoryID; }
            set { _categoryID = value; }
        }

        public PurposeDataCategory()
        {
        }

        public PurposeDataCategory(int purposeID, int categoryID)
        {
            _purposeID = purposeID;
            _categoryID = categoryID;
        }
    }
}
