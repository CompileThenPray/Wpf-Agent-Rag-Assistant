using Microsoft.Extensions.DependencyInjection;
using RAGKnowledgeAssistant.Services;
using RAGKnowledgeAssistant.ViewModel;
using System.Configuration;
using System.Data;
using System.Windows;

namespace RAGKnowledgeAssistant
{
    public partial class App 
    {
        public static IServiceProvider? ServiceProvider { get; private set; }
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ServiceCollection services=new ServiceCollection();
            services.AddSingleton<RagApiService>();
            services.AddTransient<PageChatViewModel>();
            ServiceProvider serviceProvider = services.BuildServiceProvider();
            App.ServiceProvider = serviceProvider;
        }
    }

}
