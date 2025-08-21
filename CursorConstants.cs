namespace ApiCursorDemo
{
    enum ConcurrencyControl
    {
        ReadOnly = 1,
        ScrollLocks = 2,
        Optimistic = 4,

        AllowDirect = 0x2000,
        UpdateInPlace = 0x4000,
        CheckAcceptedOptions = 0x8000,
        ReadOnlyAcceptable = 0x10000,
        ScrollLocksAcceptable = 0x20000,
        OptimisticAcceptable = 0x40000, // also 0x80000
    }

    enum CursorOpType
    {
        Update = 0x0001,
        Delete = 0x0002,
        Insert = 0x0004,
        Refresh = 0x0008,
        Lock = 0x00010,
        SetPosition = 0x0020,
        Absolute = 0x0040
    }

    enum FetchType
    {
        First = 0x001,
        Next = 0x002,
        Prev = 0x004,
        Last = 0x008,
        Absolute = 0x0010,
        Relative = 0x0020,
        // 0x0040 is intentionally undefined/reserved.
        Refresh = 0x0080,
        Info = 0x0100,
        PrevNoAdjust = 0x0200,
        SkipUpdateConcurrency = 0x400
    }

    enum ScrollOption
    {
        KeySet = 1,
        Dynamic = 2,
        ForwardOnly = 4,
        Static = 8,
        FastForward = 16,

        ParameterizedStatement = 0x1000,
        AutoFetch = 0x2000,
        AutoClose = 0x4000,
        CheckAcceptedTypes = 0x8000,

        // Fallback modes.
        KeySetAcceptable = 0x10000,
        DynamicAcceptable = 0x20000,
        ForwardOnlyAcceptable = 0x40000,
        StaticAcceptable = 0x80000,
        FastForwardAcceptable = 0x100000,
    }
}
