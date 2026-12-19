using System;

namespace QA.DotNetCore.Caching.Distributed.Internals
{
    internal class CacheDataSerializationException<TValue> : ApplicationException
    {
        public TValue Value { get; }

        public CacheDataSerializationException(string message, TValue value, Exception inner) : base(message, inner)
        {
            Value = value;
        }
    }
}
