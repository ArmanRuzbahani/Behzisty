using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class ContributionCancelHistoryDto
    {
        public int CancelHistoryID { get; set; }

        public int CancelRequestID { get; set; }

        public int UserID { get; set; }

        public byte ActionType { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
