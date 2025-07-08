CREATE OR ALTER PROCEDURE spCreateBatch @BatchNumber VARCHAR(50), @ProductID INT, @RecipeQty INT, @PickDate DATETIME, @Tag VARCHAR(2) AS
BEGIN TRY
	BEGIN TRANSACTION
		INSERT INTO BatchTracking
		(
			BatchNumber,
			ProductID,
			FinishedScanning,
			FinishedPackaging,
			StartDateTime,
			InsDateTime,
			RecipeQty,
			PickDate,
			Tag,
			SignedOff
		)
		VALUES
		(
			@BatchNumber,
			@ProductID,
			0,
			0,
			@PickDate,
			GETDATE(),
			@RecipeQty,
			@PickDate,
			@Tag,
			0
		)
	COMMIT;
END TRY
BEGIN CATCH
	ROLLBACK
	;THROW
END CATCH
GO

CREATE OR ALTER PROCEDURE spGetBatchCountForDay AS
	BEGIN TRY
		SELECT (COUNT(*) + 1) AS Count FROM BatchTracking WHERE CAST(InsDateTime AS DATE) = CAST(GETDATE() AS DATE)
	END TRY
	BEGIN CATCH
		;THROW
	END CATCH
GO

CREATE OR ALTER   PROCEDURE [dbo].[spGetBatchList] AS
	BEGIN TRY
		SELECT b.BatchNumber, b.ProductID, p.ProductName, COALESCE(b.RecipeQty, 1) AS RecipeQty,
			COALESCE(b.PickDate, b.StartDateTime) AS PickDate, COALESCE(b.SignedOff, 0) AS SignedOff, COALESCE(b.Tag, '11') AS Tag
		FROM BatchTracking b
		LEFT JOIN Product p ON b.ProductID = p.ProductID
	END TRY
	BEGIN CATCH
		;THROW
	END CATCH
GO

CREATE OR ALTER PROCEDURE spGetBatchDetails @BatchNumber VARCHAR(50) AS
	BEGIN TRY
		SELECT b.BatchNumber, b.ProductID, p.ProductName, COALESCE(b.RecipeQty, 1) AS RecipeQty,
			COALESCE(b.PickDate, b.StartDateTime) AS PickDate, COALESCE(b.SignedOff, 0) AS SignedOff, COALESCE(b.Tag, '11') AS Tag
		FROM BatchTracking b
		LEFT JOIN Product p ON b.ProductID = p.ProductID
		WHERE b.BatchNumber = @BatchNumber
	END TRY
	BEGIN CATCH
		;THROW
	END CATCH
GO

CREATE OR ALTER   PROC [dbo].[spGetBatchIngredientCounts] @ProductID INT, @RecipeQty INT AS
	BEGIN TRY
		SELECT g.GroupID, g.GroupName, ri.Quantity, (ri.Quantity * @RecipeQty) AS AmtNeeded,
		ISNULL(SUM(pal.RemainingUnitQuantity), 0) AS AmtInInventory,
		ut.UnitID, ut.Unit
		FROM RecipeIngredients ri
		LEFT JOIN Groups g ON ri.GroupID = g.GroupID
		LEFT JOIN Recipe r ON ri.RecipeID = r.RecipeID
		LEFT JOIN Product p ON r.ProductID = p.ProductID
		LEFT JOIN Pallet pal ON p.ProductID = pal.ProductID
		LEFT JOIN UnitType ut ON ri.UnitID = ut.UnitID
		WHERE p.ProductID = @ProductID
		GROUP BY
			g.GroupID, g.GroupName, ri.Quantity, ut.UnitID, ut.Unit
	END TRY
	BEGIN CATCH
		;THROW
	END CATCH
GO

EXEC spGetBatchList