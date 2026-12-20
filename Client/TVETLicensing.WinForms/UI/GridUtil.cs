namespace TVETLicensing.WinForms.UI;

/// <summary>Small helpers shared by every screen that has a grid.</summary>
public static class GridUtil
{
    /// <summary>Right-click should select the row under the cursor so the context menu acts on it.</summary>
    public static void SelectRowOnRightClick(DataGridView grid, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;

        grid.ClearSelection();
        var row = grid.Rows[e.RowIndex];
        row.Selected = true;
        grid.CurrentCell = row.Cells[e.ColumnIndex < 0 ? 0 : e.ColumnIndex];
    }

    /// <summary>The object bound to the current grid row, or null.</summary>
    public static T? Selected<T>(DataGridView grid) where T : class => grid.CurrentRow?.DataBoundItem as T;
}
