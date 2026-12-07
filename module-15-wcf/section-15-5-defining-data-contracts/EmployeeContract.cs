using System.Runtime.Serialization;

namespace DataContractsDemo;

/// <summary>
/// Directly models the Student Guide §15-5 Employee DataContract (p. 15-29),
/// plus an unannotated property to prove DataContract's opt-in serialization model (p. 15-31).
/// </summary>
[DataContract(Namespace = "http://hott.demos/HR")]
public class EmployeeContract
{
    [DataMember(Order = 1)]
    public int EmployeeID { get; set; }

    [DataMember(Order = 2)]
    public string Name { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public double Pay { get; set; }

    // NOT decorated with [DataMember] -> omitted from the wire XML automatically!
    public string InternalReviewNotes { get; set; } = string.Empty;
}
