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
using System.Text;
using System.Xml.Serialization;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;

//using ServiceTimeOutException = System.ServiceProcess.TimeoutException;

using DataInput         = MaccabiEligibilityWcfServiceLibrary.MaccabiEligibilityServiceReference.EligibilityAndMemberDataInput;
using DataOutput        = MaccabiEligibilityWcfServiceLibrary.MaccabiEligibilityServiceReference.EligibilityAndMemberDataOutput;
using Exceptions        = MaccabiEligibilityWcfServiceLibrary.MaccabiEligibilityServiceReference.Exceptions;
using MacResultMessage  = MaccabiEligibilityWcfServiceLibrary.MaccabiEligibilityServiceReference.ResultMessage;
using MacResultMessages = MaccabiEligibilityWcfServiceLibrary.MaccabiEligibilityServiceReference.ResultMessages;
using PortTypeClient    = MaccabiEligibilityWcfServiceLibrary.MaccabiEligibilityServiceReference.EligibilityManagement_PortTypeClient;
using KHMemberInsurance = MaccabiEligibilityWcfServiceLibrary.MaccabiEligibilityServiceReference.MemberInsurance;   // added

namespace MaccabiEligibilityWcfServiceLibrary
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    //[DataContract]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]   // added
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class MaccabiEligibilityService : IMaccabiEligibilityService
    {
#region CONSTANTS
        private const string NO_OUTPUT_DATA     = "<NO OUTPUT DATA>";
        private const sbyte IDENTIFICATION_TYPE = 1;
        private const sbyte SHIFT_TYPE_CODE     = 1;
        private const sbyte SOURCE_SYSTEM_CODE  = 38;
        private const string MEMBER_ID_CODE_DEF = "0";
        private const string FILENAME_FORMAT    = @"C:\maccabi\WCF_ERRORS\WCF_eligibility_idnum_{0}_{1}.log";
        private const string METHOD_INFO_FORMAT = "WCF Service method: \"GetEligibilityAndMemberData()\"; Data mode: {0}\n\n";
        private const string SECTION_SEPARATOR  = "=======================================================\n\n";
        private const string ERROR_BUILD_FORMAT = "{0}\r\n";
        private const string ERROR_FINAL_FORMAT = "{0}\t{1}\t{2} data input mode\n{3}\n";
        private const string RESULTS_MSG_FORMAT = "\r\n{0}:\r\n{1}\r\n";
        private const string FIELD_ERROR_FORMAT = "InputDataType Class ERROR:\nField \"{0}\" is not defined !";
        private const string FIELD_ERROR_HEADER = "DATA INPUT ERROR";
        private const string WRITE_TO_LOG_ERROR = "Log File Operation Error";
        private const string SERVICE_STATUS_OK  = "WCF Service status is OK";
        private const string LOGFILE_STATUS_OK  = "Log File status is OK";
        private const string NOT_DEFINED_VALUE  = "Not defined (Null)";
        private const string NO_LOGGING_ERRORS  = "No error(s) to log";
        private const string APPLICATION_ERROR  = "MaccabiEligibilityWcfService Invoke Error";

        private static readonly string[] DATA_MODE = { "Partial", "Full" };
#endregion CONSTANTS
        
        enum DataMode : int
        { 
            partial, 
            full 
        };

        private static string WcfServiceStatus;
        private static string ErrLogFileStatus;
        //private static bool isTestMode = true;  // added on 02/04/2015 for test purposes only

        //public DataOutput GetEligibilityAndMemberDataXml(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate, sbyte identificationType = IDENTIFICATION_TYPE)
        public DataOutputIntermediate GetEligibilityAndMemberDataXml(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate, sbyte identificationType/* = IDENTIFICATION_TYPE*/)
        {
            DataOutputIntermediate IntermediateClass = null;
            DataInput input = GetDataInputInstance(orgUnitID, memberID, openMedicalRecordNumber, membershipCardExpireDate, identificationType);    //new DataInput();
            if (input != null)
            {
                DataOutput output = GetDataOutput(input, DataMode.partial);
                if (output != null)
                {
                    IntermediateClass = GetDataOutputIntermediateClass(output);
                }

                return IntermediateClass;   /*output*/ 
            }
            
            return null;
        }

        //public DataOutput GetEligibilityAndMemberDataXmlExt(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate, sbyte identificationType, string memberIdCode = MEMBER_ID_CODE_DEF, sbyte shiftTypeCode = SHIFT_TYPE_CODE, sbyte sourceSystemCode = SOURCE_SYSTEM_CODE)
        public DataOutputIntermediate GetEligibilityAndMemberDataXmlExt(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate, sbyte identificationType, string memberIdCode = MEMBER_ID_CODE_DEF, sbyte shiftTypeCode = SHIFT_TYPE_CODE, sbyte sourceSystemCode = SOURCE_SYSTEM_CODE)
        {
            DataOutputIntermediate IntermediateClass = null;
            DataInput input = GetDataInputInstance(orgUnitID, memberID, openMedicalRecordNumber,
                membershipCardExpireDate, identificationType, memberIdCode, shiftTypeCode, sourceSystemCode);
            if (input != null)
            {
                DataOutput output = GetDataOutput(input, DataMode.full);
                if (output != null)
                {
                    IntermediateClass = GetDataOutputIntermediateClass(output);
                }

                return IntermediateClass; /*output*/
            }

            return null;
        }

        private static DataOutputIntermediate GetDataOutputIntermediateClass(DataOutput output)
        {
            DataOutputIntermediate IntermediateClass = new DataOutputIntermediate();
            //IntermediateClass.Member = new Member();
            //if (IntermediateClass.Member != null)
            //{
            if (IntermediateClass != null)
            {
                if (output.Member != null)
                {
                    IntermediateClass.Member = Member.GetMember(output.Member.BirthDate,
                            output.Member.BirthDateSpecified,
                            output.Member.FirstName,
                            output.Member.LastName,
                            output.Member.Gender,
                            output.Member.HomePhone,
                            output.Member.CellPhone,
                            output.Member.MaritalStatus,
                            output.Member.PaymentType,
                            output.Member.PaymentTypeSpecified,
                            Address.GetAddress(output.Member.MemberAddress.City,
                            output.Member.MemberAddress.ZipCode,
                            output.Member.MemberAddress.Street,
                            output.Member.MemberAddress.HouseNumber,
                            output.Member.MemberAddress.Apartment)
                            );
                }

                if (output.Deductible != null)
                {
                    IntermediateClass.Deductible = Deductible.GetDeductible(output.Deductible.Amount,
                        output.Deductible.AmountSpecified,
                        output.Deductible.DeductibleReferenceCode);
                }

                if (output.Eligibility != null)
                {
                    IntermediateClass.Eligibility = Eligibility.GetEligibility(output.Eligibility.EligibilityReferenceCode,
                        output.Eligibility.EligibilityReferenceCodeSpecified,
                        output.Eligibility.IsEligible,
                        output.Eligibility.IsEligibleSpecified);
                }

                IntermediateClass.EligibilityMessages = GetEligibilityMessages(output.EligibilityMessages);

                IntermediateClass.MemberInsurances = GetMemberInsurances(output.MemberInsurances);

                IntermediateClass.ServiceResultMessages = ServiceResultMessages.GetServiceResultMessages(output.ResultMessages.HasResultMessages, output.ResultMessages.HasResultMessagesSpecified, GetServiceResultMessages(output.ResultMessages.ResultMessage));

                IntermediateClass.WcfAuxiliariaAndSupport = WcfAuxiliariaAndSupport.GetWcfAuxiliariaAndSupportData(WcfServiceStatus, ErrLogFileStatus ?? NO_LOGGING_ERRORS);
            }
            //}

            return IntermediateClass;
        }

        private static EligibilityMessage[] GetEligibilityMessages(Exceptions[] outputEligibilityMessages)
        {
            EligibilityMessage[] eligibilityMessagesArray = null;
            if (outputEligibilityMessages != null && outputEligibilityMessages.Length > 0)
            {
                EligibilityMessages eligibilityMessagesList = new EligibilityMessages();
                foreach (Exceptions outputEligibilityMessage in outputEligibilityMessages)
                {
                    EligibilityMessage eligibilityMessage = EligibilityMessage.GetEligibilityMessage(
                        outputEligibilityMessage.EligibilityResultCode,
                        outputEligibilityMessage.EligibilityResultCodeSpecified,
                        outputEligibilityMessage.ServiceProviderMessage);
                    if (eligibilityMessage != null)
                    {
                        eligibilityMessagesList.Add(eligibilityMessage);
                    }
                }

                eligibilityMessagesArray = eligibilityMessagesList.ToArray();
            }

            return eligibilityMessagesArray;
        }

        private static MemberInsurance[] GetMemberInsurances(KHMemberInsurance[] outputMemberInsurances)
        {
            MemberInsurance[] memberInsuranceArray = null;
            if (outputMemberInsurances != null && outputMemberInsurances.Length > 0)
            {
                MemberInsurances memberInsurancesList = new MemberInsurances();
                foreach (KHMemberInsurance insurance in outputMemberInsurances)
                {
                    MemberInsurance memberInsurance = MemberInsurance.GetMemberInsurance(
                        insurance.Code, 
                        insurance.IsInsuranceExist, 
                        insurance.StartDate, 
                        insurance.EndDate, 
                        insurance.CodeSpecified, 
                        insurance.IsInsuranceExistSpecified, 
                        insurance.StartDateSpecified, 
                        insurance.EndDateSpecified);
                    if (memberInsurance != null)
                    {
                        memberInsurancesList.Add(memberInsurance);
                    }

                    memberInsuranceArray = memberInsurancesList.ToArray();
                }
            }

            return memberInsuranceArray;
        }

        private static ResultMessage[] GetServiceResultMessages(MacResultMessage[] outputResultMessages)
        {
            ResultMessage[] resultMessageArray = null;
            if (outputResultMessages != null && outputResultMessages.Length > 0)
            {
                ResultMessages resultMessagesList = new ResultMessages();
                foreach (MacResultMessage outputResultMessage in outputResultMessages)
                {
                    ResultMessage resultMessage = ResultMessage.GetResultMessage(
                        outputResultMessage.Code,
                        outputResultMessage.Description,
                        outputResultMessage.Message);
                    resultMessagesList.Add(resultMessage);
                }

                resultMessageArray = resultMessagesList.ToArray();
            }

            return resultMessageArray;
        }

        private static DataInput GetDataInputInstance(string orgUnitID, string memberID, string openMedicalRecordNumber, string membershipCardExpireDate = null, sbyte identificationType = IDENTIFICATION_TYPE, string memberIdCode = MEMBER_ID_CODE_DEF, sbyte shiftTypeCode = SHIFT_TYPE_CODE, sbyte sourceSystemCode = SOURCE_SYSTEM_CODE, sbyte? channelCode = null, decimal? employeeNumber = null, decimal? positionID = null, decimal? eligibilityOccupationCode = null, string orderID = null)
        {
            return new DataInput()
            {
                EmployeeNumber              = employeeNumber,
                PositionID                  = positionID,
                OrgUnitID                   = Convert.ToDecimal(orgUnitID),
                MemberID                    = memberID,
                MemberIDCode                = memberIdCode,
                IdentificationType          = identificationType,
                MembershipCardExpireDate    = membershipCardExpireDate,
                ShiftTypeCode               = shiftTypeCode,
                SourceSystemCode            = sourceSystemCode,
                OpenMedicalRecordNumber     = (long)Convert.ToInt64(openMedicalRecordNumber),
                EligibilityOccupationCode   = eligibilityOccupationCode,
                ChannelCode                 = channelCode,
                OrderID                     = orderID
            };
        }

        private DataOutput GetDataOutput(DataInput input, DataMode mode)
        {
            string error = null;
            DataOutput output = null;
            PortTypeClient portClient = new PortTypeClient();
            
            if (portClient != null)
            {
                try
                {
                    portClient.Open();
                    if (portClient.State == CommunicationState.Opened)
                    {
                        //portClient.DisplayInitializationUI(); // commented on 02/04/2015 for test
                        output = portClient.eligibilityAndMemberData(input);
                        if (output != null)
                        {
                            MacResultMessages result = output.ResultMessages;
                            if (result != null)
                            {
                                MacResultMessage[] messages = result.ResultMessage;
                                if (messages != null && messages.Length > 0)
                                {
                                    error = RetrieveResultMessage(messages);
                                }
                            }
                        }
                    }
                }
                catch (FaultException<PortTypeClient> fex)
                {
                    error = GetFaultExceptionMessage(fex);
                }
                catch (FaultException fex)
                {
                    error = GetFaultExceptionMessage(fex);
                }
                catch (InvalidCastException ex)
                {
                    error = GetFullErrorMessage(ex);
                }
                catch (InvalidOperationException ex)
                {
                    error = GetFullErrorMessage(ex);
                }
                catch (ArgumentException ex)
                {
                    error = GetFullErrorMessage(ex);
                }
                catch (FormatException ex)
                {
                    error = GetFullErrorMessage(ex);
                }
                catch (TimeoutException ex)
                {
                    error = GetFullErrorMessage(ex);
                }
                catch (EndpointNotFoundException ex)
                {
                    error = GetFullErrorMessage(ex);
                }
                catch (CommunicationException ex)
                {
                    error = GetFullErrorMessage(ex);
                }
                catch (Exception ex)
                {
                    error = GetFullErrorMessage(ex);
                }
                finally
                {
                    if (portClient.State != CommunicationState.Closed)  // condition added on 11/03/2015
                    {
                        portClient.Close();
                    }
                    if (!string.IsNullOrEmpty(error))
                    {
                        WcfServiceStatus = error;
                        WriteErrorToLog(mode, input.OrgUnitID, input.MemberID, error);
#if DEBUG
                        MessageBox.Show(error, APPLICATION_ERROR);
#endif
                        //if (isTestMode)
                        //{
                        //    MessageBox.Show(error, APPLICATION_ERROR);
                        //}
                    }
                    else
                    {
                        WcfServiceStatus = SERVICE_STATUS_OK;
                    }
                }
            }

            return output;
        }

        private static string GetFullErrorMessage(Exception ex)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("ERROR: ");
            sb.AppendFormat(ERROR_BUILD_FORMAT, ex.Message);
            if (ex.InnerException != null)
            {
                sb.AppendFormat(ERROR_BUILD_FORMAT, ex.InnerException.Message);
                if (ex.InnerException.InnerException != null)
                {
                    sb.AppendFormat(ERROR_BUILD_FORMAT, ex.InnerException.InnerException.Message);
                }
            }

            return sb.ToString();
        }

        private static string GetFaultExceptionMessage(FaultException fex)
        {
            if (fex == null)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("MaccabiEligibilityWcfService Fault Exception\r\n");
            sb.AppendFormat("SOAP Action : {0}\r\n", fex.Action ?? string.Empty);
            sb.AppendFormat("Source : {0}\r\n", fex.Source ?? string.Empty);
            sb.AppendFormat("Method : {0}\r\n", fex.TargetSite.Name ?? string.Empty);
            sb.AppendFormat("Message : {0}\r\n", fex.Message);
            if (fex.InnerException != null)
            {
                sb.AppendFormat("\t - {0}\r\n", fex.InnerException.Message);
                if (fex.InnerException.InnerException != null)
                {
                    sb.AppendFormat("\t\t - {0}\r\n", fex.InnerException.InnerException.Message);
                }
            }
            sb.AppendFormat("Stack Trace : {0}\r\n", fex.StackTrace);


            return sb.ToString();
        }

        private static void WriteErrorToLog(DataMode dataMode, decimal? orgUnitId, string memberId, string status)
        {
            string fileName = string.Format(FILENAME_FORMAT, orgUnitId, memberId);
            string error = null;
            using (StreamWriter writer = new StreamWriter(fileName, false)) // parameter "append" is declared as false instead of true
            {
                if (writer != null)
                {
                    try
                    {
                        writer.WriteLine(string.Format(ERROR_FINAL_FORMAT,
                            DateTime.Now.ToShortDateString(),
                            DateTime.Now.ToShortTimeString(),
                            DATA_MODE[(int)dataMode],
                            status));
                    }
                    catch (DirectoryNotFoundException ex)
                    {
                        error = ex.Message;
                    }
                    catch (FileNotFoundException ex)
                    {
                        error = ex.Message;
                    }
                    catch (IOException ex)
                    {
                        error = ex.Message;
                    }
                    catch (Exception ex)
                    {
                        error = ex.Message;
                    }
                    finally
                    {
                        if (writer != null)
                        {
                            writer.Close();
                        }
                        if (!string.IsNullOrEmpty(error))
                        {
                            MessageBox.Show(error, WRITE_TO_LOG_ERROR);
                            ErrLogFileStatus = error;
                        }
                        else
                        {
                            ErrLogFileStatus = LOGFILE_STATUS_OK;
                        }
                    }
                }
            }
        }

        private string RetrieveResultMessage(MacResultMessage[] messages)
        {
            StringBuilder sb = new StringBuilder();
            foreach (MacResultMessage message in messages)
            {
                sb.AppendFormat(RESULTS_MSG_FORMAT, message.Message, message.Description);
            }

            return sb.ToString();
        }

        private void TestDataOutput(DataOutput output)
        {
            StringBuilder sb = new StringBuilder();
            if (sb == null)
            {
                return;
            }

            sb.Append("Deductible\r\n");
            sb.AppendFormat("\tDeductible.Amount = {0}\r\n", output.Deductible.Amount.HasValue ? output.Deductible.Amount.ToString() : NOT_DEFINED_VALUE);
            sb.AppendFormat("\tDeductible.AmountSpecified = {0}\r\n", output.Deductible.AmountSpecified);
            sb.AppendFormat("\tDeductible.DeductibleReferenceCode = {0}\r\n", output.Deductible.DeductibleReferenceCode ?? NOT_DEFINED_VALUE);

            sb.Append("Eligibility\r\n");
            sb.AppendFormat("\tEligibility.EligibilityReferenceCode = {0}\r\n", output.Eligibility.EligibilityReferenceCode.HasValue ? output.Eligibility.EligibilityReferenceCode.ToString() : NOT_DEFINED_VALUE);
            sb.AppendFormat("\tEligibility.EligibilityReferenceCodeSpecified = {0}\r\n", output.Eligibility.EligibilityReferenceCodeSpecified);
            sb.AppendFormat("\tEligibility.IsEligible = {0}\r\n", output.Eligibility.IsEligible.HasValue ? output.Eligibility.IsEligible.ToString() : NOT_DEFINED_VALUE);
            sb.AppendFormat("\tEligibility.IsEligibleSpecified = {0}\r\n", output.Eligibility.IsEligibleSpecified);

            sb.Append("EligibilityMessages\r\n");
            if (output.EligibilityMessages != null && output.EligibilityMessages.Length > 0)
            {
                foreach (Exceptions exception in output.EligibilityMessages)
                {
                    sb.AppendFormat("\tEligibilityMessages.EligibilityResultCode = {0}\r\n", exception.EligibilityResultCode.HasValue ? exception.EligibilityResultCode.ToString() : NOT_DEFINED_VALUE);
                    sb.AppendFormat("\tEligibilityMessages.EligibilityResultCodeSpecified = {0}\r\n", exception.EligibilityResultCodeSpecified);
                    sb.AppendFormat("\tEligibilityMessages.ServiceProviderMessage = {0}\r\n", exception.ServiceProviderMessage ?? NOT_DEFINED_VALUE);
                }
            }
            else
            {
                sb.AppendFormat("\t{0}\r\n", NOT_DEFINED_VALUE);
            }

            sb.Append("Member\r\n");
            sb.AppendFormat("\tMember.BirthDate = {0}\r\n", output.Member.BirthDate.HasValue ? ((DateTime)output.Member.BirthDate).ToShortDateString() : NOT_DEFINED_VALUE);
            sb.AppendFormat("\tMember.BirthDateSpecified = {0}\r\n", output.Member.BirthDateSpecified);
            sb.AppendFormat("\tMember.FirstName = {0}\r\n", output.Member.FirstName ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\tMember.LastName = {0}\r\n", output.Member.LastName ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\tMember.Gender = {0}\r\n", output.Member.Gender ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\tMember.HomePhone = {0}\r\n", output.Member.HomePhone ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\tMember.CellPhone = {0}\r\n", output.Member.CellPhone ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\tMember.MaritalStatus = {0}\r\n", output.Member.MaritalStatus ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\tMember.PaymentType = {0}\r\n", output.Member.PaymentType.HasValue ? output.Member.PaymentType.ToString() : NOT_DEFINED_VALUE);
            sb.AppendFormat("\tMember.PaymentTypeSpecified = {0}\r\n", output.Member.PaymentTypeSpecified);
            sb.Append("\tMember.MemberAddress\r\n");
            sb.AppendFormat("\t\tMember.MemberAddress.City = {0}\r\n", output.Member.MemberAddress.City ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\t\tMember.MemberAddress.ZipCode = {0}\r\n", output.Member.MemberAddress.ZipCode ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\t\tMember.MemberAddress.Street = {0}\r\n", output.Member.MemberAddress.Street ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\t\tMember.MemberAddress.HouseNumber = {0}\r\n", output.Member.MemberAddress.HouseNumber ?? NOT_DEFINED_VALUE);
            sb.AppendFormat("\t\tMember.MemberAddress.Apartment = {0}\r\n", output.Member.MemberAddress.Apartment ?? NOT_DEFINED_VALUE);

            sb.Append("MemberInsurances\r\n");
            if (output.MemberInsurances != null && output.MemberInsurances.Length > 0)
            {
                foreach (KHMemberInsurance insurance in output.MemberInsurances)
                {
                    sb.AppendFormat("\tMemberInsurances.Code = {0}\r\n", insurance.Code.HasValue ? insurance.Code.ToString() : NOT_DEFINED_VALUE);
                    sb.AppendFormat("\tMemberInsurances.CodeSpecified = {0}\r\n", insurance.CodeSpecified);
                    sb.AppendFormat("\tMemberInsurances.EndDate = {0}\r\n", insurance.EndDate.HasValue ? ((DateTime) insurance.EndDate).ToShortDateString() : NOT_DEFINED_VALUE);
                    sb.AppendFormat("\tMemberInsurances.EndDateSpecified = {0}\r\n", insurance.EndDateSpecified);
                    sb.AppendFormat("\tMemberInsurances.IsEnsuranceExist = {0}\r\n", insurance.IsInsuranceExist.HasValue ? insurance.IsInsuranceExist.ToString() : NOT_DEFINED_VALUE);
                    sb.AppendFormat("\tMemberInsurances.IsEnsuranceExistSpecified = {0}\r\n", insurance.IsInsuranceExistSpecified);
                    sb.AppendFormat("\tMemberInsurances.StartDate = {0}\r\n", insurance.StartDate.HasValue ? ((DateTime) insurance.StartDate).ToShortDateString() : NOT_DEFINED_VALUE);
                    sb.AppendFormat("\tMemberInsurances.StartDateSpecified = {0}\r\n", insurance.StartDateSpecified);
                }
            }
            else 
            {
                sb.AppendFormat("\t{0}\r\n", NOT_DEFINED_VALUE);
            }

            sb.Append("ResultMessages\r\n");
            sb.AppendFormat("\tResultMessages.HasResultMessages = {0}\r\n", output.ResultMessages.HasResultMessages.HasValue ? output.ResultMessages.HasResultMessages.ToString() : NOT_DEFINED_VALUE);
            sb.AppendFormat("\tResultMessages.HasResultMessagesSpecified = {0}\r\n", output.ResultMessages.HasResultMessagesSpecified);
            sb.Append("\tResultMessages.ResultMessages\r\n");
            if (output.ResultMessages.ResultMessage != null && output.ResultMessages.ResultMessage.Length > 0)
            {
                foreach (MacResultMessage message in output.ResultMessages.ResultMessage)
                {
                    sb.AppendFormat("\t\tResultMessages.ResultMessage.Code = {0}\r\n", message.Code);
                    sb.AppendFormat("\t\tResultMessages.ResultMessage.Description = {0}\r\n", message.Description);
                    sb.AppendFormat("\t\tResultMessages.ResultMessage.Message = {0}\r\n", message.Message);
                }
            }
            else
            {
                sb.AppendFormat("\t\t{0}\r\n", NOT_DEFINED_VALUE);
            }

            string result = sb.ToString();
            if (!string.IsNullOrEmpty(result))
            {
                MessageBox.Show(result, "Output Data");
            }
        }

        public static string GetWcfServiceStatus()
        {
            return WcfServiceStatus;
        }

        public static string GetErrLogFileStatus()
        {
            return ErrLogFileStatus;
        }

    }
}
