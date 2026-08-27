namespace Reservoom.ViewModels
{
    //This is going to provide bindinds to our MainWindow
    //In future, MainViewModel is going to be responsible for displaying the current viewmodel of the application
    //which we would get into when we setup navigation infrastructure
    public class MainViewModel : ViewModelBase
    {
        //hardcoded for now.In the MainWindow we're going to set the DataContext of this MakeReservationView as a binding to CurrentViewModel
        public ViewModelBase CurrentViewModel { get; }

        public MainViewModel()
        {
            //CurrentViewModel = new MakeReservationViewModel();
            CurrentViewModel = new ReservationListingViewModel();
        }
    }
}
