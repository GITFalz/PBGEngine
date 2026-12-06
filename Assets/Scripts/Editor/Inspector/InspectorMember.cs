using PBG.Graphics;
using PBG.Pipes;
using PBG.UI;

namespace PBG.Editor;

[Flags]
public enum InspectorMemberType
{
    Field       = 1 << 0,
    Property    = 1 << 1,
    List        = 1 << 2,
    Element     = 1 << 3,
}

public class InspectorMember(int indent, AInspectorMember parent, InspectorMemberType type, string name, int Count = -1, int Index = -1, object? Value = null) : AInspectorMember(indent, parent, name)
{
    public static InspectorMember? ClickedMember = null;
    
    public AInspectorMember MemberParent = parent;
    public InspectorMemberType MemberType = type;
    public bool Open = false;

    public override UICol GenerateUI(UICol mainCollection)
    {
        Collection = new UIVCol(left_[5], grow_children, w_full_minus_[5], spacing_[2], blank_full, border_ui_[1, 0, 0, 0], border_color_g_[50]);
        var subCol = new UIVCol(grow_children, w_full, spacing_[2], ignore_invisible)[
            new UIVCol(left_[5], min_h_[20], spacing_[5], grow_children, w_full_minus_[10])[
                new UIText(Name + (Index != -1 ? $" {Index}" : ""), fs_[1f], bg_white, top_left, top_[5]),
                new If(Value != null, () => 
                    new UICol(w_full_minus_[10], blank_full_g_[10], h_[20])[
                        new UIField(Value+"", middle_left, left_[5], mc_[32])
                    ]
                )
            ].OnClick(Click),
            Collection
        ];

        foreach (var m in Members)
        {
            Collection += m.GenerateUI(mainCollection);
        }

        return subCol;
    }

    public override void GenerateChildUI(UICol mainCollection)
    {
        if (Collection == null)
            return;
        
        Collection.DeleteChildren();

        foreach (var m in Members)
        {
            Collection += m.GenerateUI(mainCollection);
        }
    }



    public override InspectorComponent GetParentComponent() => MemberParent.GetParentComponent();
    public override JsonHelper SerializePath(Action<JsonHelper> action)
    {
        return MemberParent.SerializePath(json =>
        {
            json.Serialize("name", Name);
            if (Index != -1)
                json.Serialize("index", Index);
            json.SerializeObject("in", action);
        }); 
    }
    
    public JsonHelper SerializePath()
    {
        return MemberParent.SerializePath(json =>
        {
            json.Serialize("name", Name);
            if (Index != -1)
                json.Serialize("index", Index);
        }); 
    }

    public void Click(UICol _)
    {
        if (Collection == null)
            return;

        Open = !Open;

        if (Open)
        {
            var json = SerializePath();
            //Console.WriteLine("Sending: " + json.ToString());

            ClickedMember = this;

            GameWindow.Send(new CommandBuilder(CommandType.ComponentFieldInfo, 0).Append(json.ToString()));
        }
        else
        {
            Collection.DeleteChildren();

            EditorMenu.Instance.ComponentsScroll.QueueUpdateTransformation();
            EditorMenu.Instance.ComponentsScroll.QueueUpdateScaling();
        }
    }
}