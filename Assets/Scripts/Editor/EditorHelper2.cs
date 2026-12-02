using System.Reflection;
using PBG.Core;
using PBG.Serialization;

namespace PBG.Editor;

public static partial class EditorHelper
{   
    public static bool IsStatic(this MemberInfo member)
    {
        return member switch
        {
            FieldInfo field => field.IsStatic,
            PropertyInfo property => property.GetGetMethod()?.IsStatic == true,
            MethodInfo method => method.IsStatic,
            _ => false
        };
    }

    private static bool IsRestricted(this Type type) => type.GetCustomAttribute<RestrictedAttribute>() != null;
    private static bool IsExposed(this MemberInfo member) => member.GetCustomAttribute<ExposeAttribute>() != null;
    
    private static PropertyInfo[] GetTypeProperties(Type type, bool isClassRestricted, bool isStatic = false)
    {
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | (isStatic ? BindingFlags.Static : BindingFlags.Instance));
        return isClassRestricted ? [.. properties.Where(p => p.CanRead && p.IsExposed())] : properties;
    }

    private static FieldInfo[] GetTypeFields(Type type, bool isClassRestricted, bool isStatic = false)
    {
        var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | (isStatic ? BindingFlags.Static : BindingFlags.Instance));
        return isClassRestricted ? [.. fields.Where(f => f.IsExposed())] : fields;
    }

    private static MethodInfo[] GetTypeMethods(Type type, bool isClassRestricted, bool isStatic = false)
    {
        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | (isStatic ? BindingFlags.Static : BindingFlags.Instance));
        return isClassRestricted ? [.. methods.Where(m => m.IsExposed())] : methods;
    }


    private static void SerializeValue(JsonHelper json, object? value, Type type)
    {
        if (JsonHelper.TrySerializeSimpleValue(json, value, type)){}
        else 
        {
            json.Serialize("expandable", true);
        }
    }
    
    public static void SerializeClass(JsonHelper json, object instance) => SerializeClass(json, instance.GetType(), instance);
    public static void SerializeClass(JsonHelper json, Type type, object? instance)
    {
        bool isRestricted = type.IsRestricted();
        
        var fields =     GetTypeFields(type, isRestricted, instance == null);
        var properties = GetTypeProperties(type, isRestricted, instance == null);
        var methods =    GetTypeMethods(type, isRestricted, instance == null);

        json.Serialize("name", type.FullName);

        if (instance is ScriptingNode scriptingNode)
            json.Serialize("componentId", scriptingNode.ID);
            
        if (fields.Length > 0)
        json.SerializeList(fields, "fields", (json, f) =>
        {
            json.Serialize("name", f.Name);
            json.Serialize("type", f.FieldType.FullName);

            bool isStatic = f.IsStatic == true;
            object? value = instance != null ? f.GetValue(instance) : (isStatic ? f.GetValue(null) : null);
            SerializeValue(json, value, f.FieldType);
        });
        if (properties.Length > 0)
        json.SerializeList(properties, "properties", (json, p) =>
        {
            json.Serialize("name", p.Name);
            json.Serialize("type", p.PropertyType.FullName);

            bool isStatic = p.GetGetMethod()?.IsStatic == true;
            object? value = instance != null ? p.GetValue(instance) : (isStatic ? p.GetValue(null) : null);
            SerializeValue(json, value, p.PropertyType);
        });
        if (methods.Length > 0)
        json.SerializeList(methods, "methods", (json, m) =>
        {
            var parameters = m.GetParameters();

            json.Serialize("name", m.Name);
            json.Serialize("count", parameters.Length);
        });
    }

    public static string SerializeComponent(ScriptingNode component)
    {
        JsonHelper json = new();

        SerializeClass(json, component);

        return json.ToString();
    }

    public static string SerializeComponent(string nodePath, int componentId)
    {
        if (!Scene.CurrentScene.GetNode(nodePath, out var node))
        {
            Console.WriteLine($"[WARNING] : Could not find node at path '{nodePath}'");
            return "";
        }

        if (!node.GetComponent(componentId, out var component))
        {
            Console.WriteLine($"[WARNING] : Could not find component with id '{componentId}'");
            return "";
        }

        return SerializeComponent(component);
    }

    public static string GetNodeComponentsJson2(string nodePath)
    {
        if (!Scene.CurrentScene.GetNode(nodePath, out var node))
        {
            Console.WriteLine($"[WARNING] : Could not find node at path '{nodePath}'");
            return "";
        }

        JsonHelper json = new();

        json.SerializeList(node.Components, "components", SerializeClass);

        return json.ToString();
    }

    public static string GetComponentFieldInfo(string data)
    {
        Console.WriteLine(data);

        var path = JsonHelper.Parse<ComponentFieldJson>(data);
        if (path == null)
        {
            Console.WriteLine($"[WARNING] : Failed to parse json as ComponentFieldJson");
            return "";
        }

        JsonHelper json = new();

        try
        {
            path.GetFieldInfo(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] : An error occured with exception: {ex}");
            return "";
        }

        return json.ToString();
    }

    public class ComponentFieldJson
    {
        public string? NodePath { get; set; } = null;
        public string? ComponentId { get; set; } = null;
        public PathJson? Path { get; set; } = null;

        public bool GetFieldInfo(JsonHelper json)
        {
            if (NodePath == null || !Scene.CurrentScene.GetNode(NodePath, out var node))
            {
                Console.WriteLine($"[WARNING] : Could not find node at path '{NodePath}'");
                return false;
            }

            if (ComponentId == null)
            {
                Console.WriteLine($"[WARNING] : Component id is null");
                return false;
            }

            int id = int.Parse(ComponentId);

            if (!node.GetComponent(id, out var component))
            {
                Console.WriteLine($"[WARNING] : Could not find component with id '{id}'");
                return false;
            }

            if (Path == null)
            {
                Console.WriteLine($"[WARNING] : No path was found");
                return false;
            }

            Path.GetFieldInfo(json, component);
            return true;
        }
    }

    public class PathJson
    {
        public string? Name { get; set; } = null;

        public bool GetFieldInfo(JsonHelper json, object parentInstance)
        {
            Console.WriteLine(Name + " " + parentInstance.GetType().FullName);
            if (Name == null)
            {
                Console.WriteLine("[WARNING] : No name");
                return false;
            }

            Type parentType = parentInstance.GetType();
            var field = parentType.GetField(Name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (field == null)
            {
                Console.WriteLine($"[WARNING] : No field with name '{Name}'");
                return false;
            }

            var value = field.GetValue(parentInstance);
            if (value == null)
            {
                Console.WriteLine($"[WARNING] : Field '{Name}' has no value");
                json.Serialize("value", null);
                return true;
            }

            if (!JsonHelper.TrySerializeSimpleValue(json, value, field.FieldType))
            {
                var fieldType = field.FieldType;
                Console.WriteLine((value is System.Collections.IList) + " " + fieldType.FullName);
                if (value is System.Collections.IList list)
                {
                    Type elementType = fieldType.IsArray ? fieldType.GetElementType()! : fieldType.GetGenericArguments()[0];
                        
                    json.Serialize("isArray", true);
                    json.Serialize("type", elementType.FullName);
                    json.Serialize("count", list.Count);
                }
                else if (fieldType.IsClass)
                {
                    SerializeClass(json, value);
                }
                else 
                {
                    json.Serialize("value", null);
                    json.Serialize("type", fieldType.FullName);
                    return true;
                }
            }

            return true;
        }
    }
}