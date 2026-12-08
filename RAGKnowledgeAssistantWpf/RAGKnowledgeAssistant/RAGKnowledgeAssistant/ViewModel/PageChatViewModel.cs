using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DevExpress.Data.Async;
using DevExpress.XtraPrinting.Native;
using RAGKnowledgeAssistant.Helper;
using RAGKnowledgeAssistant.Model;
using RAGKnowledgeAssistant.Services;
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
    public partial class PageChatViewModel:ObservableObject
    {
        public RagApiService ragService;


        [ObservableProperty]
        private string? _inputText;

        [ObservableProperty]
        private ObservableCollection<ChatMessage>? _messageList;

        public PageChatViewModel(RagApiService ragApiService)
        {
            MessageList = new ObservableCollection<ChatMessage>();
            ragService =ragApiService;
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

        [RelayCommand]
        public async Task SendMessage()
        {
            string? question = InputText;
            InputText = "";//清空输入框
            MessageList?.Add(new ChatMessage(question, MessageType.Person));
            AskResponse response = await ragService.AskAsync(question!);
            MessageList?.Add(new ChatMessage(response.Answer, MessageType.AI));
        }

    }
}
