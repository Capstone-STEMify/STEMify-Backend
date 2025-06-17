namespace Business.Models.AgeRange
{
    public class AgeRangeCreateRequest
    {
        public string AgeRangeLabel { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
    }
}
