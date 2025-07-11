namespace Notification.Infrastructure.Helpers
{
    public static class EmailTemplateHelper
    {
        public static string GetEnrollmentSubject(string courseTitle)
        {
            return $"Welcome to {courseTitle}!";
        }

        public static string GetCompletionSubject(string title)
        {
            return $"You completed {title}!";
        }

        public static string GetEnrollmentHtmlBody(
            string studentName,
            string courseTitle,
            string courseUrl
        )
        {
            return $@"
                    <html>
                      <body
                        style='
                          font-family: Arial, sans-serif;
                          color: #333;
                          line-height: 1.6;
                          margin: 0;
                          padding: 0;
                          background-color: #f9f9f9;
                        '
                      >
                        <table
                          align='center'
                          width='100%'
                          cellpadding='0'
                          cellspacing='0'
                          style='
                            max-width: 600px;
                            background-color: #ffffff;
                            border-radius: 8px;
                            padding: 20px;
                          '
                        >
                          <tr>
                            <td>
                              <h2 style='color: #2454b6; text-align: center'>
                                Welcome to {courseTitle}!
                              </h2>
                              <p>Hi {studentName},</p>
                              <p>
                                Congratulations, you've just taken a huge step by committing to
                                mastering a new skill with <strong>{courseTitle}</strong>. We're
                                excited for you!
                              </p>
                              <p>Here are a few tips to help you succeed:</p>
                              <ol>
                                <li>
                                  <strong>Start with the first lesson:</strong> Access your course
                                  content and begin your learning journey at your own pace. Click
                                  below to start now.
                                </li>
                                <li>
                                  <strong>Set a schedule:</strong> Plan a consistent time each week
                                  to study and progress steadily.
                                </li>
                                <li>
                                  <strong>Engage with others:</strong> Join discussions, ask
                                  questions, and connect with your peers to enhance your learning
                                  experience.
                                </li>
                              </ol>
                              <div style='text-align: center; margin: 20px 0'>
                                <a
                                  href='{courseUrl}'
                                  style='
                                    background-color: #2454b6;
                                    color: white;
                                    text-decoration: none;
                                    padding: 12px 24px;
                                    border-radius: 4px;
                                    font-weight: bold;
                                    display: inline-block;
                                  '
                                  >Start Learning Now</a
                                >
                              </div>
                              <p>We wish you a fulfilling and enjoyable learning journey ahead!</p>
                              <p>Happy Learning,<br /><strong>Stemify Team</strong></p>
                            </td>
                          </tr>
                        </table>
                      </body>
                    </html>";
        }

        public static string GetCompletionHtmlBody(string studentName, string title)
        {
            return $@"
                    <html>
                      <body
                        style='
                          font-family: Arial, sans-serif;
                          color: #333;
                          line-height: 1.6;
                          margin: 0;
                          padding: 0;
                          background-color: #f9f9f9;
                        '
                      >
                        <table
                          align='center'
                          width='100%'
                          cellpadding='0'
                          cellspacing='0'
                          style='
                            max-width: 600px;
                            background-color: #ffffff;
                            border-radius: 8px;
                            padding: 20px;
                          '
                        >
                          <tr>
                            <td>
                              <h2 style='color: #2454b6; text-align: center'>
                                {studentName}, congratulations!
                              </h2>
                              <p>Hi {studentName},</p>
                              <p>
                                Completing an online course is no simple endeavor. 
                                It requires time, dedication, and commitment, so when we say ""Congratulations"" - we mean it! 
                                Take a moment to reflect on your hard work and enjoy your completion of {title}. You’ve earned it.
                              </p>
                              <p>Once again, congratulations on your achievement.</p>
                              <p>Keep it Up,<br /><strong>Stemify Team</strong></p>
                            </td>
                          </tr>
                        </table>
                      </body>
                    </html>";
        }
    }
}
