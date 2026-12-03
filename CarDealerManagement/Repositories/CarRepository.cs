using Entities;
using Entities.DTOs;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;
using System.Linq;

namespace Repositories
{
    /// <summary>
    /// Provides repository operations for managing car data in the database.
    /// </summary>
    public class CarRepository : ICarRepository
    {
        private readonly CarDealerDbContext _carDealerDbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="CarRepository"/> class.
        /// </summary>
        /// <param name="carsDBContext">
        /// The database context used to access car data.
        /// </param>
        public CarRepository(CarDealerDbContext carsDBContext)
        {
            this._carDealerDbContext = carsDBContext;
        }

        /// <summary>
        /// Adds a new car to the database.
        /// </summary>
        /// <param name="neweCar">
        /// The car to be added.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly added car.
        /// </returns>
        public async Task<CarResponse> AddCar(Car neweCar)
        {
            this._carDealerDbContext.Cars.Add(neweCar);
            this._carDealerDbContext.SaveChanges();

            return neweCar.ToCarResponse();
        }

        /// <summary>
        /// Deletes a car from the database using its unique identifier.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the car to delete.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// indicates whether a car was successfully deleted.
        /// </returns>
        public async Task<bool> DeleteCar(Guid id)
        {
            int affectedRow =
                await this._carDealerDbContext.Cars
                    .Where(car => car.id == id)
                    .ExecuteDeleteAsync();

            await this._carDealerDbContext.SaveChangesAsync();

            return affectedRow > 0;
        }

        /// <summary>
        /// Retrieves all cars from the database.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of all cars, or <c>null</c> if no cars are available.
        /// </returns>
        public async Task<List<CarResponse>?> GetAllCars()
        {
            List<CarResponse>? cars =
                await this._carDealerDbContext.GetAllCars();

            return cars;
        }

        /// <summary>
        /// Retrieves a car by its unique identifier.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the car.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the requested car, or <c>null</c> if the car could not be found.
        /// </returns>
        public async Task<CarResponse?> GetCarById(Guid id)
        {
            Car? searchedCar =
                await this._carDealerDbContext.Cars
                    .FirstOrDefaultAsync(car => car.id == id);

            return searchedCar?.ToCarResponse();
        }

        /// <summary>
        /// Updates an existing car in the database.
        /// </summary>
        /// <param name="request">
        /// The data containing the updated car information.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the updated car, or <c>null</c> if the car could not be found.
        /// </returns>
        public async Task<CarResponse?> UpdateCar(UpdateCarRequest request)
        {
            Car? updatableCar =
                await this._carDealerDbContext.Cars
                    .FirstOrDefaultAsync(car => car.id == request.id);

            if (updatableCar == null)
            {
                return null;
            }

            updatableCar.model = request.model;
            updatableCar.manufacturer = request.manufacturer;
            updatableCar.manufacturingDate = request.manufacturingDate;
            updatableCar.hp = request.hp;
            updatableCar.km = request.km;
            updatableCar.fuelType = request.fuelType.ToString();
            updatableCar.vehicleType = request.vehicleType.ToString();
            updatableCar.transmissionType = request.transmissionType.ToString();

            await this._carDealerDbContext.SaveChangesAsync();

            return updatableCar.ToCarResponse();
        }
    }
}
