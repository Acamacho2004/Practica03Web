
---------------ObtenerComprasPendientes-------------

CREATE PROCEDURE ObtenerComprasPendientes
AS
BEGIN
    
    SELECT 
        Id_Compra,
        Precio,
        Saldo,
        Descripcion,
        Estado
    FROM 
        dbo.Principal
    WHERE 
        Estado = 'Pendiente'
    ORDER BY 
        Id_Compra DESC
END
GO


---------------RegistrarAbono-------------

CREATE PROCEDURE RegistrarAbono
    @Id_Compra BIGINT,
    @Monto DECIMAL(18,2)
AS
BEGIN

    DECLARE @SaldoActual DECIMAL(18,2)

    -- Obtener el saldo actual
    SELECT @SaldoActual = CAST(Saldo AS DECIMAL(18,2)) 
    FROM dbo.Principal
    WHERE Id_Compra = @Id_Compra

    -- Validar que exista
    IF @SaldoActual IS NULL
    BEGIN
        RAISERROR('Compra no encontrada.', 16, 1)
        RETURN
    END

    -- Validar que no se exceda
    IF @Monto > @SaldoActual
    BEGIN
        RAISERROR('El abono no puede ser mayor al saldo disponible.', 16, 1)
        RETURN
    END

    -- Insertar abono
    INSERT INTO dbo.Abonos (Id_Compra, Monto, Fecha)
    VALUES (@Id_Compra, @Monto, GETDATE())

    -- Actualizar saldo
    UPDATE dbo.Principal
    SET Saldo = Saldo - @Monto
    WHERE Id_Compra = @Id_Compra

    -- Verificar si queda en cero y cambiar estado a Cancelado
    UPDATE dbo.Principal
    SET Estado = 'Cancelado'
    WHERE Id_Compra = @Id_Compra AND Saldo = 0

END
GO

---------------ObtenerTodasLasCompras-------------

CREATE PROCEDURE ObtenerTodasLasCompras
AS
BEGIN
    SELECT 
        Id_Compra, 
        Descripcion, 
        Saldo, 
        Estado, 
        Precio
    FROM 
        dbo.Principal
    ORDER BY 
        CASE 
            WHEN Estado = 'Pendiente' THEN 0 
            ELSE 1 
        END, 
        Estado
END
GO

---------------ObtenerSaldoCompra-------------

CREATE PROCEDURE ObtenerSaldoCompra
    @Id_Compra BIGINT
AS
BEGIN
    SELECT 
        Saldo
    FROM 
        dbo.Principal
    WHERE 
        Id_Compra = @Id_Compra
END
GO


---------------RegistrarPrincipal-------------

CREATE PROCEDURE RegistrarPrincipal
    @Precio DECIMAL(18,5),
    @Saldo DECIMAL(18,5),
    @Descripcion NVARCHAR(500),
    @Estado NVARCHAR(100)
AS
BEGIN
    -- Validar que los campos requeridos no sean nulos o cero
    IF @Precio <= 0
    BEGIN
        RAISERROR('El precio debe ser mayor que cero.', 16, 1)
        RETURN
    END

    IF @Saldo <= 0
    BEGIN
        RAISERROR('El saldo debe ser mayor que cero.', 16, 1)
        RETURN
    END

    IF @Descripcion IS NULL OR LEN(TRIM(@Descripcion)) = 0
    BEGIN
        RAISERROR('La descripción es requerida.', 16, 1)
        RETURN
    END

    -- Si no se proporciona un estado, establecerlo como "Pendiente"
    IF @Estado IS NULL OR LEN(TRIM(@Estado)) = 0
    BEGIN
        SET @Estado = 'Pendiente'
    END

    -- Insertar el registro en la tabla Principal
    INSERT INTO dbo.Principal (Precio, Saldo, Descripcion, Estado)
    VALUES (@Precio, @Saldo, @Descripcion, @Estado)

    -- Devolver el ID generado
    SELECT SCOPE_IDENTITY() AS Id_Compra
END
GO



---------------ConsultarAbono-------------

CREATE PROCEDURE ConsultarAbono
AS
BEGIN
    SELECT Id_Abono, Id_Compra, Monto, Fecha
    FROM Abonos
    ORDER BY Fecha DESC
END