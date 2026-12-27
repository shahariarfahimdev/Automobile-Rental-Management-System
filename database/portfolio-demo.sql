/*
  Automobile Rental Management System — isolated portfolio fixture.
  Fabricated records only; no actual payment-card numbers.
  Run the complete script once against a local development SQL Server Express instance.
  Refuses to overwrite an existing database. Does not modify EZRentalDB.
*/
USE master;
IF DB_ID(N'AutomobileRentalPortfolioDemo') IS NOT NULL
    THROW 50001, 'Demo database already exists. No changes were made.', 1;

-- Create and populate only the newly created, isolated database.
EXEC(N'CREATE DATABASE AutomobileRentalPortfolioDemo;');
EXEC(N'USE AutomobileRentalPortfolioDemo;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.CREDITCARDPROCESSINGMERCHANTSERVICECOMPANY (
    CreditCardProcessingMerchantServiceCompanyCode tinyint NOT NULL PRIMARY KEY,
    CreditCardProcessingMerchantServiceCompanyName varchar(100) NOT NULL
);
CREATE TABLE dbo.CREDITCARDNETWORKCOMPANY (
    CreditCardNetworkCompanyCode tinyint NOT NULL PRIMARY KEY,
    CreditCardNetworkCompanyName varchar(100) NOT NULL
);
CREATE TABLE dbo.CREDITCARDISSUINGBANK (
    CreditCardIssuingBankCode tinyint NOT NULL PRIMARY KEY,
    CreditCardIssuingBankName varchar(100) NOT NULL
);
CREATE TABLE dbo.CREDITCARDCORPORATEMERCHANTBANK (
    CreditCardCorporateMerchantBankCode tinyint NOT NULL PRIMARY KEY,
    CreditCardCorporateMerchantBankName varchar(100) NOT NULL
);
CREATE TABLE dbo.CREDITCARD (
    CreditCardNumber varchar(32) NOT NULL PRIMARY KEY,
    CreditCardOwnerName varchar(100) NOT NULL,
    CreditCardProcessingMerchantServiceCompanyCode tinyint NOT NULL
        REFERENCES dbo.CREDITCARDPROCESSINGMERCHANTSERVICECOMPANY(CreditCardProcessingMerchantServiceCompanyCode),
    CreditCardNetworkCompanyCode tinyint NOT NULL
        REFERENCES dbo.CREDITCARDNETWORKCOMPANY(CreditCardNetworkCompanyCode),
    CreditCardIssuingBankCode tinyint NOT NULL
        REFERENCES dbo.CREDITCARDISSUINGBANK(CreditCardIssuingBankCode),
    CreditCardCorporateMerchantBankCode tinyint NOT NULL
        REFERENCES dbo.CREDITCARDCORPORATEMERCHANTBANK(CreditCardCorporateMerchantBankCode),
    ExpDate date NOT NULL,
    AddressLine1 varchar(150) NOT NULL,
    AddressLine2 varchar(100) NULL,
    City varchar(100) NOT NULL,
    StateCode varchar(10) NOT NULL,
    ZipCode varchar(15) NOT NULL,
    Country varchar(50) NOT NULL,
    CreditCardLimit decimal(12,2) NOT NULL CHECK (CreditCardLimit >= 0),
    CreditCardAvailableCredit decimal(12,2) NOT NULL CHECK (CreditCardAvailableCredit >= 0),
    ActivationStatus bit NOT NULL,
    CHECK (CreditCardAvailableCredit <= CreditCardLimit)
);

INSERT INTO dbo.CREDITCARDPROCESSINGMERCHANTSERVICECOMPANY VALUES
    (1,''Example Merchant Services''),(2,''Sample Payment Services'');
INSERT INTO dbo.CREDITCARDNETWORKCOMPANY VALUES
    (1,''Example Network''),(2,''Sample Network'');
INSERT INTO dbo.CREDITCARDISSUINGBANK VALUES
    (1,''Example Issuing Bank''),(2,''Sample Issuing Bank'');
INSERT INTO dbo.CREDITCARDCORPORATEMERCHANTBANK VALUES
    (1,''Example Merchant Bank''),(2,''Sample Merchant Bank'');

INSERT INTO dbo.CREDITCARD
VALUES
    (''DEMO-1001'',''Demo Customer A'',1,1,1,1,''2030-01-31'',''Training Address 1'',NULL,''Example City'',''NY'',''00000'',''USA'',5000.00,3500.00,1),
    (''DEMO-1002'',''Demo Customer B'',2,2,2,2,''2031-06-30'',''Training Address 2'',''Unit B'',''Example City'',''NY'',''00000'',''USA'',8000.00,6200.00,1),
    (''DEMO-1003'',''Demo Customer C'',1,2,1,2,''2032-03-31'',''Training Address 3'',NULL,''Example City'',''NY'',''00000'',''USA'',3000.00,900.00,0);

COMMIT TRANSACTION;
SELECT CreditCardNumber AS TrainingIdentifier, CreditCardOwnerName, ActivationStatus
FROM dbo.CREDITCARD
ORDER BY CreditCardNumber;
');
