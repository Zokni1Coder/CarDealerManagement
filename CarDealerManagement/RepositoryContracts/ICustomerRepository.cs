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
    /// Defines the repository operations for managing customer data.
    /// </summary>
    public interface ICustomerRepository
    {
        /// <summary>
        /// Adds a new customer to the data source.
        /// </summary>
        /// <param name="newCustomer">
        /// The customer to be added.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly added customer.
        /// </returns>
        Task<ResponseCustomer> AddNewCustomer(Customer newCustomer);

        /// <summary>
        /// Retrieves customers matching the specified first and last name.
        /// </summary>
        /// <param name="firstName">
        /// The first name of the customer.
        /// </param>
        /// <param name="lastName">
        /// The last name of the customer.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of matching customers, or <c>null</c> if no matching
        /// customers are found.
        /// </returns>
        Task<List<ResponseCustomer>?> GetCustomerByFullName(
            string firstName,
            string lastName);

        /// <summary>
        /// Updates an existing customer's information.
        /// </summary>
        /// <param name="updateCustomerRequest">
        /// The data containing the updated customer information.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the updated customer.
        /// </returns>
        Task<ResponseCustomer> UpdateCustomer(
            UpdateCustomerRequest updateCustomerRequest);

        /// <summary>
        /// Retrieves all customers from the data source.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of all customers, or <c>null</c> if no customers
        /// are available.
        /// </returns>
        Task<List<ResponseCustomer>?> GetAllCustomers();

        /// <summary>
        /// Retrieves a customer by their unique identifier.
        /// </summary>
        /// <param name="customerID">
        /// The unique identifier of the customer.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the requested customer, or <c>null</c> if the customer
        /// could not be found.
        /// </returns>
        Task<ResponseCustomer?> GetCustomerById(Guid customerID);
    }
}
