using Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    /// <summary>
    /// Represents a reservation made for a car by a customer.
    /// </summary>
    public class Reservation
    {
        /// <summary>
        /// Gets or sets the unique identifier of the reservation.
        /// </summary>
        [Key]
        public Guid ReservationId { get; set; }

        /// <summary>
        /// Gets or sets the date on which the reservation was created.
        /// </summary>
        public DateTime ReservationDate { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the customer who made the reservation.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the customer associated with the reservation.
        /// </summary>
        public Customer Customer { get; set; } = null!;

        /// <summary>
        /// Gets or sets the unique identifier of the reserved car.
        /// </summary>
        public Guid CarId { get; set; }

        /// <summary>
        /// Gets or sets the car associated with the reservation.
        /// </summary>
        public Car Car { get; set; } = null!;

        /// <summary>
        /// Gets or sets the amount paid for the reservation.
        /// </summary>
        public decimal PaidAmount { get; set; }

        /// <summary>
        /// Gets or sets the current status of the reservation.
        /// </summary>
        [Required]
        public ReservationStatus Status { get; set; }

        /// <summary>
        /// Checks whether the reservation has expired and updates its status
        /// if it is older than seven days.
        /// </summary>
        public void CheckExpiration()
        {
            if (ReservationDate < DateTime.Now.AddDays(-7))
            {
                this.Status = ReservationStatus.expired;
            }
        }
    }
}