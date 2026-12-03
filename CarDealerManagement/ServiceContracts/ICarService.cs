using Entities.DTOs;
using Entities.Enums;

namespace ServiceContracts
{
    /// <summary>
    /// Defines the business operations related to cars.
    /// </summary>
    public interface ICarService
    {
        /// <summary>
        /// Retrieves all cars from the system.
        /// </summary>
        /// <returns>
        /// A list of all cars, or null if no cars are available.
        /// </returns>        
        Task<List<CarResponse>?> GetAllCars();

        /// <summary>
        /// Adds a new car to the system.
        /// </summary>
        /// <param name="request">The data required to create the new car.</param>
        /// <returns>
        /// The newly created car.
        /// </returns>
        Task<CarResponse> AddCar(AddCarRequest request);

        /// <summary>
        /// Updates an existing car.
        /// </summary>
        /// <param name="request">The updated car data.</param>
        /// <returns>
        /// The updated car, or null if the car was not found.
        /// </returns>
        Task<CarResponse?> UpdateCar(UpdateCarRequest request);

        /// <summary>
        /// Deletes a car using its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the car to delete.</param>
        /// <returns>
        /// True if the car was successfully deleted; otherwise, false.
        /// </returns>
        Task<bool> DeleteCar(Guid id);

        /// <summary>
        /// Retrieves a car using its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the requested car.</param>
        /// <returns>
        /// The requested car, or null if the car was not found.
        /// </returns>
        Task<CarResponse?> GetCarById(Guid id);

        /// <summary>
        /// Sorts a collection of cars according to the specified property
        /// and sorting direction.
        /// </summary>
        /// <param name="sortingProperty">
        /// The property by which the cars should be sorted.
        /// </param>
        /// <param name="sortingDirection">
        /// Specifies whether the sorting should be ascending or descending.
        /// </param>
        /// <param name="cars">
        /// The collection of cars to sort.
        /// </param>
        /// <returns>
        /// The sorted collection of cars.
        /// </returns>
        Task<List<CarResponse>?> Sorter(string? sortingProperty, SortingDirection? sortingDirection, List<CarResponse?>? cars);

        /// <summary>
        /// Searches for cars using the specified property and search value.
        /// </summary>
        /// <param name="searchingParameter">
        /// The property that should be searched.
        /// </param>
        /// <param name="searchingValue">
        /// The value used for the search.
        /// </param>
        /// <returns>
        /// A list of cars matching the search criteria.
        /// </returns>
        Task<List<CarResponse>?> SearchingCar(string searchingParameter, string? searchingValue);

        /// <summary>
        /// Filters a collection of cars according to the specified filter criteria.
        /// </summary>
        /// <param name="carFilter">
        /// The filter criteria, such as price, mileage, fuel type,
        /// vehicle type or transmission type.
        /// </param>
        /// <param name="cars">
        /// The collection of cars to filter.
        /// </param>
        /// <returns>
        /// A list of cars matching the specified filter criteria.
        /// </returns>
        Task<List<CarResponse>?> FilteringCars(CarFilter carFilter, List<CarResponse> cars);

        /// <summary>
        /// Retrieves the cars that are not currently associated with a reservation.
        /// </summary>
        /// <param name="cars">
        /// The collection of cars to check for existing reservations.
        /// </param>
        /// <returns>
        /// A list of cars that are currently unreserved.
        /// </returns>
        Task<List<CarResponse>?> GetUnreservedCars(List<CarResponse> cars);
    }
}
