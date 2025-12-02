namespace Resource.Domain.Enums
{
    public enum CourseStatus
    {
        Draft = 1, // Course is being developed, not visible to learners.
        Published = 2, // Live and available for learners.
        Archived = 3, // Archived, no longer actively maintained but still accessible.
        Deleted = 4, // Course is deleted, no longer available.
    }
}
