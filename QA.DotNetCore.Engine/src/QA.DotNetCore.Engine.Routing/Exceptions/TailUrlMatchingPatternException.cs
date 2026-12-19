using System;

namespace QA.DotNetCore.Engine.Routing.Exceptions
{
    public class TailUrlMatchingPatternException : Exception
    {
        public TailUrlMatchingPatternException(string message) : base(message) { }
        public TailUrlMatchingPatternException(string message, Exception inner) : base(message, inner) { }
    }
}
