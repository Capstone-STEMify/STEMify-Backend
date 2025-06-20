using System.Reflection;

namespace Resource.Domain.Constants
{
    public class AppCts
    {
        public static readonly string AbsoluteProjectPath =
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;

        /// <summary>
        /// Location of Fake Json Filepath
        /// </summary>
        public static class SeederRelativePath
        {
            public static string JsonPath = Path.Combine("Helpers", "SeedData");

            public static string CoursePath = Path.Combine(JsonPath, "courseData.json");
            public static string CategoryPath = Path.Combine(JsonPath, "categoryData.json");
            public static string AgeRangePath = Path.Combine(JsonPath, "ageRangeData.json");
            public static string SkillPath = Path.Combine(JsonPath, "skillData.json");
            public static string StandardPath = Path.Combine(JsonPath, "standardData.json");
            public static string CourseAgeRangePath = Path.Combine(
                JsonPath,
                "courseAgeRangeData.json"
            );
            public static string CourseCategoryPath = Path.Combine(
                JsonPath,
                "courseCategoryData.json"
            );
            public static string CourseSkillPath = Path.Combine(JsonPath, "courseSkillData.json");
            public static string CourseStandardPath = Path.Combine(JsonPath, "courseStandardData.json");
            public static string LessonPath = Path.Combine(JsonPath, "lessonData.json");
            public static string SectionPath = Path.Combine(JsonPath, "sectionData.json");
            public static string ContentPath = Path.Combine(JsonPath, "contentData.json");
            public static string QuizPath = Path.Combine(JsonPath, "quizData.json");
            public static string QuestionPath = Path.Combine(JsonPath, "questionData.json");
            public static string AnswerPath = Path.Combine(JsonPath, "answerData.json");
        }
    }
}
