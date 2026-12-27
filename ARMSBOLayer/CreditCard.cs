using System;
using System.Collections.Generic;
using System.IO;
using ARMSDALayer;

namespace ARMSBOLayer
{
    public class CreditCard
    {
        // PRIVATE INSTANCE DATA

        private string _CreditCardNumber;
        private string _CreditCardOwnerName;

        private byte _CreditCardProcessingMerchantServiceCompanyCode;
        private string _CreditCardProcessingMerchantServiceCompanyName;

        private byte _CreditCardNetworkCompanyCode;
        private string _CreditCardNetworkCompanyName;

        private byte _CreditCardIssuingBankCode;
        private string _CreditCardIssuingBankName;

        private byte _CreditCardCorporateMerchantBankCode;
        private string _CreditCardCorporateMerchantBankName;

        private DateTime _ExpDate;
        private string _AddressLine1;
        private string _AddressLine2;
        private string _City;
        private string _StateCode;
        private string _ZipCode;
        private string _Country;

        private decimal _CreditCardLimit;
        private decimal _CreditCardAvailableCredit;
        private bool _CreditCardActivationStatus;

        // PUBLIC PROPERTIES

        public string CreditCardNumber
        {
            get { return _CreditCardNumber; }
            set { _CreditCardNumber = value; }
        }

        public string CreditCardOwnerName
        {
            get { return _CreditCardOwnerName; }
            set { _CreditCardOwnerName = value; }
        }

        public byte CreditCardProcessingMerchantServiceCompanyCode
        {
            get { return _CreditCardProcessingMerchantServiceCompanyCode; }
            set { _CreditCardProcessingMerchantServiceCompanyCode = value; }
        }

        public string CreditCardProcessingMerchantServiceCompanyName
        {
            get { return _CreditCardProcessingMerchantServiceCompanyName; }
            set { _CreditCardProcessingMerchantServiceCompanyName = value; }
        }

        public byte CreditCardNetworkCompanyCode
        {
            get { return _CreditCardNetworkCompanyCode; }
            set { _CreditCardNetworkCompanyCode = value; }
        }

        public string CreditCardNetworkCompanyName
        {
            get { return _CreditCardNetworkCompanyName; }
            set { _CreditCardNetworkCompanyName = value; }
        }

        public byte CreditCardIssuingBankCode
        {
            get { return _CreditCardIssuingBankCode; }
            set { _CreditCardIssuingBankCode = value; }
        }

        public string CreditCardIssuingBankName
        {
            get { return _CreditCardIssuingBankName; }
            set { _CreditCardIssuingBankName = value; }
        }

        public byte CreditCardCorporateMerchantBankCode
        {
            get { return _CreditCardCorporateMerchantBankCode; }
            set { _CreditCardCorporateMerchantBankCode = value; }
        }

        public string CreditCardCorporateMerchantBankName
        {
            get { return _CreditCardCorporateMerchantBankName; }
            set { _CreditCardCorporateMerchantBankName = value; }
        }

        public DateTime ExpDate
        {
            get { return _ExpDate; }
            set { _ExpDate = value; }
        }

        public string AddressLine1
        {
            get { return _AddressLine1; }
            set { _AddressLine1 = value; }
        }

        public string AddressLine2
        {
            get { return _AddressLine2; }
            set { _AddressLine2 = value; }
        }

        public string City
        {
            get { return _City; }
            set { _City = value; }
        }

        public string StateCode
        {
            get { return _StateCode; }
            set { _StateCode = value; }
        }

        public string ZipCode
        {
            get { return _ZipCode; }
            set { _ZipCode = value; }
        }

        public string Country
        {
            get { return _Country; }
            set { _Country = value; }
        }

        public decimal CreditCardLimit
        {
            get { return _CreditCardLimit; }
            set { _CreditCardLimit = value; }
        }

        public decimal CreditCardAvailableCredit
        {
            get { return _CreditCardAvailableCredit; }
            set { _CreditCardAvailableCredit = value; }
        }

        // READ-ONLY PROPERTY

        public bool CreditCardActivationStatus
        {
            get { return _CreditCardActivationStatus; }
        }

        // DEFAULT CONSTRUCTOR

        public CreditCard()
        {
            _CreditCardNumber = "";
            _CreditCardOwnerName = "";

            _CreditCardProcessingMerchantServiceCompanyCode = 0;
            _CreditCardProcessingMerchantServiceCompanyName = "";

            _CreditCardNetworkCompanyCode = 0;
            _CreditCardNetworkCompanyName = "";

            _CreditCardIssuingBankCode = 0;
            _CreditCardIssuingBankName = "";

            _CreditCardCorporateMerchantBankCode = 0;
            _CreditCardCorporateMerchantBankName = "";

            _ExpDate = new DateTime().Date;

            _AddressLine1 = "";
            _AddressLine2 = "";
            _City = "";
            _StateCode = "";
            _ZipCode = "";
            _Country = "";

            _CreditCardLimit = 3000.0M;
            _CreditCardAvailableCredit = 3000.0M;

            _CreditCardActivationStatus = true;
        }

        // PARAMETERIZED CONSTRUCTOR

        public CreditCard(
            string cCN,
            string cCON,
            byte cCPMSCC,
            byte cCNCC,
            byte cCIBC,
            byte cCCMBC,
            string expD,
            string add1,
            string add2,
            string c,
            string s,
            string z,
            string co,
            decimal cCL = 3000.0M,
            decimal cCAC = 3000.0M) : this()
        {
            CreditCardNumber = cCN;
            CreditCardOwnerName = cCON;

            CreditCardProcessingMerchantServiceCompanyCode = cCPMSCC;
            CreditCardNetworkCompanyCode = cCNCC;
            CreditCardIssuingBankCode = cCIBC;
            CreditCardCorporateMerchantBankCode = cCCMBC;

            ExpDate = DateTime.Parse(expD);

            AddressLine1 = add1;
            AddressLine2 = add2;
            City = c;
            StateCode = s;
            ZipCode = z;
            Country = co;

            CreditCardLimit = cCL;
            CreditCardAvailableCredit = cCAC;
        }

        // DESTRUCTOR

        ~CreditCard()
        {
        }

        // PUBLIC INSTANCE METHODS

        public void Print()
        {
            //Step A-Start Error Trapping
            try
            {
                // Step 1-Create object to open or create Network_Printer.txt file for appending
                using StreamWriter objPrinterFile = new StreamWriter(Path.Combine(AppContext.BaseDirectory, "Network_Printer.txt"), true);

                //Step 2-Write this object's data to File
                objPrinterFile.WriteLine("Credit Card information: ");
                objPrinterFile.WriteLine("Credit Card Number = {0}", _CreditCardNumber);
                objPrinterFile.WriteLine("Credit Card Owner Name = {0}", _CreditCardOwnerName);

                objPrinterFile.WriteLine("Credit Card Processing Merchant Service Company Code = {0}", _CreditCardProcessingMerchantServiceCompanyCode);
                objPrinterFile.WriteLine("Credit Card Processing Merchant Service Company Name = {0}", _CreditCardProcessingMerchantServiceCompanyName);

                objPrinterFile.WriteLine("Credit Card Network Company Code = {0}", _CreditCardNetworkCompanyCode);
                objPrinterFile.WriteLine("Credit Card Network Company Name = {0}", _CreditCardNetworkCompanyName);

                objPrinterFile.WriteLine("Credit Card Issuing Bank Code = {0}", _CreditCardIssuingBankCode);
                objPrinterFile.WriteLine("Credit Card Issuing Bank  Name = {0}", _CreditCardIssuingBankName);

                objPrinterFile.WriteLine("Credit Card Corporate Merchant Bank Code = {0}", _CreditCardCorporateMerchantBankCode);
                objPrinterFile.WriteLine("Credit Card Corporate Merchant Bank Name = {0}", _CreditCardCorporateMerchantBankName);

                objPrinterFile.WriteLine("Expiration Date = {0}", _ExpDate.ToString("M/d/yyyy"));
                objPrinterFile.WriteLine("AddressLine1 = {0}", _AddressLine1);
                objPrinterFile.WriteLine("AddressLine2 = {0}", _AddressLine2);
                objPrinterFile.WriteLine("City = {0}", _City);
                objPrinterFile.WriteLine("State = {0}", _StateCode);
                objPrinterFile.WriteLine("Zip code = {0}", _ZipCode);
                objPrinterFile.WriteLine("Country = {0}", _Country);
                objPrinterFile.WriteLine("Credit Card Limit = {0}", _CreditCardLimit);
                objPrinterFile.WriteLine("Credit Card Available Credit = {0}", _CreditCardAvailableCredit);
                objPrinterFile.WriteLine("Activation Status = {0}", _CreditCardActivationStatus);

 
                objPrinterFile.WriteLine();
                objPrinterFile.WriteLine();

                //Step 3-Close file
                objPrinterFile.Close();

            }//End of try

            //Step B-Traps for general exception.
            catch (Exception objE)
            {
                //Step C-Re-Throw an general exceptions
                throw new Exception("Unexpected Error in Print(): " + objE.Message, objE);
            }

        }

        public bool Activate()
        {
            _CreditCardActivationStatus = true;
            return _CreditCardActivationStatus;
        }

        public bool Deactivate()
        {
            _CreditCardActivationStatus = false;
            return _CreditCardActivationStatus;
        }

        // PUBLIC DATA ACCESS METHODS

        public bool Load(string key)
        {
            return DALayer_Load(key);
        }

        public bool Insert()
        {
            return DALayer_Insert();
        }

        public bool Update()
        {
            return DALayer_Update();
        }

        public bool Delete(string key)
        {
            return DALayer_Delete(key);
        }

        public static List<CreditCard>? GetAllCreditCards()
        {
            return DALayer_GetAllCreditCards();
        }

        // PROTECTED DATA ACCESS STUB METHODS

        protected bool DALayer_Load(string key)
        {
            //1.CREATE DATA ACCESS LAYER CLASS OBJECT objDALayer.
            //2.CALLS DATA ACCESS LAYER DATA ACCESS OBJECT objDAO.DALCustomerLoad(key) Method
            //to do the work which returns a POPULATED DATA TRANSBER OBJECT with the CreditCard’s record.
            //3.Consume the DTO Object RETURNED by the objDAO.DALCreditCardLoad(key) Method by GETTING all
            //the properties from the returned object and SETTING all the Properties / Data of THIS class
            //DATA or PROPERTIES.When done, THIS class OBJECT now contains the Customer’s DATA thus
            //represents the customer.
            //4. Return TRUE if table record data was returned from call to objDALayer.DALCreditCardLoad(key) Method
            //or FALSE if no data indicating the record was not found in the database.
            //6	Add Error-Handling code using Try-Catch-Finally to handle all required
            //Unique OR/AND GENERAL Exception & Re-Throw the Exception

            //Step A-Start Error Trapping
            try
            {
                //STEP 1-Use a POLYMORPHISM BASED CLASS DAL POINTER to get SQL Server Factory Data Access Object
                //via the  Factory to get the DALObjectFactoryBase.GetDataSourceDAOFactory(DALObjectFactoryBase.SQLSERVER)
                //Method, passign the SQLSERVER Constant which = 1.
                DALObjectFactoryBase objSQLDAOFactory =
                DALObjectFactoryBase.GetDataSourceDAOFactory(DALObjectFactoryBase.SQLSERVER);

                //STEP 2-now that you have the SQL FACTORY object GET DAO object to do the work
                //Call the POLYMORPHISM BASED CLASS DAL POINTER to retrieve the Data Access Object
                CreditCardDAO objDAO = objSQLDAOFactory.GetCreditCardDAO();

                //STEP 3-Call the CreditCardDAO Data Access Object to do the work and retrieve the Record inside 
                //a DTO Object and assign it to a DTO object pointer.
                CreditCardDTO? objDTO = objDAO.GetRecordByID(key);

                //STEP 4-Check if DTO object exists and NOT a null & populate this Customer Class object's
                //properties with the data inside the DTO object's properties
                if (objDTO != null)
                {
                    //STEP 4a-Get the data from the Data Transfer Object
                    this.CreditCardNumber = objDTO.CreditCardNumber;
                    this.CreditCardOwnerName = objDTO.CreditCardOwnerName;
                    this.CreditCardProcessingMerchantServiceCompanyCode = objDTO.CreditCardProcessingMerchantServiceCompanyCode;
                    this.CreditCardProcessingMerchantServiceCompanyName = objDTO.CreditCardProcessingMerchantServiceCompanyName;
                    this.CreditCardNetworkCompanyCode = objDTO.CreditCardNetworkCompanyCode;
                    this.CreditCardNetworkCompanyName = objDTO.CreditCardNetworkCompanyName;
                    this.CreditCardIssuingBankCode = objDTO.CreditCardIssuingBankCode;
                    this.CreditCardIssuingBankName = objDTO.CreditCardIssuingBankName;
                    this.CreditCardCorporateMerchantBankCode = objDTO.CreditCardCorporateMerchantBankCode;
                    this.CreditCardCorporateMerchantBankName = objDTO.CreditCardCorporateMerchantBankName;
                    this.ExpDate = objDTO.ExpDate.ToDateTime(TimeOnly.MinValue);
                    this.AddressLine1 = objDTO.AddressLine1;
                    this.AddressLine2 = objDTO.AddressLine2;
                    this.City = objDTO.City;
                    this.StateCode = objDTO.StateCode;
                    this.ZipCode = objDTO.ZipCode;
                    this.Country = objDTO.Country;
                    this.CreditCardLimit = objDTO.CreditCardLimit;
                    this.CreditCardAvailableCredit = objDTO.CreditCardAvailableCredit;

                    //STEP 4b-Handle activation status
                    if (objDTO.CreditCardActivationStatus == true)
                        this.Activate();
                    else
                        this.Deactivate();

                    //STEP 5-Since this Customer Class Object has been populated, return true
                    return true;
                }
                else
                {
                    //STEP 6-if null or no object returned from DALayer, return false
                    return false;
                }
            }//End of try 
             //Step B-Traps for general exception. 
            catch (Exception objE)
            {
                //Step C-Re-Throw a general exceptions
                throw new Exception("Unexpected Error in CreditCard.DALayer_Load: " + objE.Message, objE);
            }
        }

        protected bool DALayer_Insert()
        {
            return false;
        }

        protected bool DALayer_Update()
        {
            return false;
        }

        protected bool DALayer_Delete(string key)
        {
            return false;
        }

        protected static List<CreditCard>? DALayer_GetAllCreditCards()
        {
            return null;
        }
    }
}
