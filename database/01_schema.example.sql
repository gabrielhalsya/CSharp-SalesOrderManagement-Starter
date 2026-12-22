/*
    OPTIONAL DEMO SCHEMA
    --------------------
    Run this only in a new/empty development database.
    Do not run it against an existing database whose table definitions you need to preserve.

    The table and column names follow the original repository's database contract:
      dbo.SO_ORDER(SO_ORDER_ID, ORDER_NO, ORDER_DATE, COM_CUSTOMER_ID)
      dbo.COM_CUSTOMER(COM_CUSTOMER_ID, CUSTOMER_NAME)
*/

IF OBJECT_ID(N'dbo.COM_CUSTOMER', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.COM_CUSTOMER
    (
        COM_CUSTOMER_ID INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_COM_CUSTOMER PRIMARY KEY,
        CUSTOMER_NAME NVARCHAR(150) NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.SO_ORDER', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SO_ORDER
    (
        SO_ORDER_ID BIGINT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_SO_ORDER PRIMARY KEY,
        ORDER_NO VARCHAR(20) NOT NULL,
        ORDER_DATE DATE NOT NULL,
        COM_CUSTOMER_ID INT NOT NULL,
        CONSTRAINT FK_SO_ORDER_COM_CUSTOMER
            FOREIGN KEY (COM_CUSTOMER_ID)
            REFERENCES dbo.COM_CUSTOMER (COM_CUSTOMER_ID)
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.SO_ORDER')
      AND name = N'UX_SO_ORDER_ORDER_NO'
)
BEGIN
    CREATE UNIQUE INDEX UX_SO_ORDER_ORDER_NO
        ON dbo.SO_ORDER (ORDER_NO);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.COM_CUSTOMER
)
BEGIN
    INSERT INTO dbo.COM_CUSTOMER (CUSTOMER_NAME)
    VALUES
        (N'Acme Corporation'),
        (N'Northwind Traders'),
        (N'Contoso Retail');
END;
GO
