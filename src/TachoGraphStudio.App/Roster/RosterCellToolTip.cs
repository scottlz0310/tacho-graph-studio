namespace TachoGraphStudio.App.Roster;

// 名簿テーブルのセル用 ToolTip 整形(#198)。
// 空セルで空の ToolTip ポップアップが出ないよう、空白のみの値は null を返す
public static class RosterCellToolTip
{
    public static string? Format(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}
