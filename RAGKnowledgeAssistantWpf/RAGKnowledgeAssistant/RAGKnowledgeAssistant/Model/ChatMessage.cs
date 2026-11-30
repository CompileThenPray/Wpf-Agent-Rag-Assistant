using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAGKnowledgeAssistant.Model
{
    public enum MessageType
    {
        Person,
        AI
    }
    public class ChatMessage
    {
        public string? Id { get; set;}

        public string? Content { get; set;}

        public MessageType Type { get; set; }

        public ChatMessage(string? content, MessageType type)
        {
            Id =new Guid().ToString();
            Content = content;
            Type = type;
        }
    }
}
