using DevExpress.Data.Async;
using DevExpress.XtraPrinting.Native;
using RAGKnowledgeAssistant.Helper;
using RAGKnowledgeAssistant.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RAGKnowledgeAssistant.ViewModel
{
    public class PageChatViewModel:INotifyPropertyChanged
    {
        public ICommand? SendMessageCommand { get; }
        private ObservableCollection<ChatMessage>? _messageList;

        public event PropertyChangedEventHandler? PropertyChanged;

        private string? _inputText;

        public string? InputText 
        {
            get=>  _inputText;
            set { _inputText = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ChatMessage>? MessageList
        {
            get { return _messageList; }
            set { _messageList = value;}
        }

        public PageChatViewModel()
        {
            InitialData();
            SendMessageCommand = new RelayCommand(ExecuteSendMesaage);
        }

        public void InitialData()
        {
            MessageList = new ObservableCollection<ChatMessage>()
            {
                new ChatMessage("这是一个消息测试",MessageType.Person),
                new ChatMessage("收到，请继续",MessageType.AI),
                new ChatMessage("我们明天去哪里玩",MessageType.Person),
                new ChatMessage("我也没想好呢",MessageType.AI),
            };
        }

        public void OnPropertyChanged([CallerMemberName]string name=null)
        {
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name));
        }

        public void ExecuteSendMesaage(object? parameter)
        {
            MessageList?.Add(new ChatMessage(InputText,MessageType.Person));
            //清空输入框
            InputText = "";
        }

    }
}
