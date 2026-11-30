using System;

namespace Riok.Mapperly.IntegrationTests.Helpers
{
    [Flags]
    public enum Versions
    {
        NETFRAMEWORK4_8 = 1 << 0,
        NET10_0 = 1 << 5,
        NET11_0 = 1 << 6,
    }
}
