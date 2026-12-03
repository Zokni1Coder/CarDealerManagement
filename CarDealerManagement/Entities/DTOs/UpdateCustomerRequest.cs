using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    /// <summary>
    /// Represents the data required to update an existing customer.
    /// </summary>
    public class UpdateCustomerRequest
    {
        public Guid id { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public DateTime birthDate { get; set; }
        public string? address { get; set; }
        public string? phoneNumber { get; set; }
        public string? email { get; set; }

        /// <summary>
        /// Converts the request data into a <see cref="Customer"/> entity.
        /// </summary>
        /// <returns>
        /// A <see cref="Customer"/> entity containing the updated customer data.
        /// </returns>
        public Customer ToCustomer()
        {
            return new Customer()
            {
              firstName = firstName,
              lastName = lastName,
              birthDate = birthDate,
              address = address,
              phoneNumber = phoneNumber,
              email = email
            };
        }
    }
}
