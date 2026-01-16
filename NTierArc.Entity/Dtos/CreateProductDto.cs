using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierArc.Entity.Dtos
{
    public sealed record CreateProductDto(string Name, decimal UnitPrice, Guid CategoryId);
}
