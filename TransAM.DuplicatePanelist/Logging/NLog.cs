using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NLog;

namespace TransAM.DuplicatePanelist.Logging
{
    public static class NLog
    {
        public static readonly Logger ClassLogger = LogManager.GetCurrentClassLogger();
    }
}
