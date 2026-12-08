using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RAGKnowledgeAssistant.Model
{
    public class AskRequest
    {
        [JsonPropertyName("question")]
        public string? Question {  get; set; }


    }
}
