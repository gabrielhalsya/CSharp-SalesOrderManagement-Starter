/*
    Sales-order CRUD stored procedure.
    Actions: LIST, GET, INSERT, UPDATE, DELETE.

    Error numbers returned by SQL Server:
      51001 - duplicate order number
      51002 - customer does not exist
      51003 - sales order does not exist
      51004 - invalid action
      51005 - invalid order number
      51006 - missing order date
*/
CREATE OR ALTER PROCEDURE dbo.usp_SalesOrder
    @P_ACTION       VARCHAR(10),
    @P_SO_ORDER_ID  BIGINT = NULL,
    @P_ORDER_NO     VARCHAR(20) = NULL,
    @P_ORDER_DATE   DATE = NULL,
    @P_CUSTOMER_ID  INT = NULL,
    @P_SEARCH       NVARCHAR(100) = NULL,
    @P_RESULT_ID    BIGINT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @P_ACTION = UPPER(LTRIM(RTRIM(@P_ACTION)));
    SET @P_ORDER_NO = NULLIF(LTRIM(RTRIM(@P_ORDER_NO)), '');
    SET @P_SEARCH = NULLIF(LTRIM(RTRIM(@P_SEARCH)), N'');
    SET @P_RESULT_ID = NULL;

    BEGIN TRY
        IF @P_ACTION = 'LIST'
        BEGIN
            SELECT
                O.SO_ORDER_ID,
                O.ORDER_NO,
                O.ORDER_DATE,
                O.COM_CUSTOMER_ID,
                C.CUSTOMER_NAME
            FROM dbo.SO_ORDER AS O
            INNER JOIN dbo.COM_CUSTOMER AS C
                ON C.COM_CUSTOMER_ID = O.COM_CUSTOMER_ID
            WHERE
                (@P_ORDER_DATE IS NULL OR O.ORDER_DATE = @P_ORDER_DATE)
                AND
                (
                    @P_SEARCH IS NULL
                    OR O.ORDER_NO LIKE N'%' + @P_SEARCH + N'%'
                    OR C.CUSTOMER_NAME LIKE N'%' + @P_SEARCH + N'%'
                )
            ORDER BY O.ORDER_DATE DESC, O.SO_ORDER_ID DESC;

            RETURN;
        END;

        IF @P_ACTION = 'GET'
        BEGIN
            SELECT
                O.SO_ORDER_ID,
                O.ORDER_NO,
                O.ORDER_DATE,
                O.COM_CUSTOMER_ID,
                C.CUSTOMER_NAME
            FROM dbo.SO_ORDER AS O
            INNER JOIN dbo.COM_CUSTOMER AS C
                ON C.COM_CUSTOMER_ID = O.COM_CUSTOMER_ID
            WHERE O.SO_ORDER_ID = @P_SO_ORDER_ID;

            RETURN;
        END;

        IF @P_ACTION IS NULL OR @P_ACTION NOT IN ('INSERT', 'UPDATE', 'DELETE')
        BEGIN
            THROW 51004, 'Invalid sales-order action.', 1;
        END;

        BEGIN TRANSACTION;

        IF @P_ACTION = 'INSERT'
        BEGIN
            IF @P_ORDER_NO IS NULL OR LEN(@P_ORDER_NO) > 20
            BEGIN
                THROW 51005, 'A valid order number is required.', 1;
            END;

            IF @P_ORDER_DATE IS NULL
            BEGIN
                THROW 51006, 'An order date is required.', 1;
            END;

            IF NOT EXISTS
            (
                SELECT 1
                FROM dbo.COM_CUSTOMER WITH (UPDLOCK, HOLDLOCK)
                WHERE COM_CUSTOMER_ID = @P_CUSTOMER_ID
            )
            BEGIN
                THROW 51002, 'The selected customer does not exist.', 1;
            END;

            IF EXISTS
            (
                SELECT 1
                FROM dbo.SO_ORDER WITH (UPDLOCK, HOLDLOCK)
                WHERE ORDER_NO = @P_ORDER_NO
            )
            BEGIN
                THROW 51001, 'An order with this order number already exists.', 1;
            END;

            INSERT INTO dbo.SO_ORDER (ORDER_NO, ORDER_DATE, COM_CUSTOMER_ID)
            VALUES (@P_ORDER_NO, @P_ORDER_DATE, @P_CUSTOMER_ID);

            SET @P_RESULT_ID = CONVERT(BIGINT, SCOPE_IDENTITY());
        END
        ELSE IF @P_ACTION = 'UPDATE'
        BEGIN
            IF NOT EXISTS
            (
                SELECT 1
                FROM dbo.SO_ORDER WITH (UPDLOCK, HOLDLOCK)
                WHERE SO_ORDER_ID = @P_SO_ORDER_ID
            )
            BEGIN
                THROW 51003, 'The requested sales order does not exist.', 1;
            END;

            IF @P_ORDER_NO IS NULL OR LEN(@P_ORDER_NO) > 20
            BEGIN
                THROW 51005, 'A valid order number is required.', 1;
            END;

            IF @P_ORDER_DATE IS NULL
            BEGIN
                THROW 51006, 'An order date is required.', 1;
            END;

            IF NOT EXISTS
            (
                SELECT 1
                FROM dbo.COM_CUSTOMER WITH (UPDLOCK, HOLDLOCK)
                WHERE COM_CUSTOMER_ID = @P_CUSTOMER_ID
            )
            BEGIN
                THROW 51002, 'The selected customer does not exist.', 1;
            END;

            IF EXISTS
            (
                SELECT 1
                FROM dbo.SO_ORDER WITH (UPDLOCK, HOLDLOCK)
                WHERE ORDER_NO = @P_ORDER_NO
                  AND SO_ORDER_ID <> @P_SO_ORDER_ID
            )
            BEGIN
                THROW 51001, 'An order with this order number already exists.', 1;
            END;

            UPDATE dbo.SO_ORDER
            SET
                ORDER_NO = @P_ORDER_NO,
                ORDER_DATE = @P_ORDER_DATE,
                COM_CUSTOMER_ID = @P_CUSTOMER_ID
            WHERE SO_ORDER_ID = @P_SO_ORDER_ID;

            SET @P_RESULT_ID = @P_SO_ORDER_ID;
        END
        ELSE IF @P_ACTION = 'DELETE'
        BEGIN
            IF NOT EXISTS
            (
                SELECT 1
                FROM dbo.SO_ORDER WITH (UPDLOCK, HOLDLOCK)
                WHERE SO_ORDER_ID = @P_SO_ORDER_ID
            )
            BEGIN
                THROW 51003, 'The requested sales order does not exist.', 1;
            END;

            DELETE FROM dbo.SO_ORDER
            WHERE SO_ORDER_ID = @P_SO_ORDER_ID;

            SET @P_RESULT_ID = @P_SO_ORDER_ID;
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO
