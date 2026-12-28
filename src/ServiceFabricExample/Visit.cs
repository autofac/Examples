using System.Runtime.Serialization;

namespace ServiceFabricExample;

[DataContract]
public class Visit
{
    [DataMember]
    public int Count
    {
        get;
        set;
    }

    [DataMember]
    public string ServedBy
    {
        get;
        set;
    } = string.Empty;
}
