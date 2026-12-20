using BusinessObjects;

namespace DataObjects
{
    public interface ISaladDao
    {
        void SaveSaladReport(Salad salad, string filePath);
        void SaveSaladPdfReport(Salad salad, string filePath);
    }
}