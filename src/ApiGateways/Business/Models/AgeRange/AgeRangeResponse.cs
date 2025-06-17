namespace Business.Models.AgeRange
{
    public class AgeRangeResponse
    {
        public int Id { get; set; }
        public string AgeRangeLabel { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
    }
}
