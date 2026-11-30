using RAGKnowledgeAssistant.Common;
using RAGKnowledgeAssistant.Helper;
using RAGKnowledgeAssistant.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RAGKnowledgeAssistant.ViewModel
{
    public class PageKnowledgeViewModel
    {
        private ObservableCollection<DocumentInfo>? _documentInfoList;

        public ICommand? LoadFileComamnd{ get; }

        public ObservableCollection<DocumentInfo>? DocumentInfoList
        {
            get { return _documentInfoList; }
            set { _documentInfoList = value; }
        }

        public PageKnowledgeViewModel()
        {
            LoadFileComamnd = new RelayCommand(LoadFile);
            DocumentInfoList = new ObservableCollection<DocumentInfo>()
            {
                new DocumentInfo("SOP.docx","docx",50,"C:/Test"),
                new DocumentInfo("众慧文档.docx","docx",50,"C:/Test"),
            };
        }

        public void LoadFile(object?parameter)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.CheckFileExists = true;
            fileDialog.Filter = ".docx|*.docx|.xml|*.xml|all files|*";
            if (fileDialog.ShowDialog() == DialogResult.OK)
            { 
                string filePath=fileDialog.FileName;
                string fileName=Path.GetFileName(filePath);
                string extension=Path.GetExtension(filePath);
                double fileSize=FileHelper.GetFileSize(filePath);
                DocumentInfo documentInfo=new DocumentInfo(fileName, extension, fileSize,filePath);
                DocumentInfoList?.Add(documentInfo);
            }
        }
    }
}
