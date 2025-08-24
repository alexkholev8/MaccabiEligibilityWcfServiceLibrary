using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary
{
    public partial class Address
    {
#region fields
        private string city;
        private string street;
        private string zipCode;
        private string houseNumber;
        private string apartment;
#endregion fields

#region properties
        public string Street
        {
            get { return this.street; } 
            set { this.street = value; }
        }

        public string City
        {
            get { return this.city; }
            set { this.city = value; }
        }

        public string ZipCode
        {
            get { return this.zipCode; }
            set { this.zipCode = value; }
        }

        public string HouseNumber
        {
            get { return this.houseNumber; }
            set { this.houseNumber = value; }
        }

        public string Apartment
        {
            get { return this.apartment; }
            set { this.apartment = value; }
        }

#endregion properties

#region constructors
        public Address() { }

        public Address(string city, string zipCode, string street, string houseNumber, string apartment)
        {
            this.city           = city;
            this.zipCode        = zipCode;
            this.street         = street;
            this.houseNumber    = houseNumber;
            this.apartment      = apartment;
        }
#endregion constructors

#region class_factory
        public static Address GetAddress(string city, string zipCode, string street, string houseNumber, string apartment)
        {
            return new Address
            {
                City        = city,
                ZipCode     = zipCode,
                Street      = street,
                HouseNumber = houseNumber,
                Apartment   = apartment
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
