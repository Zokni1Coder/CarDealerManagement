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
    /// Provides services for managing customer data, including creating,
    /// retrieving, searching, and updating customers.
    /// </summary>
    public class CustomerService : ICustomerService
    {
        private ICustomerRepository _customerRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerService"/> class.
        /// </summary>
        /// <param name="customerRepository">
        /// The repository used to access and manage customer data.
        /// </param>
        public CustomerService(ICustomerRepository customerRepository)
        {
            this._customerRepository = customerRepository;
        }

        /// <summary>
        /// Creates and adds a new customer to the system.
        /// </summary>
        /// <param name="newCustomer">
        /// The data required to create the new customer.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly created customer.
        /// </returns>
        public async Task<ResponseCustomer> AddNewCustomer(RequestAddCustomer newCustomer)
        {
            ResponseCustomer? response = await this._customerRepository.AddNewCustomer(newCustomer.ToCustomer());

            return response;
        }

        /// <summary>
        /// Retrieves all customers from the system.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of all customers, or <c>null</c> if no customers are available.
        /// </returns>
        public async Task<List<ResponseCustomer>?> GetAllCustomers()
        {
            List<ResponseCustomer>? response = await this._customerRepository.GetAllCustomers();

            return response;
        }

        /// <summary>
        /// Retrieves a customer by their unique identifier.
        /// </summary>
        /// <param name="customerId">
        /// The unique identifier of the customer.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the requested customer.
        /// </returns>
        public async Task<ResponseCustomer> GetCustomerById(Guid customerId)
        {
            ResponseCustomer? response = await this._customerRepository.GetCustomerById(customerId);

            return response;
        }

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
        /// contains a list of customers matching the specified full name,
        /// or <c>null</c> if no matching customers are found.
        /// </returns>
        public async Task<List<ResponseCustomer>?> SelectCustomerByFullName(string firstName, string lastName)
        {
            List<ResponseCustomer>? response = await this._customerRepository.GetCustomerByFullName(firstName, lastName);

            return response;
        }

        /// <summary>
        /// Updates an existing customer's information.
        /// </summary>
        /// <param name="customer">
        /// The customer data to update.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the updated customer.
        /// </returns>
        public async Task<ResponseCustomer> UpdateCustomer(UpdateCustomerRequest customer)
        {
            ResponseCustomer response = await this._customerRepository.UpdateCustomer(customer);

            return response;
        }
    }
}