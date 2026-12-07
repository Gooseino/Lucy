SET NOCOUNT ON;
IF OBJECT_ID('dbo.Reservations') IS NULL
BEGIN
CREATE TABLE dbo.Reservations (
    ID_reservation INT IDENTITY(1,1) CONSTRAINT PK_Reservations PRIMARY KEY,
    product_ID     INT NOT NULL CONSTRAINT FK_Reservations_Products REFERENCES dbo.Products(ID_product),
    user_ID        INT NOT NULL CONSTRAINT FK_Reservations_Users REFERENCES dbo.Users(ID_user),
    quantity       INT NOT NULL CONSTRAINT CK_Reservations_quantity CHECK (quantity > 0),
    reserved_at    DATETIME2 NOT NULL CONSTRAINT DF_Reservations_reserved_at DEFAULT (SYSUTCDATETIME()),
    cancelled_at   DATETIME2 NULL
);
END
SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Reservations');
