using Entities;
using Entities.DTOs;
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
    /// Provides repository operations for managing customer data in the database.
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        private readonly CarDealerDbContext _carDealerDbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerRepository"/> class.
        /// </summary>
        /// <param name="carsDBContext">
        /// The database context used to access customer data.
        /// </param>
        public CustomerRepository(CarDealerDbContext carsDBContext)
        {
            this._carDealerDbContext = carsDBContext;
        }

        /// <summary>
        /// Adds a new customer to the database.
        /// </summary>
        /// <param name="newCustomer">
        /// The customer to be added.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the newly added customer.
        /// </returns>
        public async Task<ResponseCustomer> AddNewCustomer(Customer newCustomer)
        {
            this._carDealerDbContext.Customers.Add(newCustomer);

            await this._carDealerDbContext.SaveChangesAsync();

            return newCustomer.ToResponseCustomer();
        }

        /// <summary>
        /// Retrieves all customers from the database.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of all customers. The list is empty if no customers
        /// are available.
        /// </returns>
        public async Task<List<ResponseCustomer>?> GetAllCustomers()
        {
            List<ResponseCustomer> response =
                await this._carDealerDbContext.Customers
                    .Select(c => c.ToResponseCustomer())
                    .ToListAsync();

            return response;
        }

        /// <summary>
        /// Retrieves customers matching the specified first and last name.
        /// </summary>
        /// <param name="firstName">
        /// The first name or part of the first name to search for.
        /// </param>
        /// <param name="lastName">
        /// The last name or part of the last name to search for.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains a list of customers matching the specified search criteria.
        /// The list is empty if no matching customers are found.
        /// </returns>
        public async Task<List<ResponseCustomer>?> GetCustomerByFullName(
            string firstName,
            string lastName)
        {
            List<ResponseCustomer> temp = new List<ResponseCustomer>();

            if (firstName != null && lastName != null)
            {
                temp = await this._carDealerDbContext.Customers
                    .Where(c =>
                        c.firstName.Contains(firstName) &&
                        c.lastName.Contains(lastName))
                    .Select(c => c.ToResponseCustomer())
                    .ToListAsync();
            }
            else if (lastName != null)
            {
                temp = await this._carDealerDbContext.Customers
                    .Where(c => c.lastName.Contains(lastName))
                    .Select(c => c.ToResponseCustomer())
                    .ToListAsync();
            }
            else
            {
                temp = await this._carDealerDbContext.Customers
                    .Where(c => c.firstName.Contains(firstName))
                    .Select(c => c.ToResponseCustomer())
                    .ToListAsync();
            }

            return temp;
        }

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
        public async Task<ResponseCustomer?> GetCustomerById(Guid customerID)
        {
            ResponseCustomer? response =
                await this._carDealerDbContext.Customers
                    .Where(c => c.id == customerID)
                    .Select(c => c.ToResponseCustomer())
                    .FirstOrDefaultAsync();

            return response;
        }

        /// <summary>
        /// Updates an existing customer's information in the database.
        /// </summary>
        /// <param name="updateCustomerRequest">
        /// The data containing the updated customer information.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result
        /// contains the updated customer.
        /// </returns>
        public async Task<ResponseCustomer> UpdateCustomer(
            UpdateCustomerRequest updateCustomerRequest)
        {
            Customer? temp =
                await this._carDealerDbContext.Customers
                    .FirstOrDefaultAsync(c => c.id == updateCustomerRequest.id);

            if (temp == null)
            {
                return null;
            }

            temp.firstName = updateCustomerRequest.firstName;
            temp.lastName = updateCustomerRequest.lastName;
            temp.phoneNumber = updateCustomerRequest.phoneNumber;
            temp.email = updateCustomerRequest.email;
            temp.address = updateCustomerRequest.address;
            temp.birthDate = updateCustomerRequest.birthDate;

            await this._carDealerDbContext.SaveChangesAsync();

            return temp.ToResponseCustomer();
        }
    }
}
