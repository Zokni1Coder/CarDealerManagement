using Entities.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    /// <summary>
    /// Represents the response model containing car information.
    /// </summary>
    public class CarResponse
    {
        public Guid id { get; set; }
        public DateTime manufacturingDate { get; set; }
        public TransmissionType transmissionType { get; set; }
        public int km { get; set; }
        public int hp { get; set; }
        public FuelType fuelType { get; set; }
        public VehicleType vehicleType { get; set; }
        public string? model { get; set; }
        public string? manufacturer { get; set; }
        public decimal price { get; set; }
        public Guid? ReservationId { get; set; }
        public ICollection<Reservation> Reservations { get; set; }
    = new List<Reservation>();

        public override string ToString()
        {
            return $"{this.manufacturer}(Manufacturer), {this.model}(Model), {this.vehicleType}(Vehicle Type), {this.fuelType}(Fuel Type), {this.transmissionType}(Transmission Type), {this.manufacturingDate.ToString("dd-MM-yyyy")}(Manufacturing Date), {this.km}(KM), {this.hp}(HP), {this.price}(price)";
        }
    }

    /// <summary>
    /// Provides extension methods for converting car entities into response models.
    /// </summary>
    public static class CarExtension
    {
        /// <summary>
        /// Converts a <see cref="Car"/> entity into a <see cref="CarResponse"/> object.
        /// </summary>
        /// <param name="car">
        /// The car entity to convert.
        /// </param>
        /// <returns>
        /// A <see cref="CarResponse"/> containing the data of the specified car.
        /// </returns>
        public static CarResponse ToCarResponse(this Car car)
        {
            return new CarResponse
            {
                id = car.id,
                manufacturingDate = car.manufacturingDate,
                manufacturer = car.manufacturer,
                model = car.model,
                transmissionType = Enum.Parse<TransmissionType>(car.transmissionType),
                fuelType = Enum.Parse<FuelType>(car.fuelType),
                vehicleType = Enum.Parse<VehicleType>(car.vehicleType),
                km = car.km,
                hp = car.hp,
                price = car.price,
                Reservations = car.Reservations
            };
        }
    }
}
