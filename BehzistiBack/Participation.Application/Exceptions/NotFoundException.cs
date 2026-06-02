using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Exceptions
{
    public class NotFoundException(string name, object key)
     : ApplicationException($"Entity with name \"{name}\" and key \"{key}\" was not found")
    {
    }

}
