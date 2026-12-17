using SantaWorkshop.ViewModels;
using System.Windows;

namespace SantaWorkshop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainViewModel viewModel = new MainViewModel();
            DataContext = viewModel;

        }
    }
}
