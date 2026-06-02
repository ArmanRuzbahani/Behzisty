using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Enums
{
    public enum FileType : byte
    {
        Poster = 1,
        Motion = 2,
        Image = 3,
        Document = 4,
        DocumentImage = 5,
        Avatar = 6,
    }
}
