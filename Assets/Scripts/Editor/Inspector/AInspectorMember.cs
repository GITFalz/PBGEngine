using PBG.UI;

namespace PBG.Editor;

public abstract class AInspectorMember(int indent, IInspectorParent parent, string name) : IInspectorParent, IDisposable
{
    public List<InspectorMember> Members = [];

    public readonly int Indent = indent;
    public IInspectorParent Parent = parent;
    public string Name = name;

    public UICol? Collection;

    public void Add(InspectorMember member)
    {
        Members.Add(member);
    }

    public InspectorMember New(InspectorMemberType memberType, string name, int count = -1, int index = -1, object? value = null)
    {
        //Console.WriteLine(name + " " + Indent);
        var m = new InspectorMember(Indent + 1, this, memberType, name, count, index, value);
        Members.Add(m);
        return m;
    }

    public abstract UICol GenerateUI(UICol mainCollection);
    public abstract void GenerateChildUI(UICol mainCollection);
    public abstract InspectorComponent GetParentComponent();
    public abstract JsonHelper SerializePath(Action<JsonHelper> action);

    public void Dispose()
    {
        foreach (var m in Members)
            m.Dispose();
        Members.Clear();
    }
}
