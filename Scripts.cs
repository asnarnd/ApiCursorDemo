namespace ApiCursorDemo
{
    class Scripts
    {
        public const string OpenCursor = @"
declare @prepHandle int;
declare @cursorId int;
declare @scrollOpt int;
set @scrollOpt = {1};
declare @concurrencyOpt int;
set @concurrencyOpt = {2};
declare @rowCount int;
exec sp_cursorprepexec @prepHandle output, @cursorId output
    ,N''
	,N'Select * from {0}'
	,@scrollOpt output
	,@concurrencyOpt output
	,@rowCount output
	;
select @prepHandle, @cursorId, @scrollOpt, @concurrencyOpt;
";

        public const string FetchRow = @"
declare @rowNum int;
set @rowNum = {2};
declare @nRows int;
set @nRows = {3};
exec sp_cursorfetch {0}, {1}, @rowNum, @nRows;
";

        public const string UpdateCursorRow = @"
declare @retCode int;
exec @retCode=sp_cursor 
    {0}   -- cursor_handle
    ,{1}  -- optype
    ,0    -- ""all rows"" (only one)
    , ''  -- table (for joins, ambiguous cols)
    {2}   -- comma then values, if any
    ;
select @retCode;
";

        public const string CloseCursor = @"
exec sp_cursorclose {0}
exec sp_cursorunprepare {1}
";
    }
}
