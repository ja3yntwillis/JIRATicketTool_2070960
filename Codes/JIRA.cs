using OfficeOpenXml;
using System.Data;

namespace JIRATicketTool_2070960.Codes
{
    public class JIRA
    {
        public static async Task<bool> CreateJiraSubTask(string username, string password)
        {
            // Load Excel data
            DataTable jiraInfo = ExcelHelper.ExcelToDataTable("Data\\ticketdata.xlsx", "Task");

            // Load JSON template
            string templatePath = Path.Combine("Template", "subtask_payload.json");
            string jsonTemplate = File.ReadAllText(templatePath);

            Auth auth = new Auth(username, password);

            foreach (DataRow row in jiraInfo.Rows)
            {
                // Extract Excel values safely
                string projectKey = row["projectkey"]?.ToString() ?? "";
                string jiraUserName = row["assignee"]?.ToString() ?? "";
                string description = row["description"]?.ToString() ?? "";
                string sprint = row["sprint"]?.ToString() ?? "";
                string issueType = row["issuetype"]?.ToString() ?? "";
                string storyKey = row["parentstorykey"]?.ToString() ?? "";
                string summary = row["summary"]?.ToString() ?? "";
                string originalEstimate = row["originalestimate"]?.ToString() ?? "";
                string remainingEstimate = row["remainingestimate"]?.ToString() ?? "";
                string scope = row["scope"]?.ToString() ?? "";

                // Prepare final JSON from template
                string finalJson = jsonTemplate
                    .Replace("{projectkey}", projectKey)
                    .Replace("{jirausername}", jiraUserName)
                    .Replace("{description}", description)
                    .Replace("{sprint}", sprint)
                    .Replace("{issuetype}", issueType)
                    .Replace("{storykey}", storyKey)
                    .Replace("{summary}", summary)
                    .Replace("{originalEstimate}", originalEstimate)
                    .Replace("{remainingEstimate}", remainingEstimate)
                    .Replace("{scope}", scope);

                // Create Jira subtask
                try
                {
                    string issueResponseJson = await auth.CreateSubtask(finalJson);

                    // Extract the Jira Key from response
                    string jiraKey = ExcelHelper.ExtractJiraKey(issueResponseJson);

                    // Update the row
                    row["jiraid"] = jiraKey;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating subtask for summary '{summary}': {ex.Message}");
                    row["jiraid"] = "Error";
                }
            }
            ExcelHelper.SaveDataTableToExcel(jiraInfo, "Data\\ticketdata.xlsx", "Task");
            return true;
        }
       

    }
}
