using NTierArc.Entity.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierArc.Entity.Models
{
   public sealed class Order : AbstractEntity
    {

        public DateTimeOffset OrderDate { get; set; }

        public int Quantity { get; set; }

        public Guid ProductId { get; set; }
    }
}
