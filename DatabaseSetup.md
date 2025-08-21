# Demo: Theory, Setup, and Execution
The demo requires access to a database containing a particular pair of tables.  Both tables have the same column data type schema, but one of them is created with Always Encrypted column-level encryption applied to some of its columns.

When the program runs, the non-AE table is first "opened" for API cursor access. Its first row is read, and then updated via `sp_cursor`. Next, the AE-enabled table undergoes the same access sequence, but fails with the very famous "operand type clash" exception. The failure demonstrates the lack of support for API cursor positional updates of AE-enabled columns in SQL Server/MDS.

## Create the Tables
We slightly modify the recipe given in steps 1 & 2 of ["Tutorial: Getting started with Always Encrypted"](https://learn.microsoft.com/sql/relational-databases/security/encryption/always-encrypted-tutorial-getting-started?view=sql-server-ver15&tabs=ssms) to create both tables and data.

i. Use step 1 of the [tutorial](https://learn.microsoft.com/sql/relational-databases/security/encryption/always-encrypted-tutorial-getting-started?view=sql-server-ver15&tabs=ssms) to create the **Employees** table and enter two rows of data.
ii. Before proceeding to step 2 of the tutorial, duplicate the table and data created in step i above into a new table named **EmployeesNotEncrypted**.  Helpful notes:
	* [Duplicating tables](https://learn.microsoft.com/sql/relational-databases/tables/duplicate-tables?view=sql-server-ver15)
	* [Copying data](https://learn.microsoft.com/sql/relational-databases/tables/copy-columns-from-one-table-to-another-database-engine?view=sql-server-ver15)
iii. Encrypt the **SSN** and **Salary** columns of the **Employees** table ONLY, exactly as directed by step 3 of the tutorial.

## Adapt the Program
In its current form, the program accesses the database with "Data Source=tcp:localhost" in the connection string.  This is defined in the constant `DemoDataSource` in the `Program` class.

The full connection string passed to the `SqlConnection` instances used in the demo is defined in the first statement of the `Program.DoDemo` method.

## Compile and Run the Program
The program is a .NET 8 Console program that may be invoked without CLI arguments.  The program was developed in Visual Studio 2022 Pro, with access to nuget.org repos.