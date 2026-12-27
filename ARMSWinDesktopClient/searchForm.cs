using System;
using System.Windows.Forms;

namespace ARMSWinDesktopClient;
public partial class searchForm : Form
{
    public searchForm()
    {
        InitializeComponent();
    }

    private ARMSBOLayer.CreditCard? objCreditCard;

    private void searchCreditCardButton_Click(object? sender, EventArgs e)
    {
        string key = searchTargetCreditCardNumberTextBox.Text.Trim();
        ClearResults();
        try
        {
            // Blank searches must show the same message required by Test #8.
            if (key.Length == 0)
            {
                MessageBox.Show("Credit Card Record Not Found");
                Clear();
                return;
            }

            objCreditCard = new ARMSBOLayer.CreditCard();
            bool found = objCreditCard.Load(key);
            if (!found)
            {
                MessageBox.Show("Credit Card Record Not Found");
                Clear();
                return;
            }
            searchResultsCardNumberTextBox.Text = objCreditCard.CreditCardNumber;
            searchResultsOwnerNameTextBox.Text = objCreditCard.CreditCardOwnerName;
            searchResultsCardMerchantCompanyTextBox.Text = objCreditCard.CreditCardProcessingMerchantServiceCompanyName;
            searchResultsCardNetworkCompanyTextBox.Text = objCreditCard.CreditCardNetworkCompanyName;
            searchResultsCardIssuingBankTextBox.Text = objCreditCard.CreditCardIssuingBankName;
            searchResultsCardMerchantBankTextBox.Text = objCreditCard.CreditCardCorporateMerchantBankName;
            searchResultsExpirationDateTextBox.Text = objCreditCard.ExpDate.ToString("M/d/yyyy");
            searchResultsAddress1TextBox.Text = objCreditCard.AddressLine1;
            searchResultsAddress2TextBox.Text = objCreditCard.AddressLine2;
            searchResultsCityTextBox.Text = objCreditCard.City;
            searchResultsStateTextBox.Text = objCreditCard.StateCode;
            searchResultsZipCodeTextBox.Text = objCreditCard.ZipCode;
            searchResultsCountryTextBox.Text = objCreditCard.Country;
            searchResultsCardLimitTextBox.Text = objCreditCard.CreditCardLimit.ToString("C2");
            searchResultsCardAvailableCreditTextBox.Text = objCreditCard.CreditCardAvailableCredit.ToString("C2");
            searchResultsCardActivationStatusTextBox.Text = objCreditCard.CreditCardActivationStatus.ToString();
        }
        catch (Exception ex)
        {
            ClearResults();
            MessageBox.Show("Unexpected Error in search!\n" + ex.Message);
        }
    }

    private void searchPrintButton_Click(object? sender, EventArgs e)
    {
        try
        {
            // Print only a successfully loaded record, never an empty or stale object.
            if (objCreditCard == null)
            {
                MessageBox.Show("NO CREDIT CARD DATA AVAILABLE TO PRINT");
                return;
            }
            objCreditCard.Print();
            MessageBox.Show("Record Sent to Network Printer");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error in Print!\n" + ex.Message);
        }
    }

    private void searchTargetCreditCardNumberTextBox_TextChanged(object? sender, EventArgs e) => ClearResults();

    private void searchClearButton_Click(object? sender, EventArgs e) => Clear();

    private void searchExitButton_Click(object? sender, EventArgs e) => Close();

    private void Clear()
    {
        searchTargetCreditCardNumberTextBox.Clear();
        ClearResults();
        searchTargetCreditCardNumberTextBox.Focus();
    }

    private void ClearResults()
    {
        objCreditCard = null;
        searchResultsCardNumberTextBox.Clear();
        searchResultsOwnerNameTextBox.Clear();
        searchResultsCardMerchantCompanyTextBox.Clear();
        searchResultsCardNetworkCompanyTextBox.Clear();
        searchResultsCardIssuingBankTextBox.Clear();
        searchResultsCardMerchantBankTextBox.Clear();
        searchResultsExpirationDateTextBox.Clear();
        searchResultsAddress1TextBox.Clear();
        searchResultsAddress2TextBox.Clear();
        searchResultsCityTextBox.Clear();
        searchResultsStateTextBox.Clear();
        searchResultsZipCodeTextBox.Clear();
        searchResultsCountryTextBox.Clear();
        searchResultsCardLimitTextBox.Clear();
        searchResultsCardAvailableCreditTextBox.Clear();
        searchResultsCardActivationStatusTextBox.Clear();
    }
}
