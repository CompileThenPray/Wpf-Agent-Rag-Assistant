using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAGKnowledgeAssistant.Model
{
    public class DocumentInfo
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public double Size { get; set; }
        public string? FilePath { get; set; }

        public DocumentInfo(string? name, string? type, double size, string? filePath)
        {
            Id = new Guid().ToString();
            Name = name;
            Type = type;
            Size = size;
            FilePath = filePath;
        }
    }
}
