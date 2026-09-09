using Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    /// <summary>
    /// Represents the reservation data returned by the application.
    /// </summary>
    public class ResponseReservation
    {
        public Guid ReservationId { get; set; }
        public DateTime ReservationDate { get; set; }
        public Guid CustomerId { get; set; }
        public Guid CarId { get; set; }
        public decimal PaidAmount { get; set; }
        public ReservationStatus Status { get; set; }        
    }

    /// <summary>
    /// Provides extension methods for converting reservation entities into response models.
    /// </summary>
    public static class ReservationExtension
    {
        /// <summary>
        /// Converts a <see cref="Reservation"/> entity into a
        /// <see cref="ResponseReservation"/> object.
        /// </summary>
        /// <param name="reservation">
        /// The reservation entity to convert.
        /// </param>
        /// <returns>
        /// A <see cref="ResponseReservation"/> containing the data
        /// of the specified reservation.
        /// </returns>
        public static ResponseReservation ToResponseReservation(this Reservation reservation)
        {
           ResponseReservation response = new ResponseReservation();

            response.ReservationId = reservation.ReservationId;
            response.ReservationDate = reservation.ReservationDate;
            response.CustomerId = reservation.CustomerId;
            response.CarId = reservation.CarId;
            response.PaidAmount = reservation.PaidAmount;
            response.Status = reservation.Status;

            return response;
        }
    }
}
