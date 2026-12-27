using System.Data;
using Microsoft.Data.SqlClient;

namespace ARMSDALayer;

public class CreditCardDAO : ICreditCardDAO
{
        //=================================================================
        //Name:         GetRecordByID(key) Method
        //Purpose:      Methods that performs the LOADING of Data Access  
        //              using ADO.NET Library. The Method retrieves a 
        //              CreditCard RECORD based on Credit Card Number ID 
        //              or primary key as parameter which is used to construct 
        //              the SELECT query.
        //Parameter:    The key/ID of the object to load. Credit Card Number.
        //Return Value: A populated Data Transfer Object POINTER if record  
        //              loaded from database, or a NULL otherwise.
        //              Because the return value can be a NULL if record not found,
        //              we need to mark the return type as NULLABLE REFERENCE,
        //              therefore we use the Question Mark (?) operator in the 
        //              return type in the method declaration.
        //Error-code:   Trap for GENERAL EXCEPTION? 
        //              and RE-TROW EXCEPTION so that calling program can handle
        public CreditCardDTO? GetRecordByID(string key)
        {

            //Step 1-GET the Connection from SQLServerDAOFactory Object & Create ADO SqlConnection Object
            SqlConnection objConn = new SqlConnection(SQLServerDAOFactory.ConnectionString());

            //Step A-Start Error Trapping
            try
            {
                //Step 2-Open connection
                objConn.Open();

                //Step 3-Create SQL string
                 string strSQL = "SELECT CREDITCARD.CreditCardNumber, " +
                "CREDITCARD.CreditCardOwnerName, " +
                "CREDITCARD.CreditCardProcessingMerchantServiceCompanyCode, " +
                "CREDITCARDPROCESSINGMERCHANTSERVICECOMPANY.CreditCardProcessingMerchantServiceCompanyName, " +
                "CREDITCARD.CreditCardNetworkCompanyCode, CREDITCARDNETWORKCOMPANY.CreditCardNetworkCompanyName, " +
                "CREDITCARD.CreditCardIssuingBankCode, CREDITCARDISSUINGBANK.CreditCardIssuingBankName,  " +
                "CREDITCARD.CreditCardCorporateMerchantBankCode, " +
                "CREDITCARDCORPORATEMERCHANTBANK.CreditCardCorporateMerchantBankName, " +
                "CREDITCARD.ExpDate, CREDITCARD.AddressLine1, CREDITCARD.AddressLine2, CREDITCARD.City, " +
                "CREDITCARD.StateCode, CREDITCARD.ZipCode, CREDITCARD.Country, " +
                "CREDITCARD.CreditCardLimit, CREDITCARD.CreditCardAvailableCredit, CREDITCARD.ActivationStatus " +
                "FROM CREDITCARD, CREDITCARDPROCESSINGMERCHANTSERVICECOMPANY, " +
                "CREDITCARDNETWORKCOMPANY, CREDITCARDISSUINGBANK, CREDITCARDCORPORATEMERCHANTBANK " +
                "WHERE CREDITCARD.CreditCardProcessingMerchantServiceCompanyCode = " +
                "CREDITCARDPROCESSINGMERCHANTSERVICECOMPANY.CreditCardProcessingMerchantServiceCompanyCode AND " +
                "CREDITCARD.CreditCardNetworkCompanyCode = CREDITCARDNETWORKCOMPANY.CreditCardNetworkCompanyCode AND " +
                "CREDITCARD.CreditCardIssuingBankCode = CREDITCARDISSUINGBANK.CreditCardIssuingBankCode AND " +
                "CREDITCARD.CreditCardCorporateMerchantBankCode = CREDITCARDCORPORATEMERCHANTBANK.CreditCardCorporateMerchantBankCode AND " +
                "CREDITCARD.CreditCardNumber = @CreditCardNumber;";

                //Step 4-Create Command object, pass query and connection object
                using SqlCommand objCmd = new SqlCommand(strSQL, objConn);

                //Step 5-SET CommandType Property to text since we have a query string & NOT a Stored-Procedure
                //For stored procedures syntax is objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.CommandType = CommandType.Text;

                //Step 6-Add Parameter to. NOTE WE ARE ASSIGNING METHOD PARAMETER
                objCmd.Parameters.Add("@CreditCardNumber", SqlDbType.VarChar).Value = key;

                //Step 7-Create DATAREADER POINTER & Execute Query via
                //COMMAND OBJECT ExecuteReader Method which returns a populated
                //DATAREADER OBJECT with the results of the query
                using SqlDataReader objDR = objCmd.ExecuteReader();

                //Step 8-Test to make sure there is data in the DataReader Object
                if (objDR.HasRows)
                {
                    //Step 8a-Create Data Transfer Object
                    CreditCardDTO objDTO = new CreditCardDTO();

                    //Step 8b-Call Read() Method to point and read the first record
                    objDR.Read();

                    //Step 8c-Extract data from a row s Object Populates itself.
                    //IMPORTANT! Note that data must be extracted in the ORDER 
                    //in which the QUERY RETURNS THE DATA.
                    objDTO.CreditCardNumber = objDR.GetString(0);
                    objDTO.CreditCardOwnerName = objDR.GetString(1);
                    objDTO.CreditCardProcessingMerchantServiceCompanyCode = objDR.GetByte(2);
                    objDTO.CreditCardProcessingMerchantServiceCompanyName = objDR.GetString(3);
                    objDTO.CreditCardNetworkCompanyCode = objDR.GetByte(4);
                    objDTO.CreditCardNetworkCompanyName = objDR.GetString(5);
                    objDTO.CreditCardIssuingBankCode = objDR.GetByte(6);
                    objDTO.CreditCardIssuingBankName = objDR.GetString(7);
                    objDTO.CreditCardCorporateMerchantBankCode = objDR.GetByte(8);
                    objDTO.CreditCardCorporateMerchantBankName = objDR.GetString(9);
                    objDTO.ExpDate = DateOnly.FromDateTime(objDR.GetDateTime(10));
                    objDTO.AddressLine1 = objDR.GetString(11);
                    objDTO.AddressLine2 = objDR.IsDBNull(12) ? string.Empty : objDR.GetString(12);
                    objDTO.City = objDR.GetString(13);
                    objDTO.StateCode = objDR.GetString(14);
                    objDTO.ZipCode = objDR.GetString(15);
                    objDTO.Country = objDR.GetString(16);
                    objDTO.CreditCardLimit = objDR.GetDecimal(17);
                    objDTO.CreditCardAvailableCredit = objDR.GetDecimal(18);
                    objDTO.CreditCardActivationStatus = objDR.GetBoolean(19);

                    //Step 8d-Terminate ADO Objects


                    //Step 8e- Return a fully populated with CreditCard information Data Transfer Object
                    return objDTO;

                }//End of If
                else {
                    //Step 9 - Record not found

                    //Step 9a-Terminate ADO Objects


                    //Step 9b- return null since no data found
                    return null;

                }//End of Else

            }//End of try

            //Step B-Trap for BO, App & General Exceptions
            catch (Exception objE)
            {
                //Step C- throw system exception since run time error has occurred.
                throw new Exception("Unexpected error in CreditCardDAO.GetRecordByID: " + objE.Message, objE);
            }
            finally
            {
                //Step 11-Terminate connection
                objConn.Close();
                objConn.Dispose();
    
            }

        }//End of GetRecordByID
}
