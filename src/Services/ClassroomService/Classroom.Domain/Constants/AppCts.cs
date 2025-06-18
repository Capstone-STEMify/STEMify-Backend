using System.Reflection;

namespace Classroom.Domain.Constants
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

            public static string ClassroomPath = Path.Combine(JsonPath, "classroomData.json");
            public static string ClassroomResourcePath = Path.Combine(
                JsonPath,
                "classroomResourceData.json"
            );
            public static string AnnouncementPath = Path.Combine(JsonPath, "announcementData.json");
            public static string StudentPath = Path.Combine(JsonPath, "studentData.json");
            public static string TeacherPath = Path.Combine(JsonPath, "teacherData.json");
        }
    }
}
