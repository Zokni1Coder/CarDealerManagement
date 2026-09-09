using Entities;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryContracts
{
    /// <summary>
    /// Defines the repository operations for managing reservation data.
    /// </summary>
    public interface IReservationRepository
    {
        /// <summary>
        /// Adds a new reservation to the data source.
        /// </summary>
        /// <param name="newReservation">
        /// The data required to create the new reservation.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly created reservation.
        /// </returns>
        Task<ResponseReservation> AddNewReservation(
            RequestAddNewReservation newReservation);

        /// <summary>
        /// Retrieves all reservations from the data source.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of reservations, or <c>null</c> if no reservations
        /// are available.
        /// </returns>
        Task<List<Reservation>?> GetAllReservation();

        /// <summary>
        /// Retrieves all active reservations from the data source.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of active reservations, or <c>null</c> if no active
        /// reservations are available.
        /// </returns>
        Task<List<Reservation>?> GetAllActiveReservations();

        /// <summary>
        /// Saves all pending changes to the data source.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous save operation.
        /// </returns>
        Task SaveChange();
    }
}
