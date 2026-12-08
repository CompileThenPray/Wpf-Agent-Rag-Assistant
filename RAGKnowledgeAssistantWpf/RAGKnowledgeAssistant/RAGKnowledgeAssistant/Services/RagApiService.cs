using RAGKnowledgeAssistant.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RAGKnowledgeAssistant.Services
{
    public class RagApiService
    {
        public HttpClient httpClient;

        public RagApiService(string baseUri = "http://127.0.0.1:8000/")
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(baseUri);
            httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        ///<summary>
        ///发起RAG问答
        ///</summary>
        public async Task<AskResponse> AskAsync(string question,CancellationToken cancellationToken=default)
        {
            AskRequest askRequest = new AskRequest() {Question=question };
            var askJson=JsonSerializer.Serialize(askRequest);
            StringContent stringContent = new StringContent(askJson,Encoding.UTF8,"application/json");
            var resp = await httpClient.PostAsync("/ask",stringContent,cancellationToken);

            resp.EnsureSuccessStatusCode();
            var respJson=await resp.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<AskResponse>(respJson)!;
        }
    }
}
