# ConferenceAttendees
1. Make sure Docker is installed and running on your machine.
2. Run following command to install SQL Server: docker pull mcr.microsoft.com/mssql/server
3. Run following command to run SQL Server container: docker run -e 'ACCEPT_EULA=Y' -e 'SA_PASSWORD=Test123!' -p 1400:1433 -d mcr.microsoft.com/mssql/server
4. Apply Database migration: Add-Migration Initial 
5. Update database: Update-Database