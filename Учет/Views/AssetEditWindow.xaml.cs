using System.Windows;
using Учет.ViewModels;

namespace Учет.Views
{
    public partial class AssetEditWindow : Window
    {
        public AssetEditWindow(AssetEditViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;

            // Подписываемся на событие закрытия окна
            this.Closed += AssetEditWindow_Closed;
        }

        private void AssetEditWindow_Closed(object sender, EventArgs e)
        {
            // Ищем главное окно и обновляем его данные
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.RefreshAssets();
            }
        }
    }
}
