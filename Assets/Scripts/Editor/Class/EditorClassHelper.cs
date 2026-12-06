using PBG.Core;
using PBG.MathLibrary;

namespace PBG.Editor;

public class LookupClassJson
{
    public ClassType? Type { get; set; }

    // If the class is a component
    public string? Path { get; set; }
    public int? ID { get; set; }

    // If the class is static
    public string? Name { get; set; }

    // The member we are alooking for, if it is null, then this class is the target
    public LookupMemberJson? Member { get; set; }

    public IClassLookup? Lookup;

    public int Init()
    {
        if (Type == ClassType.Component)
            return InitAsComponent();
        if (Type == ClassType.Static)
            return InitAsStaticClass();

        return Warn("Type is null");
    }

    public int InitAsComponent()
    {
        if (Path == null || ID == null)
            return Warn("No path or index given");

        if (!Scene.CurrentScene.GetNode(Path, out var node))
            return Warn($"No node found at path '{Path}'");
            
        if (!node.TryGetComponent(ID.Value, out var component))
            return Warn($"No component found with id '{ID}'");

        MemberLookup? memberLookup = null;
        if (Member != null && Member.Init(component, out var lookup))
            memberLookup = lookup;

        Lookup = new ComponentLookup(node, component, memberLookup);

        return 0;
    }

    public int InitAsStaticClass()
    {
        //Lookup = new StaticClassLookup();

        return -1;
    }

    private static int Warn(string msg)
    {
        Console.WriteLine($"[WARNING] : {msg}");
        return -1;
    }  
}

public class LookupMemberJson
{   
    // When it is a member
    public string? Name { get; set; }
    public MemberType? Type { get; set; }

    // When it is an element inside of an array
    public int? Index { get; set; }

    public LookupMemberJson? Member { get; set; }

    private static Type? GetElementType(object instance)
    {
        var type = instance.GetType();
        return type.IsArray ? type.GetElementType() : type.GetGenericArguments().FirstOrDefault();
    }

    public bool Init(object parent, out MemberLookup? lookup)
    {
        lookup = null;
        if (Name == null)
            return Warn("No name given");

        var parentType = parent.GetType();
        
        if (Index != null)
        {
            // Handle array element lookup
            if (parent is not System.Collections.IList list)
                return Warn("Parent is not a list");

            if (Index < 0 || Index >= list.Count)
                return Warn($"Index {Index} is out of bounds for list of size {list.Count}");

            Type? elementType = GetElementType(list);
            var element = list[Index.Value];

            MemberLookup? memberLookup = null;
            if (Member != null && element != null)
                Member.Init(element, out memberLookup);

            lookup = new MemberLookup(elementType, element, memberLookup);

            return true;
        }

        if (Type == MemberType.Field)
        {
            var field = parentType.GetField(Name);
            if (field == null)
                return Warn($"No field found called '{Name}'");

            Type? elementType = GetElementType(field);
            var value = field.GetValue(parent);

            MemberLookup? memberLookup = null;
            if (Member != null && value != null)
                Member.Init(value, out memberLookup);

            lookup = new MemberLookup(elementType, value, memberLookup);

            return true;
        }

        if (Type == MemberType.Property)
        {
            var property = parentType.GetProperty(Name);
            if (property == null)
                return Warn($"No property found called '{Name}'");

            if (!property.CanRead)
                return Warn($"Property cannot be read");

            Type? elementType = GetElementType(property);
            var value = property.GetValue(parent);

            MemberLookup? memberLookup = null;
            if (Member != null && value != null)
                Member.Init(value, out memberLookup);

            lookup = new MemberLookup(elementType, value, memberLookup);
            
            return true;
        }

        return Warn("Type is null");
    }

    private static bool Warn(string msg)
    {
        Console.WriteLine($"[WARNING] : {msg}");
        return false;
    }  
}


public interface IClassLookup
{
    void Serialize(JsonHelper json);
}

public class ComponentLookup(TransformNode Node, ScriptingNode Component, MemberLookup? Member) : IClassLookup
{
    public Type Type = Component.GetType();

    public void Serialize(JsonHelper json)
    {
        if (Member == null)
            EditorHelper.SerializeClass(json, Component);
        else    
            Member.Serialize(json);
    }
}

public class StaticClassLookup(Type Type) : IClassLookup
{
    public void Serialize(JsonHelper json)
    {
        
    }
}



public class MemberLookup(Type? Type, object? Value, MemberLookup? Member)
{
    public void Serialize(JsonHelper json)
    {
        if (Value == null || Type == null)
        {
            json.Serialize("value");
            return;
        }

        if (Member == null)
        {
            if (JsonHelper.TrySerializeSimpleValue(json, Value)) 
                return;
            
            if (Type.IsClass)
                EditorHelper.SerializeClass(json, Value);

            return;
        }

        Member.Serialize(json);
    }
}


public enum MemberType
{
    Field,
    Property
}
    
public enum ClassType
{
    Component,
    Static
}