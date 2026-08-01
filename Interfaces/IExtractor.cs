using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVentasDW.Worker.Interfaces
{
    public interface IExtractor
    {
        Task ExtraerAsync();
    }
}
