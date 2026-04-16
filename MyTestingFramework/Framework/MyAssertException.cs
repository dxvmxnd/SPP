using System;

namespace MyTestingFramework.Framework;


public class MyAssertException : Exception
{
    public MyAssertException(string message) : base(message)
    {
    }
}