using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioAutomate.Library.Models
{
    interface ILabCommand
    {
        int Execute();
        Task<int> ExecuteAsync();

        bool CanExecute();
    
    
    }
}
