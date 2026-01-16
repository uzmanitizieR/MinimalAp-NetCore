using NTierArc.Entity.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierArc.Entity.Models
{
    public sealed  class Product : AbstractEntity
    {

        public required string Name { get; set; }

        public decimal UnitPrice { get; set; }

        public Guid CategpryId { get; set; }


    }
}
