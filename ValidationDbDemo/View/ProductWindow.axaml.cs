using System;
using Avalonia;
using System.Collections.Generic;
using System.Text;
using ValidationDbDemo.ViewModels;

namespace ValidationDbDemo.View
{
    public partial class ProductWindow : MainWindow
    {
        public ProductWindow()
        {
            InitializeComponent();

            if (DataContext is ProductWindowViewModel vm)
            {
                vm.CloseAction = Close;
            }
        }
        private void OnCancelClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Close();
        }
    }
}