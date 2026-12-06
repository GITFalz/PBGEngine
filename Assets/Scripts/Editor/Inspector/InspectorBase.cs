using PBG.UI;

namespace PBG.Editor;

public class InspectorBase : IInspectorParent, IDisposable
{
    public List<InspectorComponent> Components = [];

    public void GenerateUI(UICol mainCollection)
    {
        /*
        var node = new UICol(w_full, h_[45])[
            new UIImg(left_[8], top_[7], w_[30], h_[30], bg_white, icon_[50]),
            new UIText(EditorMenu.CurrentNodePath.Split('/')[^1], fs_[1.2f], left_[50], top_[10]),
            new UIText($"Node - {Components.Count} components", fs_[0.9f], gray_[70], left_[50], top_[25])
        ];
        */

        foreach (var c in Components)
            mainCollection += c.GenerateUI(mainCollection);
    }

    public InspectorComponent New(string name, string path, int id)
    {
        var c = new InspectorComponent(0, this, name, path, id);
        Components.Add(c);
        return c;
    }

    public void Dispose()
    {
        foreach (var c in Components)
            c.Dispose();
        Components.Clear();
    }
}
