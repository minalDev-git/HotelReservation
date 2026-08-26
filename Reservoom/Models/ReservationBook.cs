using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Reservoom.Exceptions;

namespace Reservoom.Models
{
    // Data structure that is going to hold all the reservations
    // List of Reservations b/c Reservation could be at different times that don't confict with each other
    public class ReservationBook
    {
        // we have to iterate over all the reservations in this dict to get all the reservations for some kind of username.
        private readonly List<Reservation> _reservations;
        public ReservationBook()
        {
            _reservations = new List<Reservation>();
        }
        
        // get reservations for a user
        public IEnumerable<Reservation> GetReservationsForUser(string userName) 
        {
            return _reservations.Where(r => r.Userame == userName);
        }

        public void AddReservation(Reservation reservation) 
        {
            foreach (Reservation existingReservations in _reservations)
            {
                if (existingReservations.Conflicts(reservation))
                {
                    throw new ReservationConflictException(existingReservations, reservation);
                }
            }
            // add a reservation only when there are no conflicts
            _reservations.Add(reservation);
        }
    }
}
