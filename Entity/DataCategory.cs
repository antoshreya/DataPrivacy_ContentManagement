
namespace DataPrivacyConsentManagement.Entity
{
    public class DataCategory
    {
        private int _categoryID;
        private string _categoryName = string.Empty;
        private string? _description;

        public int CategoryID
        {
            get { return _categoryID; }
            set { _categoryID = value; }
        }

        public string CategoryName
        {
            get { return _categoryName; }
            set { _categoryName = value; }
        }

        public string? Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public DataCategory()
        {
        }

        public DataCategory(
            int categoryID,
            string categoryName,
            string? description)
        {
            _categoryID = categoryID;
            _categoryName = categoryName;
            _description = description;
        }
    }
}
