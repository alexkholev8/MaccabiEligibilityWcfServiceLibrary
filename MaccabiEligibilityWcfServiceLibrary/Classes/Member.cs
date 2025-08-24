using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary/*.Classes*/
{
    public partial class Member
    {
#region fields
        private DateTime? birthDate;
        private bool birthDateSpecified;
        private string firstName;
        private string lastName;
        private string gender;
        private string homePhone;
        private string cellPhone;
        private string maritalStatus;
        private sbyte? paymentType;
        private bool paymentTypeSpecified;
        private Address address;
#endregion fields

#region properties
        public Address MemberAddress
        {
            get { return this.address; }
            set { this.address = value; }
        }

        public DateTime? BirthDate
        {
            get { return this.birthDate; }
            set { this.birthDate = value; }
        }

        public bool BirthDateSpecified
        {
            get { return this.birthDateSpecified; }
            set { this.birthDateSpecified = value; }
        }

        public string FirstName
        {
            get { return this.firstName; }
            set { this.firstName = value; }
        }

        public string LastName
        {
            get { return this.lastName; }
            set { this.lastName = value; }
        }

        public string Gender
        {
            get { return this.gender; }
            set { this.gender = value; }
        }

        public string HomePhone
        {
            get { return this.homePhone; }
            set { this.homePhone = value; }
        }

        public string CellPhone
        {
            get { return this.cellPhone; }
            set { this.cellPhone = value; }
        }

        public string MaritalStatus
        {
            get { return this.maritalStatus; }
            set { this.maritalStatus = value; }
        }

        public sbyte? PaymentType
        {
            get { return this.paymentType; }
            set { this.paymentType = value; }
        }

        public bool PaymentTypeSpecified
        {
            get { return this.paymentTypeSpecified; }
            set { this.paymentTypeSpecified = value; }
        }
#endregion propereties

#region constructors
        public Member() { }

        public Member(DateTime? birthDate, bool birthDateSpecified, string firstName, string lastName, string gender, string homePhone, string cellPhone, string maritalStatus, sbyte? paymentType, bool paymentTypeSpecified, Address address)
        { 
            this.birthDate              = birthDate;
            this.birthDateSpecified     = birthDateSpecified;
            this.firstName              = firstName;
            this.lastName               = lastName;
            this.gender                 = gender;
            this.homePhone              = homePhone;
            this.cellPhone              = cellPhone;
            this.maritalStatus          = maritalStatus;
            this.paymentType            = paymentType;
            this.paymentTypeSpecified   = paymentTypeSpecified;
            this.address                = address;
        }
#endregion constructors

#region class_factory
        public static Member GetMember(DateTime? birthDate, bool birthDateSpecified, string firstName, string lastName, string gender, string homePhone, string cellPhone, string maritalStatus, sbyte? paymentType, bool paymentTypeSpecified, Address address)
        {
            return new Member
            {
                BirthDate = birthDate,
                BirthDateSpecified = birthDateSpecified,
                FirstName   = firstName,
                LastName    = lastName,
                Gender = gender,
                HomePhone   = homePhone,
                CellPhone = cellPhone,
                MaritalStatus   = maritalStatus,
                PaymentType = paymentType,
                PaymentTypeSpecified = paymentTypeSpecified,
                MemberAddress = address
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
