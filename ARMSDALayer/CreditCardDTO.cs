namespace ARMSDALayer;

public class CreditCardDTO
{
 
        #region "PUBLIC PROPERTIES DECLARATIONS"

        //We chose the option of temporatily disabling the NULLABLE Reference Type policy
        //This is done to eliminate the number of warnings from compiler.
        //Disabling only for this class since is a data  transfer object
        //Populated from database, so there should be no possibility of
        //NULL values in the strings. Another option could have been that
        //we create a Contructure and initiatlize it with value to eliminate
        //the NULLABLE rule. We chose to disable the feature only for this class.

    #nullable disable

        /******************************************************************
         Public PROPERTIES Declarations
        ******************************************************************/
        //Public INSTANCE Properties Declarations
        public string CreditCardNumber { get; set; }
        public  string CreditCardOwnerName { get; set; }

        public byte CreditCardProcessingMerchantServiceCompanyCode { get; set; }
        public  string CreditCardProcessingMerchantServiceCompanyName { get; set; }

        public byte CreditCardNetworkCompanyCode { get; set; }
        public  string CreditCardNetworkCompanyName { get; set; }

        public byte CreditCardIssuingBankCode { get; set; }
        public  string CreditCardIssuingBankName { get; set; }

        public byte CreditCardCorporateMerchantBankCode { get; set; }
        public  string CreditCardCorporateMerchantBankName { get; set; }

        public DateOnly ExpDate { get; set; }
        public  string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public  string City { get; set; }
        public  string StateCode { get; set; }
        public  string ZipCode { get; set; }
        public  string Country { get; set; }

        public decimal CreditCardLimit { get; set; }
        public decimal CreditCardAvailableCredit { get; set; }

        public bool CreditCardActivationStatus { get; set; }


    #nullable restore   //Re-enabling the NULLABLE REFFERENCE feature for the rest of the application.

        #endregion "PUBLIC PROPERTIES DECLARATIONS"
}
