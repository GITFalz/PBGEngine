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


    private static void SerializeValue(JsonHelper json, object value) => SerializeValue(json, value, value.GetType());
    private static void SerializeValue(JsonHelper json, object? value, Type type)
    {
        if (value == null)
            return;

        if (JsonHelper.TrySerializeSimpleValue(json, value))
            return;

        if (value is System.Collections.IList list)
        {
            json.Serialize("isArray", true);
            json.Serialize("count", list.Count);
            return;
        }

        if (type.IsClass)
        {
            //SerializeClass(json, value);
            return;
        }

        if (type.IsValueType)
        {
            PBGEngine.Log($"[INFO] : Value is a value type called '{type.FullName}'");
            //json.Serialize("type", type.FullName);
            return;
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
            try
            {
                json.Serialize("name", p.Name);
                json.Serialize("type", p.PropertyType.FullName);

                bool isStatic = p.GetGetMethod()?.IsStatic == true;
                if (p.CanRead)
                {
                    object? value = instance != null ? p.GetValue(instance) : (isStatic ? p.GetValue(null) : null);
                    SerializeValue(json, value, p.PropertyType);
                }
            }
            catch
            {
                PBGEngine.Log($"[ERROR] : Property '{p.Name}' in class '{type.FullName}'");
                throw;
            }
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
            PBGEngine.Log($"[WARNING] : Could not find node at path '{nodePath}'");
            return "";
        }

        if (!node.TryGetComponent(componentId, out var component))
        {
            PBGEngine.Log($"[WARNING] : Could not find component with id '{componentId}'");
            return "";
        }

        return SerializeComponent(component);
    }

    public static string GetNodeComponentsJson2(string nodePath)
    {
        if (!Scene.CurrentScene.GetNode(nodePath, out var node))
        {
            PBGEngine.Log($"[WARNING] : Could not find node at path '{nodePath}'");
            return "";
        }

        JsonHelper json = new();

        json.SerializeList(node.Components, "components", SerializeClass);

        return json.ToString();
    }

    public static string GetComponentFieldInfo(string data)
    {
        PBGEngine.Log(data);

        var path = JsonHelper.Parse<ComponentFieldJson>(data);
        if (path == null)
        {
            PBGEngine.Log($"[WARNING] : Failed to parse json as ComponentFieldJson");
            return "";
        }

        JsonHelper json = new();

        try
        {
            path.GetFieldInfo(json);
        }
        catch (Exception ex)
        {
            PBGEngine.Log($"[ERROR] : An error occured with exception: {ex}");
            return "";
        }

        return json.ToString();
    }

    public class ComponentFieldJson
    {
        public string? Path { get; set; } = null;
        public int? ID { get; set; } = null;
        public PathJson? In { get; set; } = null;

        public bool GetFieldInfo(JsonHelper json)
        {
            if (Path == null || !Scene.CurrentScene.GetNode(Path, out var node))
            {
                PBGEngine.Log($"[WARNING] : Could not find node at path '{Path}'");
                return false;
            }

            if (ID == null)
            {
                PBGEngine.Log($"[WARNING] : Component id is null");
                return false;
            }

            if (!node.TryGetComponent(ID.Value, out var component))
            {
                PBGEngine.Log($"[WARNING] : Could not find component with id '{ID}'");
                return false;
            }

            if (In == null)
            {
                PBGEngine.Log($"[WARNING] : No path was found");
                return false;
            }

            In.GetFieldInfo(json, component);
            return true;
        }
    }

    public class PathJson
    {
        public string? Name { get; set; } = null;
        public int? Index { get; set; } = null;
        public PathJson? In { get; set; } = null;

        public bool GetFieldInfo(JsonHelper json, object parentInstance)
        {
            PBGEngine.Log(Name + " " + parentInstance.GetType().FullName);
            if (Name == null)
            {
                PBGEngine.Log("[WARNING] : No name");
                return false;
            }

            Type parentType = parentInstance.GetType();

            // if parent is an array
            if (Index != null)
            {
                if (parentInstance is not System.Collections.IList list)
                {
                    PBGEngine.Log($"[WARNING] : An index was used to get info but parent isn't an array");
                    return false;
                }

                int index = Index.Value;
                if (index < 0 || index >= list.Count)
                {
                    PBGEngine.Log($"[WARNING] : Index is out of bounds '{Index}' -> '{list.Count}'");
                    return false;
                }

                SerializeObject(Name, json, list[index]);
                return true;
            }

            var field = parentType.GetField(Name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (field == null)
            {
                PBGEngine.Log($"[WARNING] : No field with name '{Name}'");
                return false;
            }

            var value = field.GetValue(parentInstance);
            if (value == null)
            {
                PBGEngine.Log($"[WARNING] : Field '{Name}' has no value");
                json.Serialize("value");
                return true;
            }

            SerializeObject(Name, json, value);

            return true;
        }

        private static Type? GetElementType(object instance)
        {
            var type = instance.GetType();
            return type.IsArray ? type.GetElementType() : type.GetGenericArguments().FirstOrDefault();
        }

        public void SerializeObject(string name, JsonHelper json, object? obj)
        {
            if (obj == null)
                return;

            var type = obj.GetType();
            PBGEngine.Log("Serializing object: " + type.FullName);

            if (In == null)
            {
                if (JsonHelper.TrySerializeSimpleValue(json, obj))
                {
                    json.Serialize("name", name);
                    return;
                }

                if (obj is System.Collections.IList list)
                {
                    var elementType = GetElementType(list);
                    json.Serialize("name", name);
                    json.SerializeList(list, "elements", (json, obj, index) =>
                    {
                        json.Serialize("name", obj?.GetType().FullName);
                        json.Serialize("index", index);
                    });
                    return;
                }

                if (type.IsClass)
                {
                    SerializeClass(json, obj);
                    return;
                }

                if (type.IsValueType)
                {
                    SerializeClass(json, obj);
                    return;
                }

                return;
            }
            
            In.GetFieldInfo(json, obj);
        }
    }
}