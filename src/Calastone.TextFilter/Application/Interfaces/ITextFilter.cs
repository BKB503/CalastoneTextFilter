using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calastone.TextFilter.Application.Interfaces
{
    public interface ITextFilter
    {
        bool ShouldRemove(string word);
    }
}
