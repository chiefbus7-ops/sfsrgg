@echo off
echo ====================================
echo Applying Leave Requests Migration
echo ====================================
echo.

REM Set PostgreSQL connection details
set PGHOST=localhost
set PGPORT=5432
set PGDATABASE=glory77_dev
set PGUSER=postgres
set PGPASSWORD=postgres

echo Connecting to database: %PGDATABASE%
echo.

REM Try to find psql in common locations
set PSQL_PATH=

if exist "C:\Program Files\PostgreSQL\16\bin\psql.exe" (
    set PSQL_PATH=C:\Program Files\PostgreSQL\16\bin\psql.exe
) else if exist "C:\Program Files\PostgreSQL\15\bin\psql.exe" (
    set PSQL_PATH=C:\Program Files\PostgreSQL\15\bin\psql.exe
) else if exist "C:\Program Files\PostgreSQL\14\bin\psql.exe" (
    set PSQL_PATH=C:\Program Files\PostgreSQL\14\bin\psql.exe
) else if exist "C:\Program Files\PostgreSQL\13\bin\psql.exe" (
    set PSQL_PATH=C:\Program Files\PostgreSQL\13\bin\psql.exe
) else (
    echo ERROR: psql.exe not found!
    echo Please install PostgreSQL or update the path in this script.
    echo.
    pause
    exit /b 1
)

echo Using psql from: %PSQL_PATH%
echo.

REM Execute the SQL file
"%PSQL_PATH%" -h %PGHOST% -p %PGPORT% -U %PGUSER% -d %PGDATABASE% -f apply_leave_requests_migration.sql

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ====================================
    echo Migration applied successfully!
    echo ====================================
) else (
    echo.
    echo ====================================
    echo ERROR: Migration failed!
    echo ====================================
)

echo.
pause
