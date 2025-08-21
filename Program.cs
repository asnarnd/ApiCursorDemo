using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Text;

namespace ApiCursorDemo
{
    static class Program
    {
        const string DemoDataSource = "tcp:localhost";

        const string EncryptedTableName = @"""ContosoHR"".""HR"".""Employees""";
        const string PlaintextTableName = @"""ContosoHR"".""HR"".""EmployeesNotEncrypted""";

        struct Employee(SqlDataReader reader)
        {
            public int EmployeeID = reader.GetInt32(0);
            public string SSN = reader.GetString(1);
            public string FirstName = reader.GetString(2);
            public string LastName = reader.GetString(3);
            public decimal Salary = reader.GetDecimal(4);
        }

        static void OpenApiCursor(SqlConnection cn, string tableName,
            out int prepHandle, out int cursor)
        {
            ScrollOption scroll = ScrollOption.Dynamic;
            ConcurrencyControl concurrency = ConcurrencyControl.Optimistic;

            using SqlCommand cmd = cn.CreateCommand();
            cmd.CommandText = string.Format(Scripts.OpenCursor, tableName,
                (int)scroll, (int)concurrency);
            using SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.Default);
            if (reader.FieldCount < 1)
            {
                throw new DataException("No result sets.");
            }
            if (reader.Read())
            {
                throw new DataException("Unexpected non-empty result set.");
            }
            if (!reader.NextResult() || // Skip empty result set.
                !reader.Read())
            {
                throw new DataException("Missing second result set.");
            }
            prepHandle = reader.GetInt32(0);
            cursor = reader.GetInt32(1);
            Debug.Assert(reader.GetInt32(2) == (int)scroll);
            Debug.Assert(reader.GetInt32(3) == (int)concurrency);
        }

        static Employee FetchFirstRow(SqlConnection cn, int cursor)
        {
            FetchType mode = FetchType.First;
            int rowNum = 0;
            int cRows = 1;

            using SqlCommand cmd = cn.CreateCommand();
            cmd.CommandText = string.Format(Scripts.FetchRow, cursor, (int)mode,
                rowNum, cRows);
            using SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.Default);
            if (reader.FieldCount < 1)
            {
                throw new DataException("No result sets; expected exactly one.");
            }
            if (!reader.Read())
            {
                throw new DataException("Unexpected end of fetch buffer.");
            }
            return new Employee(reader);
        }

        static void UpdateCurrentRow(SqlConnection cn, int cursor, Employee employee)
        {
            CursorOpType opType = CursorOpType.Update;

            SqlParameter[] parameters =
            [
                new SqlParameter("p0", employee.SSN)
                {
                    SqlDbType = SqlDbType.Char,
                    Size = 11
                },
                new SqlParameter("p1", employee.FirstName)
                {
                    SqlDbType = SqlDbType.NVarChar,
                    Size = 50
                },
                new SqlParameter("p2", employee.LastName)
                {
                    SqlDbType = SqlDbType.NVarChar,
                    Size = 50
                },
                new SqlParameter("p3", SqlMoney.Zero + employee.Salary)
                {
                    SqlDbType = SqlDbType.Money
                }
            ];

            StringBuilder columnParametersForScript = new();
            columnParametersForScript.AppendLine(",@SSN=@p0");
            columnParametersForScript.AppendLine(",@FirstName=@p1");
            columnParametersForScript.AppendLine(",@LastName=@p2");
            columnParametersForScript.AppendLine(",@Salary=@p3");

            using SqlCommand cmd = cn.CreateCommand();
            cmd.CommandText = string.Format(Scripts.UpdateCursorRow, cursor, (int)opType,
                columnParametersForScript.ToString());
            cmd.Parameters.AddRange(parameters);
            using SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.SingleRow);
            if (reader.FieldCount < 1 || !reader.Read())
            {
                throw new DataException("Missing result set or data.");
            }
            int retCode = reader.GetInt32(0);
            if (retCode != 0)
            {
                throw new DataException("sp_cursor reported failure.");
            }
        }

        static void CloseApiCursor(SqlConnection cn, int prepHandle, int cursor)
        {
            using SqlCommand cmd = cn.CreateCommand();
            cmd.CommandText = string.Format(Scripts.CloseCursor, cursor, prepHandle);
            using SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.Default);
            if (reader.HasRows)
            {
                throw new InvalidProgramException(
                    "Result set not expected here.");
            }
        }

        static void DoDemo(string tableName)
        {
            SqlConnectionStringBuilder cnBuilder = new()
            {
                DataSource = DemoDataSource,
                IntegratedSecurity = true,
                TrustServerCertificate = true,
                Pooling = false,
                ColumnEncryptionSetting = SqlConnectionColumnEncryptionSetting.Enabled,
                ApplicationName = nameof(ApiCursorDemo)
            };
            using SqlConnection cn = new(cnBuilder.ToString());
            cn.Open();

            int prepHandle = -1;
            int cursor = -1;
            try
            {
                Console.WriteLine($"Opening RW cursor for {tableName}.");
                OpenApiCursor(cn, tableName, out prepHandle, out cursor);

                Employee employee = FetchFirstRow(cn, cursor);
                Console.WriteLine("First row:");
                Console.WriteLine($"    Employee: {employee.LastName}");
                Console.WriteLine($"    SSN: {employee.SSN}");
                Console.WriteLine($"    Salary: {employee.Salary}");

                // Time for a raise.
                employee.Salary += 200;

                UpdateCurrentRow(cn, cursor, employee);
                Console.WriteLine($"New salary: {employee.Salary}");
                Console.WriteLine();
            }
            finally
            {
                if (cursor != -1)
                {
                    CloseApiCursor(cn, prepHandle, cursor);
                }
            }
        }

        static void Main(string[] _)
        {
            DoDemo(PlaintextTableName);
            DoDemo(EncryptedTableName);
        }
    }
}
