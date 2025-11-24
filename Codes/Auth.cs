using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using System.Net.Http;

namespace JIRATicketTool_2070960.Codes
{
    public class Auth
    {
        HttpClient client;
        public Auth(string username, string password)
        {
            client = new HttpClient();
            // Read from App.config
            string BaseUri = ConfigurationManager.AppSettings["baseuri"];
            string authtype = ConfigurationManager.AppSettings["authtype"];
            client.BaseAddress = new Uri(BaseUri);
            // Use Basic Auth
            var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authtype, Convert.ToBase64String(byteArray));
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        }

        public static async Task<string> GetIssue(HttpClient client, string issueKey)
        {
            var response = await client.GetAsync($"/rest/api/2/issue/{issueKey}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> CreateSubtask(String payload)
        {
            var response = await client.PostAsync("/rest/api/2/issue", new StringContent(payload, Encoding.UTF8, "application/json"));
            return await response.Content.ReadAsStringAsync();
        }
    }
}
