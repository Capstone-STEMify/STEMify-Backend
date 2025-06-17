namespace Resource.Domain.Enums
{
    public enum SectionStatus
    {
        Draft = 0, // Not finalized.
        Published = 1, // Live and available for learners.
        Archived = 2, // No longer available to new learners, but record kept.
        Deleted = 3, // Permanently removed from the system, no record kept.
    }
}
