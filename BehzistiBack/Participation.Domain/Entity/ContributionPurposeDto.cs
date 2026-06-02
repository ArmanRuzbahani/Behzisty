using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class ContributionPurposeDto
    {
        public int ContributionPurposeID { get; set; }
        public string? Description { get; set; }
    }
}
