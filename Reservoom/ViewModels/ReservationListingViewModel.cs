using System.Collections.ObjectModel;
using System.Windows.Input;
using Reservoom.Models;

namespace Reservoom.ViewModels
{
    public class ReservationListingViewModel : ViewModelBase
    {
        // what will be the type of the item in our collections? They are going to be "Reservation" which we defined in our Model
        // The issue is that this Model doesn't implement INotifyPropertyChanged interface. This is an issue b/c we want to bind to the
        // properties in Reservation Model.But binding to an object that does not implement this interface could result in memory leaks.
        // Also it would kind of be poor separation of concerns to bind directly to our model b/c all the view wants is the properties to
        // bind to. It doesn't care about anything else or any of our business logic. So create ReservationViewModel : ViewModelBase

        private readonly ObservableCollection<ReservationViewModel> _reservations; //provide our view with a collection of Reservations

        //we'll expose this observable collection as a property that we can bind to so we'll expose it using IEnumerable
        //reason to expose as IEnumerable: Encapsulation, so any class outside ReservationListingViewModel can't just grab this property
        //and add/remove items however it pleases.
        public IEnumerable<ReservationViewModel> Reservations => _reservations; //this points to our _reservations field
        //this is all that the ReservationListingView needs is this IEnumerable that it can bind to

        //command to take us to the MakeReservation Page
        public ICommand MakeReservationCommand { get; } // bind this command to Make Reservation button in ReservationListingView

        public ReservationListingViewModel()
        {
            //set this collection as the item source of ListView in ReservationListingView (we'll bind it)
            //everytime we insert/remove items,our listview automatically updates because type = ObservableCollection
            _reservations = new ObservableCollection<ReservationViewModel>(); //ObservableCollection implements INotifyCollectionChanged 

            _reservations.Add(new ReservationViewModel(new Reservation(new RoomID(1, 2), "SingletonSean", DateTime.Now, DateTime.Now)));
            _reservations.Add(new ReservationViewModel(new Reservation(new RoomID(3, 2), "Joe", DateTime.Now, DateTime.Now)));
            _reservations.Add(new ReservationViewModel(new Reservation(new RoomID(2, 4), "Mary", DateTime.Now, DateTime.Now)));
        }

    }
}
