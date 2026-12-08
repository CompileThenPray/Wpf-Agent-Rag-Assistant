using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RAGKnowledgeAssistant.Model
{
    public class AskResponse
    {
        [JsonPropertyName("answer")]
        public string ? Answer {  get; set; }
    }
}
