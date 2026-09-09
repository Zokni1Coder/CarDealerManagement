using Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    /// <summary>
    /// Represents a car managed by the car dealership system.
    /// </summary>
    public class Car
    {
        /// <summary>
        /// Gets or sets the unique identifier of the car.
        /// </summary>
        [Key]
        public Guid id { get; set; }

        /// <summary>
        /// Gets or sets the manufacturing date of the car.
        /// </summary>
        [Required]
        public DateTime manufacturingDate { get; set; }

        /// <summary>
        /// Gets or sets the transmission type of the car.
        /// </summary>
        [Required]
        [StringLength(9)]
        public string? transmissionType { get; set; }

        /// <summary>
        /// Gets or sets the mileage of the car in kilometers.
        /// </summary>
        [Required]
        public int km { get; set; }

        /// <summary>
        /// Gets or sets the engine power of the car in horsepower.
        /// </summary>
        [Required]
        public int hp { get; set; }

        /// <summary>
        /// Gets or sets the fuel type of the car.
        /// </summary>
        [Required]
        [StringLength(25)]
        public string fuelType { get; set; } = null!;

        /// <summary>
        /// Gets or sets the vehicle type of the car.
        /// </summary>
        [Required]
        [StringLength(10)]
        public string vehicleType { get; set; } = null!;

        /// <summary>
        /// Gets or sets the model name of the car.
        /// </summary>
        [Required]
        [StringLength(20)]
        public string model { get; set; } = null!;

        /// <summary>
        /// Gets or sets the manufacturer of the car.
        /// </summary>
        [Required]
        [StringLength(20)]
        public string manufacturer { get; set; } = null!;

        /// <summary>
        /// Gets or sets the price of the car.
        /// </summary>
        [Required]
        public decimal price { get; set; }

        /// <summary>
        /// Gets or sets the reservations associated with the car.
        /// </summary>
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        /// <summary>
        /// Determines whether the specified object represents the same car.
        /// </summary>
        /// <param name="obj">
        /// The object to compare with the current car.
        /// </param>
        /// <returns>
        /// <c>true</c> if the specified object is a <see cref="Car"/> with
        /// the same identifier; otherwise, <c>false</c>.
        /// </returns>
        public override bool Equals(object? obj)
        {
            if (obj is not Car)
            {
                return false;
            }

            Car? temp = obj as Car;

            return this.id == temp?.id;
        }

        /// <summary>
        /// Returns the hash code for the current car.
        /// </summary>
        /// <returns>
        /// A hash code based on the car's identifier.
        /// </returns>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        /// <summary>
        /// Returns a string representation of the car and its main properties.
        /// </summary>
        /// <returns>
        /// A formatted string containing the main information about the car.
        /// </returns>
        public override string ToString()
        {
            return $"{this.manufacturer}(Manufacturer), {this.model}(Model), " +
                   $"{this.vehicleType}(Vehicle Type), {this.fuelType}(Fuel Type), " +
                   $"{this.transmissionType}(Transmission Type), " +
                   $"{this.manufacturingDate:dd-MM-yyyy}(Manufacturing Date), " +
                   $"{this.km}(KM), {this.hp}(HP), {this.price}(price)";
        }
    }
}