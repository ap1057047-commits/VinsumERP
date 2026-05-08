CREATE PROCEDURE sp_UpdateStationeryAllocation
    @BookletNo      INT,
    @Branch         NVARCHAR(100),
    @FromSeries     NVARCHAR(50),
    @ToSeries       NVARCHAR(50),
    @UserCode       NVARCHAR(50),
    @StationaryType NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION;

    BEGIN TRY
        -- 1. Move record to Stationary Detail History
        INSERT INTO Stationary_Dtl_History
        SELECT * FROM stationary_dtl 
        WHERE ID = @BookletNo;

        -- 2. Remove from active Stationary Detail
        DELETE FROM stationary_dtl
        WHERE ID = @BookletNo;

        -- 3. Archive current Allocation to History
        INSERT INTO Stationery_Allocation_History
        SELECT * FROM Stationery_Allocation
        WHERE bookletNo = @BookletNo;

        -- 4. Update the Allocation record with new details
        UPDATE Stationery_Allocation
        SET To_Location    = @Branch,
            From_Series    = @FromSeries,
            To_Series      = @ToSeries,
            STATUS         = 'N',
            received_branch = NULL,
            Modified_By    = @UserCode,
            Modified_On    = GETDATE(),
            StationaryType = @StationaryType
        WHERE bookletNo    = @BookletNo;

        -- 5. Set Dispatch Date if it wasn't already set
        UPDATE Stationery_Allocation
        SET Dispatch_Date  = GETDATE()
        WHERE bookletNo    = @BookletNo
          AND Dispatch_Date IS NULL;

        -- If all steps succeed, commit the changes
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        -- If any error occurs, undo all changes
        ROLLBACK TRANSACTION;

        -- Raise the error to the calling application
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;
GO