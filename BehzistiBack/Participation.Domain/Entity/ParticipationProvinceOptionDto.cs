using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class ParticipationProvinceOptionDto
    {
        public int? ParticipationProvinceOptionId { get; set; }
        public int? ProvinceId { get; set; }  
        public bool IsHeadquarters { get; set; }
        public string DisplayTitle { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
