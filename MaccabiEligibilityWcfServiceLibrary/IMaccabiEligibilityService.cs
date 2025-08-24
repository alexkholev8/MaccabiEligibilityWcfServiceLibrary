using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
//using System.ServiceModel.Channels;
using System.ServiceModel.Activation;   // added on 05/04/12
using System.Diagnostics;               // added on 05/04/12
using System.Runtime.Serialization;     // added on 05/04/12
using System.Configuration;
using System.Xml.Serialization;
using System.Text;
using System.ComponentModel;

using DataOutput    = MaccabiEligibilityWcfServiceLibrary.MaccabiEligibilityServiceReference.EligibilityAndMemberDataOutput;

namespace MaccabiEligibilityWcfServiceLibrary
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IMaccabiEligibilityService
    {
        // TODO: Add your service operations here
        [OperationContract]
        [FaultContract(typeof(EndpointNotFoundException))]
        [FaultContract(typeof(CommunicationException))]
        //DataOutput GetEligibilityAndMemberDataXml(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate, sbyte identificationType = 1);
        DataOutputIntermediate GetEligibilityAndMemberDataXml(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate, sbyte identificationType/* = 1*/);

        [OperationContract]
        //DataOutput GetEligibilityAndMemberDataXmlExt(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate, sbyte identificationType, string memberIdCode = "0", sbyte shiftTypeCode = 1, sbyte sourceSystemCode = 38);
        DataOutputIntermediate GetEligibilityAndMemberDataXmlExt(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate, sbyte identificationType, string memberIdCode = "0", sbyte shiftTypeCode = 1, sbyte sourceSystemCode = 38);
    }

    [DataContract]
    public class DataOutputIntermediate
    {
        [DataMember]
        public Member Member
        {
            get;
            set;
        }

        [DataMember]
        public Deductible Deductible
        {
            get;
            set;
        }

        [DataMember]
        public Eligibility Eligibility
        {
            get;
            set;
        }

        [DataMember]
        public EligibilityMessage[] EligibilityMessages
        {
            get;
            set;
        }

        [DataMember]
        public MemberInsurance[] MemberInsurances
        {
            get;
            set;
        }

        [DataMember]
        public ServiceResultMessages ServiceResultMessages
        {
            get;
            set;
        }

        [IgnoreDataMember]    // optional - auxiliaria and support
        public WcfAuxiliariaAndSupport WcfAuxiliariaAndSupport
        {
            get;
            set;
        }
    }

}
