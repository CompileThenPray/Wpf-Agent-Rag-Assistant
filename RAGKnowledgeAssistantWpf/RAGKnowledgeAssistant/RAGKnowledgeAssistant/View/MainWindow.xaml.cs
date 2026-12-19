using CommunityToolkit.Mvvm.Messaging;
using RAGKnowledgeAssistant.Model;
using RAGKnowledgeAssistant.ViewModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RAGKnowledgeAssistant.View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainViewModel mainViewModel = new MainViewModel();
            DataContext = mainViewModel;
            mainViewModel.NavigateAction += pageUri =>
            {
                MainFrame.Navigate(new Uri(pageUri,UriKind.Relative));
            };
            //放大
            WeakReferenceMessenger.Default.Register<ToggleWindowMaxmizeMessage>(this, (recipient, msg) =>
            {
                if (WindowState == WindowState.Maximized)
                {
                    WindowState = WindowState.Normal;
                }
                else
                {
                    WindowState = WindowState.Maximized;
                }
            });
            //缩小
            WeakReferenceMessenger.Default.Register<ToggleWindowMinMessage>(this, (recipient, msg) =>
            {
                WindowState = WindowState.Minimized;
            });
            //退出
            WeakReferenceMessenger.Default.Register<ToggleWindowExitMessage>(this, (recipient, msg) =>
            {
                this.Close();
            });
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender == e.Source)
            {
                this.DragMove();
            }
        }
    }
}