using Entities;
using Entities.DTOs;
using Entities.Enums;
using RepositoryContracts;
using ServiceContracts;

namespace Services
{
    /// <summary>
    /// Provides services for managing cars, including adding, updating, deleting,
    /// searching, filtering, sorting, and retrieving available cars.
    /// </summary>
    public class CarService : ICarService
    {
        private ICarRepository _carRepository { get; set; }
        private readonly IReservationRepository _reservationRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="CarService"/> class.
        /// </summary>
        /// <param name="carRepository">
        /// The repository used to access and manage car data.
        /// </param>
        /// <param name="reservationRepository">
        /// The repository used to access reservation data.
        /// </param>
        public CarService(ICarRepository carRepository, IReservationRepository reservationRepository)
        {
            this._carRepository = carRepository;
            this._reservationRepository = reservationRepository;
        }

        /// <summary>
        /// Adds a new car to the system.
        /// </summary>
        /// <param name="request">
        /// The data required to create the new car.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly created car.
        /// </returns>
        public async Task<CarResponse> AddCar(AddCarRequest request)
        {
            Car newCar = request.ToCar();
            return await this._carRepository.AddCar(newCar);
        }

        /// <summary>
        /// Deletes a car from the system using its identifier.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the car to delete.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// indicates whether the car was successfully deleted.
        /// </returns>
        public async Task<bool> DeleteCar(Guid id)
        {
            CarResponse? car = await this._carRepository.GetCarById(id);

            //if (car is not null)
            //{
            //    await using StreamWriter sw = new StreamWriter("~/SellingHistory.txt", append: true);                
            //    await sw.WriteLineAsync(car.ToString());
            //}

            bool result = await this._carRepository.DeleteCar(id);
            return result;
        }

        /// <summary>
        /// Retrieves all cars from the system.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of cars, or <c>null</c> if no cars are available.
        /// </returns>
        public async Task<List<CarResponse>?> GetAllCars()
        {
            return await this._carRepository.GetAllCars();
        }

        /// <summary>
        /// Updates an existing car.
        /// </summary>
        /// <param name="request">
        /// The data containing the car information to update.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the updated car, or <c>null</c> if the car could not be found.
        /// </returns>
        public async Task<CarResponse?> UpdateCar(UpdateCarRequest request)
        {
            return await this._carRepository.UpdateCar(request);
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
            return await this._carRepository.GetCarById(id);
        }

        private Dictionary<string, Func<CarResponse, object>> carProperties = new()
            {
                { nameof(CarResponse.manufacturer), car => car.manufacturer},
                { nameof(CarResponse.model), car => car.model},
                { nameof(CarResponse.vehicleType), car => car.vehicleType},
                { nameof(CarResponse.transmissionType), car => car.transmissionType},
                { nameof(CarResponse.fuelType), car => car.fuelType},
                { nameof(CarResponse.km), car => car.km},
                { nameof(CarResponse.price), car => car.price}
            };

        /// <summary>
        /// Sorts a list of cars according to the specified property and direction.
        /// </summary>
        /// <param name="sortingProperty">
        /// The property by which the cars should be sorted.
        /// </param>
        /// <param name="sortingDirection">
        /// The direction in which the cars should be sorted.
        /// </param>
        /// <param name="cars">
        /// The list of cars to sort.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the sorted list of cars.
        /// </returns>
        public async Task<List<CarResponse>?> Sorter(string? sortingProperty, SortingDirection? sortingDirection, List<CarResponse?>? cars)
        {
            if (sortingProperty is null)
            {
                return cars.OrderBy(car => car.manufacturer).ToList();
            }

            switch (sortingDirection)
            {
                case SortingDirection.ASC:
                    return cars.OrderBy(carProperties[sortingProperty]).ToList();

                case SortingDirection.DESC:
                    return cars.OrderByDescending(carProperties[sortingProperty]).ToList();
                default:
                    throw new Exception();
            }
        }

        /// <summary>
        /// Searches for cars based on the specified property and search value.
        /// </summary>
        /// <param name="searchingParameter">
        /// The property that should be searched.
        /// </param>
        /// <param name="searchingValue">
        /// The value to search for.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the cars matching the search criteria, or <c>null</c> if
        /// no cars are available.
        /// </returns>
        public async Task<List<CarResponse>?> SearchingCar(string searchingParameter, string? searchingValue)
        {
            List<CarResponse>? cars = await this.GetAllCars();
            List<CarResponse>? searchingResult = cars?.Where(car => carProperties[searchingParameter](car).ToString().Contains(searchingValue, StringComparison.OrdinalIgnoreCase)).ToList();

            return searchingResult;
        }

        /// <summary>
        /// Filters cars according to the specified filter criteria.
        /// </summary>
        /// <param name="carFilter">
        /// The filter criteria used to filter the cars.
        /// </param>
        /// <param name="cars">
        /// The list of cars to filter.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the cars matching the specified filter criteria.
        /// </returns>
        public async Task<List<CarResponse>?> FilteringCars(CarFilter carFilter, List<CarResponse> cars)
        {
            List<CarResponse>? filteredCars = cars.Where(car => car.km >= carFilter.km.From && car.km <= carFilter.km.To && car.price >= carFilter.price.From && car.price <= carFilter.price.To).ToList();

            if (carFilter.vehicleType != null)
            {
                filteredCars = filteredCars.Where(car => car.vehicleType == carFilter.vehicleType).ToList();
            }

            if (carFilter.fuelType != null)
            {
                filteredCars = filteredCars.Where(car => car.fuelType == carFilter.fuelType).ToList();
            }

            if (carFilter.transmissionType != null)
            {
                filteredCars = filteredCars.Where(car => car.transmissionType == carFilter.transmissionType).ToList();
            }

            return filteredCars;
        }

        /// <summary>
        /// Retrieves the cars that are currently not reserved.
        /// </summary>
        /// <param name="cars">
        /// The list of cars to check for existing reservations.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the cars that do not have an active reservation.
        /// </returns>
        public async Task<List<CarResponse>?> GetUnreservedCars(List<CarResponse> cars)
        {
            List<Reservation>? reservations = await this._reservationRepository.GetAllReservation();

            cars = cars.Where(car => !reservations.Any(r => r.CarId == car.id)).ToList();

            return cars;
        }
    }
}
