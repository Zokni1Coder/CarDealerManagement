using Entities;
using Entities.DTOs;

namespace RepositoryContracts
{
    /// <summary>
    /// Defines the repository operations for managing car data.
    /// </summary>
    public interface ICarRepository
    {
        /// <summary>
        /// Retrieves all cars from the data source.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of cars, or <c>null</c> if no cars are available.
        /// </returns>
        Task<List<CarResponse>?> GetAllCars();

        /// <summary>
        /// Adds a new car to the data source.
        /// </summary>
        /// <param name="newCar">
        /// The car to be added.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the added car.
        /// </returns>
        Task<CarResponse> AddCar(Car newCar);

        /// <summary>
        /// Updates an existing car.
        /// </summary>
        /// <param name="request">
        /// The data containing the updated car information.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the updated car, or <c>null</c> if the car could not be found.
        /// </returns>
        Task<CarResponse?> UpdateCar(UpdateCarRequest request);

        /// <summary>
        /// Deletes a car from the data source.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the car to delete.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// indicates whether the car was successfully deleted.
        /// </returns>
        Task<bool> DeleteCar(Guid id);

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
        Task<CarResponse?> GetCarById(Guid id);
    }
}
