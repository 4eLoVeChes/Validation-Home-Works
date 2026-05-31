using Avalonia.Controls;
using ValidationDbDemo.View;
using ValidationDbDemo.ViewModels;

namespace ValidationDbDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private async void OnAddClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (DataContext is not MainWindow vm)
            {
                return;
            }
            var dialogVm = new ProductWindowViewModel(vm.Categories);

            var window = new ProductWindow
            {
                DataContext = dialogVm,
            };
            dialogVm.CloseAction = window.Close();

            await window.ShowDialog(this);
            if (!dialogVm.IsSaved)
            {
                return;
            }
           
        }      
        private async void OnEditClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (DataContext is not MainWindow vm)
            {
                return;
            }
            var dialogVm = new ProductWindowViewModel(vm.Categories, vm.SelectedProduct);

            var window = new ProductWindow
            {
                DataContext = dialogVm,
            };
            dialogVm.CloseAction = window.Close();

            await window.ShowDialog(this);
            if (!dialogVm.IsSaved)
            {
                return;

            }
            await vm.AddProductFromDialogAsync(
               dialogVm.Name,
               double.Parse(dialogVm.PriceText),
               dialogVm.SelectedCategory!
            );
           
        }
    }
}
