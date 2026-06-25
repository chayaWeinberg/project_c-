using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.Core.DO
{
    [Flags]

    public enum ContactPreference
    {
        None = 0,
        Email = 1,
        SMS = 2,
        WhatsApp = 4
    }
}
