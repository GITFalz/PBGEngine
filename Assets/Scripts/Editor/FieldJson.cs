using PBG.UI;

namespace PBG.Editor;

public class FieldJson
{
    public string? Name { get; set; }
    public string? Value { get; set; }
    public string? Type { get; set; }
    public string? ComponentId { get; set; } = null;

    public string? IsArray { get; set; }
    public string? Count { get; set; }
    public string? ChildType { get; set; }
    
    public List<JsonValue>? Properties { get; set; } = null;
    public List<JsonValue>? Fields { get; set; } = null;
    public List<JsonMethod>? Methods { get; set; } = null;

    public UIVCol GenerateField()
    {
        var col = new UIVCol(grow_children, w_full, spacing_[2]);

        bool isArray = IsArray != null && IsArray.Equals("true", StringComparison.CurrentCultureIgnoreCase);
        int count = Count == null ? 0 : int.Parse(Count);

        Console.WriteLine(isArray + " " + count);

        if (isArray)
        {
            for (int i = 0; i < count; i++)
            {
                col += new UICol(h_[20], w_full)[
                    new UIText(""+i, gray_[70], left_[5], middle_left, fs_[0.9f]),
                    new UIText($"Expandable", fs_[0.9f], gray_[70], right_[5], middle_right)
                ];
            }
        }

        return col;
    }
}