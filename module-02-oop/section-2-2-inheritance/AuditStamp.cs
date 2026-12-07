using System;

namespace InheritanceDemo
{
    // ------------------------------------------------------------------------
    // 4. Sealed Classes & Sealed Methods (SG p. 2-61 to 2-63)
    // ------------------------------------------------------------------------
    public sealed class AuditStamp
    {
        public DateTime CreatedUtc { get; } = DateTime.UtcNow;
        public string Tag { get; }

        public AuditStamp(string tag)
        {
            Tag = tag;
        }
    }
}
