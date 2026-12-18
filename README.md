# ConferenceAttendees API
1. Make sure Docker is installed and running on your machine.
2. Run following command to install SQL Server: docker pull mcr.microsoft.com/mssql/server
3. Run following command to run SQL Server container: docker run -e 'ACCEPT_EULA=Y' -e 'SA_PASSWORD=Test123!' -p 1400:1433 -d mcr.microsoft.com/mssql/server
4. Apply Database migration: Add-Migration Initial 
5. Update database: Update-Database
6. Add Seq: docker pull datalust/seq
7. Run: docker run --name seq -d --restart unless-stopped -e ACCEPT_EULA=Y -e SEQ_PASSWORD=Test123! -p 5341:80 datalust/seq:latest


# ConferenceAttendees MVC
kiota generate --language CSharp --class-name ServiceClient --namespace-name ConferenceAttendees.Mvc.Services.Base --openapi v1.yaml --output ./ConferenceAttendees.Mvc/Services/Base --exclude-backward-compatible