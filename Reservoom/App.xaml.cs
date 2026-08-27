using System.Windows;
using Reservoom.ViewModels;

namespace Reservoom
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            //we can set the MainWindow of our app (which is a property on "Application" which we inherit from)
            //This is the window "MainWindow.xaml".
            MainWindow = new MainWindow()
            {
                //For all of our bindings to work,we have to set the DateContext to MainViewModel
                DataContext = new MainViewModel()//on MainWindow we will have access to properties on MainViewModel,e.g CurrentViewModel,which we would bind to
            };
            MainWindow.Show(); //since we are doing the startup logic here in OnStartup method, in App.xaml we need to remove StartupUri
            // b/c it automatically displays MainWindow on startup, and we don't want that b/c we are manually doing it here.
            base.OnStartup(e);
        }
    }

}
