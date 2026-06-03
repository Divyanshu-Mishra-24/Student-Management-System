#!/bin/bash

docker exec -it sqlserver /opt/mssql-tools18/bin/sqlcmd \
-S localhost -U sa -P 'YourStrong@Pass123' -C \
-Q "SELECT name FROM sys.databases;"