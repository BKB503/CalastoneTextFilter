using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calastone.TextFilter.Application.Interfaces
{
    public interface ITextFilterService
    {
        IReadOnlyList<string> Apply(IEnumerable<string> words);
    }
}
