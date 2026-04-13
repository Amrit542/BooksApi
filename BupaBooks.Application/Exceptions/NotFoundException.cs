using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.Exceptions
{
    public class NotFoundException(string name, object key)
        : Exception($"{name} with key {key} was not found.");
}
