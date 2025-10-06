# ApiCursorDemo

This demonstrates techniques to access SQL Server tables and views using the [API Cursor](https://learn.microsoft.com/en-us/sql/relational-databases/cursors?view=sql-server-ver17#cursor-implementations) interface with a modern, managed-code SQL Server driver. Programmers charged with migrating legacy ODBC and OLEDB based applications that employ "row-level" functions such as [SqlFetch](https://learn.microsoft.com/en-us/sql/odbc/reference/syntax/sqlfetch-function?view=sql-server-ver17) may consider such techniques when mandated to use [Microsoft's preferred](https://learn.microsoft.com/en-us/sql/connect/ado-net/introduction-microsoft-data-sqlclient-namespace?view=sql-server-ver17) SQL Server programming interface, [SqlClient](https://github.com/dotnet/SqlClient), while avoiding changes to database schema and business logic.

Instructions for compiling and running are found in [DatabaseSetup.md](DatabaseSetup.md).

Caveat: SqlClient [currently does not support](https://github.com/dotnet/SqlClient/issues/3580) the [Always Encrypted feature](https://learn.microsoft.com/en-us/sql/connect/ado-net/sql/sqlclient-support-always-encrypted?view=sql-server-ver17) when using the API Cursor interface for positional updates.  The demo also illustrates this shortcoming.
