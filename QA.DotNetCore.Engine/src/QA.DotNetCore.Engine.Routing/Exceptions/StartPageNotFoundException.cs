using System;

namespace QA.DotNetCore.Engine.Routing.Exceptions
{
    public class StartPageNotFoundException : Exception
    {
        public StartPageNotFoundException(string message) : base($"Not found \"start-page\" binding for host: \"{message}\"") { }
        public StartPageNotFoundException(string message, Exception inner) : base(message, inner) { }
    }
}
