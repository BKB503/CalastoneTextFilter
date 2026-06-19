using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calastone.TextFilter.Application.Interfaces
{
    public interface ITextFilteringWorkflowService
    {
        Task RunAsync(string inputFilePath, CancellationToken cancellationToken = default);
    }
}
