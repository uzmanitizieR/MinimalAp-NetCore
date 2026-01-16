using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierArc.Entity.Abstractions
{
    public abstract class AbstractEntity
    {
        public Guid Id { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set;}

        public bool IsDeleted { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }

    }
}
