
using System;

namespace CodeKatas.Bowling.Core.Exceptions
{
    public class InvalidRollException : Exception
    {
        public InvalidRollException(string message) : base(message) { }
    }
}
