using DevExpress.Xpf.Editors;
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
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace RAGKnowledgeAssistant.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand MenuClickCommand { get; }
        public event PropertyChangedEventHandler? PropertyChanged;
        private bool _isSideExpanded=true;

        public Action<string>? NavigateAction;

        public ObservableCollection<MenuModel>? menuItems { get; set; }

        public MainViewModel()
        {
            InitialSideMenu();
            MenuClickCommand = new RelayCommand(MenuExcute);
        }

        public bool IsSideExpanded
        {
            get { return _isSideExpanded; } 
            set { _isSideExpanded = value; OnPropertyChanged(); }
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name));
        }

        public void InitialSideMenu()
        {
            menuItems = new ObservableCollection<MenuModel>()
            {
                new MenuModel("\uE8F2","对话","\\View\\PageChat.xaml"),
                new MenuModel("\uE82D","知识库","\\View\\PageKnowledge.xaml"), 
            };
        }

        private void MenuExcute(object? parameter)
        {
            if (parameter is not MenuModel menuModel) return;
            NavigateAction?.Invoke(menuModel.PageUri);
        }
    }
}
