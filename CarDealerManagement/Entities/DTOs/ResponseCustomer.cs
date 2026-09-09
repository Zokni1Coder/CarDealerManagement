using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    /// <summary>
    /// Represents the customer data returned by the application.
    /// </summary>
    public class ResponseCustomer
    {
        public Guid customerId { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public DateTime birthDate { get; set; }
        public string? address { get; set; }
        public string? phoneNumber { get; set; }
        public string? email { get; set; }
    }

    /// <summary>
    /// Provides extension methods for converting customer entities into response models.
    /// </summary>
    public static class CustomerExtension
    {
        /// <summary>
        /// Converts a <see cref="Customer"/> entity into a <see cref="ResponseCustomer"/> object.
        /// </summary>
        /// <param name="customer">
        /// The customer entity to convert.
        /// </param>
        /// <returns>
        /// A <see cref="ResponseCustomer"/> containing the data of the specified customer.
        /// </returns>
        public static ResponseCustomer ToResponseCustomer(this Customer customer)
        {
            ResponseCustomer responseCustomer = new ResponseCustomer();

            responseCustomer.customerId = customer.id;
            responseCustomer.firstName = customer.firstName;
            responseCustomer.lastName = customer.lastName;
            responseCustomer.address = customer.address;
            responseCustomer.phoneNumber = customer.phoneNumber;
            responseCustomer.birthDate = customer.birthDate;
            responseCustomer.email = customer.email;

            return responseCustomer;
        }
    }
}
