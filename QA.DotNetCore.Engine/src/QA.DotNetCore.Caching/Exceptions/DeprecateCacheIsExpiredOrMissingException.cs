using System;

namespace QA.DotNetCore.Caching.Exceptions
{
    public class DeprecateCacheIsExpiredOrMissingException : Exception
    {
        public DeprecateCacheIsExpiredOrMissingException() { }
        public DeprecateCacheIsExpiredOrMissingException(string message) : base(message) { }
        public DeprecateCacheIsExpiredOrMissingException(string message, Exception inner) : base(message, inner) { }
    }
}
