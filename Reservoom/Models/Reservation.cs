using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reservoom.Models
{
    public class Reservation
    {
        // Read-only RoomID b/c we don't want them to be added to ReservationBook and then somehow the RoomID changes
        // on the reservation which would be bad b/c we map it to the specific RoomID as a key for that dictionary

        // Read-only start/end time b/c it might conflict with another reservation in the dictionary and the ReservationBook won't be
        // able to hangle that b/c all those changes will be directly on the reservation properties.
        public RoomID RoomID { get; }
        public string Userame { get; }
        public DateTime StartTime { get; }
        public DateTime EndTime { get; } // <-- End time for reservation
        //Cal property on our reservation to represent the legth of reservation
        public TimeSpan Length => EndTime.Subtract(StartTime);
        public Reservation(RoomID roomID, string userName, DateTime startTime, DateTime endTime)
        {
            RoomID = roomID;
            StartTime = startTime;
            EndTime = endTime;
            Userame = userName;
        }

        internal bool Conflicts(Reservation reservation)
        {
            // reservations don't conflict if the room ids do not match
            if (reservation.RoomID != RoomID)
            {
                return false;
            }
            // reservation will conflict if incoming reservation has a StartTime that is before the existing reservation's EndTime
            // and the incoming reservation's EndTime is after the existing reservation's StartTime
            return reservation.StartTime < EndTime && reservation.EndTime > StartTime;
        }
    }
}
