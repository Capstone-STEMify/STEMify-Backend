namespace Resource.Domain.Enums
{
    public enum LessonStatus
    {
        Draft = 0, // In progress.
        Published = 1, // Live and available for learners.
        Archived = 2, // No longer available to new learners, but record kept.
        Deleted = 3, // Permanently removed from the system, no record kept.
        InReview = 5, // Submitted for admin/moderator review.
        Rejected = 6, // Rejected during review process.
    }
}
