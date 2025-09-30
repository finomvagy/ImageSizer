using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WpfApp4.Model;
using WpfApp4.ViewModel;

namespace WpfApp4
{
    public partial class App : Application
    {
        private MainWindow _mainWindow;
        private ImageSizerViewModel _viewModel;
        private ImageSizerModel _model;

        public App()
        {
            Startup += OnStartup;
        }

        private void OnStartup(object sender, StartupEventArgs e)
        {
            _mainWindow = new MainWindow();
            _model = new ImageSizerModel();
            _viewModel = new ImageSizerViewModel(_model);
            _mainWindow.DataContext = _viewModel;
            _mainWindow.Show();
        }
    }
}