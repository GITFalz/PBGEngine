using PBG.UI;

namespace PBG.Editor;

public class InspectorComponent(int indent, InspectorBase parent, string name, string path, int id) : AInspectorMember(indent, parent, name)
{   
    public string Path = path;
    public int ID = id;

    public override UICol GenerateUI(UICol mainCollection)
    {
        var icon = new UIButton(gray_[70], left_[5], icon_[7], middle_left, h_[20], w_[20]);
        Collection = new UIVCol(grow_children, w_full, spacing_[2], invisible);
        var subCol = new UIVCol(grow_children, w_full, spacing_[2], ignore_invisible)[
            new UICol(h_[30], w_full, blank_full_g_[EditorMenu.HeaderGray]).OnClick(c =>
            {
                bool visible = !Collection.Visible;
                Collection.SetVisible(!Collection.Visible);
                icon.UpdateIconIndex(visible ? 5 : 7);

                mainCollection.ApplyChanges(UIChange.Scale);
                c.AbortInteractions();
            })[
                icon,
                new UIText(Name.Split(".")[^1], fs_[1.2f], bg_white, left_[30], middle_left)
                
            ],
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

    public override InspectorComponent GetParentComponent() => this;
    public override JsonHelper SerializePath(Action<JsonHelper> action)
    {
        JsonHelper json = new();

        json.Serialize("path", Path);
        json.Serialize("id", ID);
        json.SerializeObject("in", action);

        return json;
    }
}
