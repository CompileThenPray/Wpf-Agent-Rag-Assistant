using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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
using CommunityToolkit.Mvvm.Messaging;
using System.Windows.Controls.Primitives;

namespace RAGKnowledgeAssistant.ViewModel
{
    public partial class MainViewModel :ObservableObject
    {
        [ObservableProperty]
        private bool _isSideExpanded=true;

        public Action<string>? NavigateAction;

        [ObservableProperty]
        private ObservableCollection<MenuModel>? _menuItems;

        public MainViewModel()
        {
            InitialSideMenu();
        }


        public void InitialSideMenu()
        {
            MenuItems = new ObservableCollection<MenuModel>()
            {
                new MenuModel("\uE8F2","对话","\\View\\PageChat.xaml"),
                new MenuModel("\uE82D","知识库","\\View\\PageKnowledge.xaml"), 
            };
        }


        [RelayCommand]
        private void MenuClick(object? parameter)
        {
            if (parameter is not MenuModel menuModel) return;
            NavigateAction?.Invoke(menuModel.PageUri);
        }

        [RelayCommand]
        private void Zoom(object? parameter)
        {
            if ((parameter is Popup popup))
                popup.IsOpen = false;
            WeakReferenceMessenger.Default.Send(new ToggleWindowMaxmizeMessage());
        }

        [RelayCommand]
        private void Min(object? parameter)
        {
            if ((parameter is Popup popup))
                popup.IsOpen = false;
            WeakReferenceMessenger.Default.Send(new ToggleWindowMinMessage());
        }

        [RelayCommand]
        private void Exit(object? parameter)
        {
            if ((parameter is Popup popup))
                popup.IsOpen = false;
            WeakReferenceMessenger.Default.Send(new ToggleWindowExitMessage());
        }
    }
}
