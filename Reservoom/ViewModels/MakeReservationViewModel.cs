using System.Windows.Input;

namespace Reservoom.ViewModels
{
    // We are going to define everthing that our MakeReservationView needs to bind to.
    // e.g. the username textbox, we want that username text in our viewmodel so that we can eventually make a reservation
    public class MakeReservationViewModel : ViewModelBase
    {
        private string _username;

        public string Username //same as the binding we defined on the textbox in MakeReservationView
        {
            get { return _username; }
            set
            {
                _username = value;
                //whatever you are going to type in the textbox is going to be set as this username property value
                OnPropertyChanged(nameof(Username));
            }
        }

        private int _floorNumber;

        public int FloorNumber
        {
            get { return _floorNumber; }
            set
            {
                _floorNumber = value;
                OnPropertyChanged(nameof(FloorNumber));
            }
        }

        private int _roomNumber;

        public int RoomNumber
        {
            get { return _roomNumber; }
            set
            {
                _roomNumber = value;
                OnPropertyChanged(nameof(RoomNumber));
            }
        }

        private DateTime _startDate;

        public DateTime StartDate
        {
            get { return _startDate; }
            set
            {
                _startDate = value;
                OnPropertyChanged(nameof(StartDate));
            }
        }

        private DateTime _endDate;

        public DateTime EndDate
        {
            get { return _endDate; }
            set
            {
                _endDate = value;
                OnPropertyChanged(nameof(EndDate));
            }
        }

        // these commands have to implement the ICommand interface. They are not instantiated so nothing will happen when we click buttons
        public ICommand SubmitCommand { get; } //this doesn't use property change b/c we're going to set it once in the constructor
        public ICommand CancelCommand { get; } //this doesn't use property change b/c we're going to set it once in the constructor

        public MakeReservationViewModel()
        {
            //initialize these commands in the constructor
        }

    }
}
