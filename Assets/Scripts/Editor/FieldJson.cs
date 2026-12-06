using PBG.Graphics;
using PBG.MathLibrary;
using PBG.Pipes;
using PBG.UI;

namespace PBG.Editor;

public class FieldJson
{
    public string? Name { get; set; }
    public string? Value { get; set; }
    public string? Type { get; set; }
    public string? Expandable { get; set; }
    public int? Index { get; set; }

    public bool? IsArray { get; set; }
    public int? Count { get; set; }
    public string? ChildType { get; set; }
    
    public List<FieldJson>? Properties { get; set; } = null;
    public List<FieldJson>? Fields { get; set; } = null;
    public List<FieldJson>? Elements { get; set; } = null;
    //public List<JsonMethod>? Methods { get; set; } = null;


    public static UICol? CurrentCol;

    public InspectorMember? GenerateInspectorTree(AInspectorMember member, InspectorMemberType memberType)
    {
        if (Name == null)
            return null;

        InspectorMember component;

        if (Index != null)
            memberType |= InspectorMemberType.Element;
        
        bool isArray = IsArray ?? false;
        if (isArray)
        {
            component = member.New(memberType | InspectorMemberType.List, Name, Count ?? 0, Index ?? -1);
        }
        else
        {
            object? value = null;
            if (Value != null && Type != null)
                value = JsonHelper.Deserialize(Value, Type);
                
            component = member.New(memberType, Name, index: Index ?? -1, value: value);
        }

        GenerateInspectorTreeChildren(component);

        return component;
    }

    public void GenerateInspectorTreeChildren(InspectorMember member)
    {
        if (Properties != null)
        foreach (var property in Properties)
            property.GenerateInspectorTree(member, InspectorMemberType.Property);

        if (Fields != null)
        foreach (var field in Fields)
            field.GenerateInspectorTree(member, InspectorMemberType.Field);

        if (Elements != null)
        foreach (var element in Elements) 
            element.GenerateInspectorTree(member, InspectorMemberType.Element);
    }

    public UIVCol GenerateField()
    {
        string name = Name ?? "N/A";
        var col = new UIVCol(grow_children, w_full, spacing_[2]);

        bool isArray = IsArray ?? false;
        int count = Count == null ? 0 : Count.Value;

        /*
        if (isArray)
        {
            for (int i = 0; i < count; i++)
            {
                col += new UIVCol(grow_children, w_full)[
                    new UICol(h_[20], w_full)[
                        new UIText(""+i, gray_[70], left_[5], middle_left, fs_[0.9f]),
                        new UIText($"Expandable", fs_[0.9f], gray_[70], right_[5], middle_right)
                    ]
                ].OnClick(c =>
                {
                    var json = new JsonHelper();

                    json.Serialize("nodePath", EditorMenu.CurrentNodePath);
                    json.Serialize("componentId", ComponentId);
                    json.SerializeObject("path", () =>
                    {
                        json.Serialize("name", Name);
                        json.Serialize("index", i);
                    });

                    Console.WriteLine($"Requesting field info for component {ComponentId} and field {Name} at path {EditorMenu.CurrentNodePath}");

                    CurrentCol = c;

                    GameWindow.Send(new CommandBuilder(CommandType.ComponentFieldInfo, 0).Append(json.ToString()));
                });
            }
        }
        else if (Value == null && Expandable != null && Expandable.Equals("true", StringComparison.OrdinalIgnoreCase))
        {
            col += new UIVCol(grow_children, w_full)[
                new UICol(h_[20], w_full)[
                    new UIText(name.Length > 15 ? $"{name[..12]}..." : name, gray_[70], left_[5], mc_[name.Length.Min(15)], middle_left, fs_[0.9f]),
                    new UIText($"Expandable - {count}", fs_[0.9f], gray_[70], right_[5], middle_right)
                ]
            ].OnClick(c =>
            {
                var json = new JsonHelper();

                json.Serialize("nodePath", EditorMenu.CurrentNodePath);
                json.Serialize("componentId", ComponentId);
                json.SerializeObject("path", () =>
                {
                    json.Serialize("name", Name);
                });

                Console.WriteLine($"Requesting field info for component {ComponentId} and field {Name} at path {EditorMenu.CurrentNodePath}");

                CurrentCol = c;

                GameWindow.Send(new CommandBuilder(CommandType.ComponentFieldInfo, 0).Append(json.ToString()));
            });
        }
        else if (Value != null && Type != null)
        {
            var value = JsonHelper.Deserialize(Value, Type);
            if (value is bool b)
            {
                col += BaseValue(name, 
                    new UICol(middle_left, w_[16], h_[16], blank_full_g_[10], b ? selected : empty).OnClick(col => {
                        col.IsSelected = !col.IsSelected;
                        var img = col.GetElement<UIImg>();
                        img?.UpdateColor(col.IsSelected ? "#3d7a4d" : "#1a1a1a");
                        //setValue.Invoke(col.IsSelected.ToString());
                    })[
                        new UIImg(middle_center, w_[12], h_[12], blank_full, hex_[b ? "#3d7a4d" : "#1a1a1a"])
                    ]
                );
            }
            else if (value is int i)
            {
                //col += CreateField(name, i, text_type_numeric, field => setValue.Invoke(field.GetInt().ToString()));
            }
            else if (value is float f)
            {
                //col += CreateField(name, f, text_type_decimal, field => setValue.Invoke(field.GetFloat().ToString()));
            }
            else if (value is IVector vector)
            {
                IStyleData text_type = vector is IVector<float> ? text_type_decimal : text_type_numeric;

                col += NameSection(name);

                col += CreateField("X", vector.GetElementAt(0), text_type, out var vx);
                col += CreateField("Y", vector.GetElementAt(1), text_type, out var vy);

                Action<UIField>? onTextChange = null;

                /*
                if (vector.ElementCount == 2)
                {
                    if (value is Vector2)
                        onTextChange = _ => setValue.Invoke(new Vector2(vx.GetFloat(), vy.GetFloat()).Serialize());
                    else if (value is Vector2i)
                        onTextChange = _ => setValue.Invoke(new Vector2i(vx.GetInt(), vy.GetInt()).Serialize());
                    else if (value is Vector2u)
                        onTextChange = _ => setValue.Invoke(new Vector2u(vx.GetUInt(), vy.GetUInt()).Serialize());
                }
                else if (vector.ElementCount == 3)
                {
                    col += CreateField("Z", vector.GetElementAt(2), text_type, out var vz);

                    if (value is Vector3)
                        onTextChange = _ => setValue.Invoke(new Vector3(vx.GetFloat(), vy.GetFloat(), vz.GetFloat()).Serialize());
                    else if (value is Vector3i)
                        onTextChange = _ => setValue.Invoke(new Vector3i(vx.GetInt(), vy.GetInt(), vz.GetInt()).Serialize());
                    else if (value is Vector3u)
                        onTextChange = _ => setValue.Invoke(new Vector3u(vx.GetUInt(), vy.GetUInt(), vz.GetUInt()).Serialize());

                    vz.SetOnTextChange(onTextChange);
                }
                else if (vector.ElementCount == 4)
                {
                    col += CreateField("Z", vector.GetElementAt(2), text_type, out var vz);
                    col += CreateField("W", vector.GetElementAt(3), text_type, out var vw);

                    if (value is Vector4)
                        onTextChange = _ => setValue.Invoke(new Vector4(vx.GetFloat(), vy.GetFloat(), vz.GetFloat(), vw.GetFloat()).Serialize());
                    else if (value is Vector4i)
                        onTextChange = _ => setValue.Invoke(new Vector4i(vx.GetInt(), vy.GetInt(), vz.GetInt(), vw.GetInt()).Serialize());
                    else if (value is Vector4u)
                        onTextChange = _ => setValue.Invoke(new Vector4u(vx.GetUInt(), vy.GetUInt(), vz.GetUInt(), vw.GetUInt()).Serialize());

                    vz.SetOnTextChange(onTextChange);
                    vw.SetOnTextChange(onTextChange);
                }
                */

                /*
                vx.SetOnTextChange(onTextChange);
                vy.SetOnTextChange(onTextChange);
            }
        }

        */
            
        return col;
    }

    public void SetValue(string? path, string className, string value)
    {
        JsonHelper json = new();

        if (path != null) 
            json.Serialize("Path", path);

        json.Serialize("Class", className);
        json.Serialize("Name", Name);
        //json.Serialize("Type", Type);
        json.Serialize("Value", value);
        GameWindow.Send(new CommandBuilder(CommandType.SetField, 0).Append(json.ToString()));
    }



    UIElementBase NameSection(string name, UIElementBase? sub = null)
    {
        return new UICol(h_[20], w_full)[
            new UIText(name.Length > 15 ? $"{name[..12]}..." : name, gray_[70], left_[5], mc_[name.Length.Min(15)], middle_left, fs_[0.9f]),
            sub
        ];
    }

    UIElementBase BaseValue(string name, UIElementBase? sub = null)
    {
        return NameSection(name, 
            new UICol(w_full_minus_[115], grow_children, middle_right, right_[5])[
                sub
            ]
        );
    }

    UIElementBase CreateField(string name, object value, IStyleData text_type, out UIField field) => 
    CreateField(name, value, text_type, null, out field);

    UIElementBase CreateField(string name, object value, IStyleData text_type, Action<UIField> onTextChange) => 
    CreateField(name, value, text_type, onTextChange, out _);

    UIElementBase CreateField(string name, object value, IStyleData text_type, Action<UIField>? onTextChange, out UIField field)
    {
        return BaseValue(name, 
            new UICol(middle_left, w_full, h_[20], blank_full_g_[10])[
                new UIField(value+"", middle_left, text_type, left_[5], mc_[20], fs_[0.9f]).OnTextChange(onTextChange).Out(out field)
            ]  
        );
    } 
}