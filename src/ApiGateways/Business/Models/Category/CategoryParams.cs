namespace Business.Models.Category
{
    public class CategoryParams
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
    }
}
