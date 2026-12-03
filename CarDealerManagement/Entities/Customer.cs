using System.ComponentModel.DataAnnotations;

namespace Entities
{
    /// <summary>
    /// Represents a customer registered in the car dealership system.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Gets or sets the unique identifier of the customer.
        /// </summary>
        [Key]
        public Guid id { get; set; }

        /// <summary>
        /// Gets or sets the first name of the customer.
        /// </summary>
        [StringLength(20)]
        [Required]
        public string? firstName { get; set; }

        /// <summary>
        /// Gets or sets the last name of the customer.
        /// </summary>
        [StringLength(20)]
        [Required]
        public string? lastName { get; set; }

        /// <summary>
        /// Gets or sets the birth date of the customer.
        /// </summary>
        [Required]
        public DateTime birthDate { get; set; }

        /// <summary>
        /// Gets or sets the address of the customer.
        /// </summary>
        [StringLength(55)]
        [Required]
        public string? address { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the customer.
        /// </summary>
        [Required]
        [Phone]
        [StringLength(30)]
        public string? phoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the email address of the customer.
        /// </summary>
        [Required]
        [EmailAddress]
        [StringLength(30)]
        public string? email { get; set; }

        /// <summary>
        /// Gets or sets the reservations associated with the customer.
        /// </summary>
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        /// <summary>
        /// Determines whether the specified object represents the same customer.
        /// </summary>
        /// <param name="obj">
        /// The object to compare with the current customer.
        /// </param>
        /// <returns>
        /// <c>true</c> if the specified object is a <see cref="Customer"/> with
        /// the same identifier; otherwise, <c>false</c>.
        /// </returns>
        public override bool Equals(object? obj)
        {
            return obj is Customer customer && id == customer.id;
        }

        /// <summary>
        /// Returns the hash code for the current customer.
        /// </summary>
        /// <returns>
        /// A hash code based on the customer's identifier.
        /// </returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(id);
        }
    }
}