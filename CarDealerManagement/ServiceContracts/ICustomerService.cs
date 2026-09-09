using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts
{
    /// <summary>
    /// Defines the business operations related to customers.
    /// </summary>
    public interface ICustomerService
    {
        /// <summary>
        /// Adds a new customer to the system.
        /// </summary>
        /// <param name="newCustomer">The data required to create the new customer.</param>
        /// <returns>
        /// The newly created customer.
        /// </returns>
        Task<ResponseCustomer> AddNewCustomer(RequestAddCustomer newCustomer);

        /// <summary>
        /// Updates an existing customer's information.
        /// </summary>
        /// <param name="customer">The updated customer data.</param>
        /// <returns>
        /// The updated customer.
        /// </returns>
        Task<ResponseCustomer> UpdateCustomer(UpdateCustomerRequest customer);

        /// <summary>
        /// Searches for customers using their first and last name.
        /// </summary>
        /// <param name="firstName">The first name of the customer.</param>
        /// <param name="lastName">The last name of the customer.</param>
        /// <returns>
        /// A list of customers matching the specified full name,
        /// or null if no matching customers are found.
        /// </returns>
        Task<List<ResponseCustomer>?> SelectCustomerByFullName(
            string firstName,
            string lastName);

        /// <summary>
        /// Retrieves all customers from the system.
        /// </summary>
        /// <returns>
        /// A list of all customers, or null if no customers are available.
        /// </returns>
        Task<List<ResponseCustomer>?> GetAllCustomers();

        /// <summary>
        /// Retrieves a customer using their unique identifier.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer.</param>
        /// <returns>
        /// The requested customer.
        /// </returns>
        Task<ResponseCustomer> GetCustomerById(Guid customerId);
    }
}
