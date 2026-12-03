using Entities;
using Entities.DTOs;
using Entities.Enums;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    /// <summary>
    /// Provides repository operations for managing reservation data in the database.
    /// </summary>
    public class ReservationRepository : IReservationRepository
    {
        private readonly CarDealerDbContext _carDealerDbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReservationRepository"/> class.
        /// </summary>
        /// <param name="carDealerDbContext">
        /// The database context used to access reservation data.
        /// </param>
        public ReservationRepository(CarDealerDbContext carDealerDbContext)
        {
            this._carDealerDbContext = carDealerDbContext;
        }

        /// <summary>
        /// Adds a new reservation to the database.
        /// </summary>
        /// <param name="newReservation">
        /// The data required to create the new reservation.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly created reservation.
        /// </returns>
        public async Task<ResponseReservation> AddNewReservation(
            RequestAddNewReservation newReservation)
        {
            Reservation reservation = newReservation.ToReservation();

            await this._carDealerDbContext.Reservations.AddAsync(reservation);

            await this._carDealerDbContext.SaveChangesAsync();

            return reservation.ToResponseReservation();
        }

        /// <summary>
        /// Retrieves all reservations that are currently active.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of active reservations, or <c>null</c> if no active
        /// reservations are available.
        /// </returns>
        public async Task<List<Reservation>?> GetAllActiveReservations()
        {
            List<Reservation>? allReservations = await this.GetAllReservation();

            List<Reservation>? activeReservations =
                allReservations?
                    .Where(r => r.Status == ReservationStatus.active)
                    .ToList();

            return activeReservations;
        }

        /// <summary>
        /// Retrieves all reservations from the database.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of all reservations.
        /// </returns>
        public async Task<List<Reservation>?> GetAllReservation()
        {
            List<Reservation>? reservations =
                await this._carDealerDbContext.Reservations.ToListAsync();

            return reservations;
        }

        /// <summary>
        /// Saves all pending changes to the database.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous save operation.
        /// </returns>
        public async Task SaveChange()
        {
            await this._carDealerDbContext.SaveChangesAsync();
        }
    }
}
