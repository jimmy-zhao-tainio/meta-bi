SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- A comment with a fake CREATE VIEW dbo.Ignored must not be used as the name.
CREATE VIEW [dbo].[Customer View]
AS
SELECT N'104' AS Code;
GO
CREATE FUNCTION dbo.fnInlineOrders()
RETURNS TABLE
AS RETURN (SELECT 1 AS OrderId);
GO
CREATE FUNCTION dbo.fnScalarCode()
RETURNS int
AS
BEGIN
    RETURN 1;
END;
GO
CREATE FUNCTION dbo.fnMultiStatement()
RETURNS @result TABLE (Id int)
AS
BEGIN
    INSERT @result VALUES (1);
    RETURN;
END;
GO
