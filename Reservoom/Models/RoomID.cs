using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//There is going to be some logic in calculating a roomID so we are going to 
//encapsulate that logic so that the models of our domain layer are strong and meaningful.
namespace Reservoom.Models
{
    public class RoomID
    {
        public int FloorNumber { get; }
        public int RoomNumber { get; }
        public RoomID(int floorNumber, int roomNumber)
        {
            FloorNumber = floorNumber;
            RoomNumber = roomNumber;
        }

        public override string ToString()
        {
            return $"{FloorNumber}{RoomNumber}";
        }
        // we are using this RoomID as a key to ReservationBook dictionary so we have to override this method
        // so that the dictionary knows how to compare these key whenever we add/get values to/from dictionary
        public override bool Equals(object? obj)
        {
            return obj is RoomID roomID && // typecheck, then put obj into a variable
                FloorNumber == roomID.FloorNumber && // b/c it has to match the floor & room no. of the current roomID instance
                RoomNumber == roomID.RoomNumber;
        }

        // if we override "Equals", we should override this method as well
        public override int GetHashCode()
        {
            // combines all the properties in our class
            return HashCode.Combine(FloorNumber, RoomNumber); // combines them into a unique hascode for our roomID.
        }

        public static bool operator == (RoomID roomID1, RoomID roomID2)
        {
            if (roomID1 is null && roomID2 is null)
            {
                return true;
            }

            return !(roomID1 is null) && roomID1.Equals(roomID2);
        }
        public static bool operator !=(RoomID roomID1, RoomID roomID2)
        {
            return !(roomID1 == roomID2);
        }
    }
}
