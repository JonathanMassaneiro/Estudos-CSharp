
using System;

public class FaltasInvalidasException : Exception
{
    public FaltasInvalidasException(string mensagem) : base(mensagem)
    {
    }
}
