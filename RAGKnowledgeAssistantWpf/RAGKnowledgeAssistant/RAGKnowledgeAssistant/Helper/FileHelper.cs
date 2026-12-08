using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAGKnowledgeAssistant.Helper
{
    public static class FileHelper
    {
        public static double GetFileSize(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            long fileLength = fileInfo.Length;
            double sizeMB = Math.Round(fileLength / (1024.0 * 1024.0), 2);
            return sizeMB;
        }
    }
}
