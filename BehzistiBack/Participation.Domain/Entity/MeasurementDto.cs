using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public sealed class MeasurementDto
    {
        public int? MeasurementId { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
