-- Auth module: User table
-- Run against the booking_app database.

IF OBJECT_ID(N'dbo.[User]', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[User]
    (
        id              INT IDENTITY(1,1) NOT NULL,
        username        NVARCHAR(50)      NOT NULL,
        email           NVARCHAR(150)     NOT NULL,
        password_hash   NVARCHAR(500)     NOT NULL,
        first_name      NVARCHAR(100)     NULL,
        last_name       NVARCHAR(100)     NULL,
        phone_number    NVARCHAR(20)      NULL,
        last_login_date DATETIME2         NULL,
        is_active       BIT               NOT NULL CONSTRAINT DF_User_is_active   DEFAULT (1),
        create_date     DATETIME2         NOT NULL CONSTRAINT DF_User_create_date DEFAULT (SYSUTCDATETIME()),
        create_by       INT               NULL,
        update_date     DATETIME2         NULL,
        update_by       INT               NULL,
        delete_date     DATETIME2         NULL,
        delete_by       INT               NULL,
        CONSTRAINT PK_User PRIMARY KEY CLUSTERED (id)
    );

    CREATE UNIQUE INDEX UX_User_Username ON dbo.[User] (username);
    CREATE UNIQUE INDEX UX_User_Email    ON dbo.[User] (email);
END
GO
