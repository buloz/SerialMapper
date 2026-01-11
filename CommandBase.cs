using System;
using System.Collections.Generic;
using System.Text;

namespace Dummy
{
    internal abstract class CommandBase
    {
        public Target Target { get; set; }

        public abstract Command Command { get; }

        public abstract object GetValue();
    }
}
