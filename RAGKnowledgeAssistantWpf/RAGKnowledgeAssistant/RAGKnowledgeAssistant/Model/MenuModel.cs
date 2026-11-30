using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAGKnowledgeAssistant.Model
{
    public class MenuModel
    {
        public MenuModel(string iconCode, string title, string pageUri)
        {
            IconCode = iconCode;
            Title = title;
            PageUri = pageUri;
        }

        public string IconCode { get; set; }
        public string Title { get; set; }
        public string PageUri { get; set; }
    }
}
