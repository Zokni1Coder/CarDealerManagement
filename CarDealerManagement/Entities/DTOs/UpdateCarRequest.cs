using Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    /// <summary>
    /// Represents the data required to update an existing car.
    /// </summary>
    public class UpdateCarRequest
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

        /// <summary>
        /// Converts the request data into a <see cref="Car"/> entity.
        /// </summary>
        /// <returns>
        /// A <see cref="Car"/> entity containing the updated car data.
        /// </returns>
        public Car ToCar()
        {
            return new Car()
            {
               id = id,
               manufacturingDate = manufacturingDate,
               transmissionType = transmissionType.ToString(),
               km = km,
               hp = hp,
               fuelType = fuelType.ToString(),
               model = model,
               manufacturer = manufacturer,
               vehicleType = vehicleType.ToString()
            };
        }
    }
}
