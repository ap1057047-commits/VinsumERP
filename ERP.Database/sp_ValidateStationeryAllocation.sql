CREATE PROCEDURE sp_ValidateStationeryAllocation
    @BookletNo VARCHAR(50),
    @UserBranch VARCHAR(10),
    @FromSeries BIGINT,
    @ToSeries BIGINT,
    @BranchPrefix VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @From_Series_Actual BIGINT;
    DECLARE @Quantity INT;
    DECLARE @UsedQty INT;

    BEGIN TRY
        -- 1. Fetch data into variables
        SELECT 
            @From_Series_Actual = From_Series,
            @Quantity = (To_Series - From_Series + 1),
            @UsedQty = (SELECT COUNT(*) 
                        FROM Stationary_Dtl 
                        WHERE LRNUMBER BETWEEN From_Series AND To_Series 
                        AND IsActive = 'N')
        FROM Stationery_Allocation
        WHERE bookletNo = @BookletNo;

        -- 2. Validation: Existence
        IF @From_Series_Actual IS NULL
            THROW 50001, 'Validation: Invalid Docket!', 1;

        -- 3. Validation: Branch Eligibility
        IF @UserBranch NOT IN ('GGCO', 'SCRP')
            THROW 50002, 'Validation: Your Branch Is Not Eligible For Stationery Update!', 1;

        -- 4. Validation: Already Used
        IF @UsedQty != 0
            THROW 50003, 'Validation: Stationery in this Statement is already Used. You cannot Modify it!', 1;

        -- 5. Validation: Quantity Check
        IF @Quantity != 50
            THROW 50004, 'Validation: Quantity should be 50!', 1;

        -- 6. Validation: Series Length (8 digits)
        IF LEN(CAST(@FromSeries AS VARCHAR)) != 8 OR LEN(CAST(@ToSeries AS VARCHAR)) != 8
            THROW 50005, 'Validation: Please Check Docket Series Length (8 digits)!', 1;

        -- 7. Validation: Branch Prefix Match
        IF LEFT(CAST(@FromSeries AS VARCHAR), 2) != @BranchPrefix OR LEFT(CAST(@ToSeries AS VARCHAR), 2) != @BranchPrefix
        BEGIN
            DECLARE @ErrMsg VARCHAR(200) = 'Validation: Please Check Docket Series! Start with ' + @BranchPrefix + '!';
            THROW 50006, @ErrMsg, 1;
        END

        -- 8. Validation: Range Suffix (01-50 or 51-00)
        DECLARE @FromSuffix VARCHAR(2) = RIGHT(CAST(@FromSeries AS VARCHAR), 2);
        DECLARE @ToSuffix VARCHAR(2) = RIGHT(CAST(@ToSeries AS VARCHAR), 2);

        IF NOT ((@FromSuffix = '01' AND @ToSuffix = '50') OR (@FromSuffix = '51' AND @ToSuffix = '00'))
            THROW 50007, 'Validation: Invalid Docket Series (ex: 01 to 50 / 51 to 100)!', 1;

        -- IF ALL PASSES: Return True (1)
        SELECT CAST(1 AS BIT) AS IsValid;

    END TRY
    BEGIN CATCH
        
        THROW;
    END CATCH
END
GO