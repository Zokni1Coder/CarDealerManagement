using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    /// <summary>
    /// Represents the data required to create a new reservation.
    /// </summary>
    public class RequestAddNewReservation
    {
        public DateTime ReservationDate { get; set; } = DateTime.Now;
        public Guid CustomerId { get; set; }
        public Guid CarId { get; set; }
        public decimal PaidAmount { get; set; }

        /// <summary>
        /// Converts the request data into a <see cref="Reservation"/> entity.
        /// </summary>
        /// <returns>
        /// A new <see cref="Reservation"/> entity containing the data from this request.
        /// </returns>
        public Reservation ToReservation()
        {
            Reservation reservation = new Reservation();

            reservation.ReservationId = Guid.NewGuid();
            reservation.ReservationDate = ReservationDate;
            reservation.CustomerId = CustomerId;
            reservation.PaidAmount = PaidAmount;
            reservation.CarId = CarId;

            return reservation;
        }
    }
}
