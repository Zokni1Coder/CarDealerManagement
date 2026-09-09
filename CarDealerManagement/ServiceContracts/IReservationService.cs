using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts
{
    /// <summary>
    /// Defines the service responsible for managing vehicle reservations.
    /// </summary>
    public interface IReservationService
    {
        /// <summary>
        /// Creates a new reservation.
        /// </summary>
        /// <param name="newReservation">
        /// The data required to create the reservation.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly created reservation.
        /// </returns>
        Task<ResponseReservation> AddNewReservation(RequestAddNewReservation newReservation);

        /// <summary>
        /// Retrieves all active reservations.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of active reservations, or <c>null</c> if no active
        /// reservations are available.
        /// </returns>
        Task<List<ResponseReservation>?> GetAllActiveReservation();
    }
}
