using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncCommand
{
    internal class LoginCommand<T> : AsyncCommandBase<T>
    {
        protected override Task ExecuteAsync(object? parameter)
        {
            throw new NotImplementedException();
        }
    }
}
