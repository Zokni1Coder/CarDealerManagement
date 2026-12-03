using Entities;
using Entities.DTOs;
using RepositoryContracts;
using ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    /// <summary>
    /// Provides services for managing vehicle reservations.
    /// </summary>
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReservationService"/> class.
        /// </summary>
        /// <param name="reservationRepository">
        /// The repository used to access and manage reservation data.
        /// </param>
        public ReservationService(IReservationRepository reservationRepository)
        {
            this._reservationRepository = reservationRepository;
        }

        /// <summary>
        /// Creates and adds a new reservation to the system.
        /// </summary>
        /// <param name="newReservation">
        /// The data required to create the new reservation.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly created reservation.
        /// </returns>
        public async Task<ResponseReservation> AddNewReservation(RequestAddNewReservation newReservation)
        {
            ResponseReservation response = await this._reservationRepository.AddNewReservation(newReservation);

            return response;
        }

        /// <summary>
        /// Retrieves all active reservations and checks whether they have expired.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of active reservations, or <c>null</c> if no active
        /// reservations are available.
        /// </returns>
        public async Task<List<ResponseReservation>?> GetAllActiveReservation()
        {
            List<Reservation>? activeReservations = await this._reservationRepository.GetAllActiveReservations();

            foreach (Reservation reservation in activeReservations)
            {
                reservation.CheckExpiration();
            }

            await this._reservationRepository.SaveChange();

            List<ResponseReservation>? responseReservations = activeReservations.Select(r => r.ToResponseReservation()).ToList();
            
            return responseReservations;
        }
    }
}
