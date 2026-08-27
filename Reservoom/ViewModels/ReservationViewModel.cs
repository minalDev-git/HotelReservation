using Reservoom.Models;

namespace Reservoom.ViewModels
{
    //This is going to give the ReservationListingViewModel exactly what it needs
    public class ReservationViewModel : ViewModelBase
    {
        private readonly Reservation _reservation;

        // if we had binded directly to the model, we wouldn't be able to change RoomID to a string
        //where are the values of these properties going to come from? we can get them through the constructor
        // but easy way -> get entire Reservation model through the constructor and get these values from _reservation field
        public string? RoomID => _reservation.RoomID?.ToString();
        public string Username => _reservation.Username;
        public string StartDate => _reservation.StartTime.ToString("d");
        public string EndDate => _reservation.EndTime.ToString("d");

        //ViewModel glue the Model and the View together b/c these are the properties that our view needs and _reservation is our Model
        public ReservationViewModel(Reservation reservation)
        {
            _reservation = reservation;
        }
    }
}
