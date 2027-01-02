using Paddock.Core.Models;

namespace Paddock.Core.Services;

public readonly record struct Cell(int Row, int Col)
{
    public static Cell At(int index, int columns) => new(index / columns, index % columns);
    public GridPosition Position() => new() { Row = Row, Col = Col };
}

/// <summary>Keep logical cells independent of zoom, window size and temporary sort modes.</summary>
public static class ShortcutGrid
{
    private const int MaxRow = 100_000;

    // Project without rewriting the saved layout. Reserve visible cells first, then fit overflow.
    public static Dictionary<IconEntry, Cell> Project(PaddockModel group, IReadOnlyList<IconEntry> order, int columns)
    {
        columns = Math.Max(1, columns);
        var result = new Dictionary<IconEntry, Cell>();
        var used = new HashSet<Cell>();
        if (group.SortBy == SortField.Manual && group.ManualColumns > 0)
        {
            foreach (var icon in order)
            {
                if (icon.GridPosition is not { Row: >= 0 and <= MaxRow, Col: >= 0 } pos || pos.Col >= columns)
                    continue;
                var cell = new Cell(pos.Row, pos.Col);
                if (used.Add(cell)) result[icon] = cell;
            }
        }

        var next = 0;
        foreach (var icon in order)
        {
            if (result.ContainsKey(icon)) continue;
            while (!used.Add(Cell.At(next, columns))) next++;
            result[icon] = Cell.At(next++, columns);
        }
        return result;
    }

    internal static GridPosition FirstFree(PaddockModel group, int columns)
    {
        var used = group.Icons.Where(i => i.GridPosition != null)
            .Select(i => new Cell(i.GridPosition.Row, i.GridPosition.Col)).ToHashSet();
        var next = 0;
        while (used.Contains(Cell.At(next, columns))) next++;
        return Cell.At(next, columns).Position();
    }

    // Move a selection by its grabbed cell. Occupants of the destinations swap into vacated cells.
    public static bool Move(PaddockModel group, IReadOnlyList<string> paths, string grabbed, Cell target, int columns)
    {
        if (columns < 1 || target.Col < 0 || target.Col >= columns || target.Row is < 0 or > MaxRow)
            return false;

        var order = PaddockManager.GetSortedIcons(group);
        var selected = paths.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var moving = order.Where(i => selected.Contains(i.DesktopPath)).ToList();
        var anchor = moving.Find(i => StringComparer.OrdinalIgnoreCase.Equals(i.DesktopPath, grabbed));
        if (anchor == null || moving.Count != selected.Count) return false;

        var cells = Project(group, order, columns);
        var start = cells[anchor];
        if (start == target) return false;

        var left = moving.Min(i => cells[i].Col);
        var right = moving.Max(i => cells[i].Col);
        var top = moving.Min(i => cells[i].Row);
        var dx = Math.Clamp(target.Col - start.Col, -left, columns - 1 - right);
        var dy = Math.Max(target.Row - start.Row, -top);
        if (dx == 0 && dy == 0) return false;
        var old = moving.Select(i => cells[i]).ToList();
        var destinations = old.Select(c => new Cell(c.Row + dy, c.Col + dx)).ToHashSet();
        if (destinations.Any(c => c.Row > MaxRow)) return false;
        var vacant = new Queue<Cell>(old.Where(c => !destinations.Contains(c)));
        foreach (var icon in order)
        {
            var c = cells[icon];
            if (selected.Contains(icon.DesktopPath))
                cells[icon] = new Cell(c.Row + dy, c.Col + dx);
            else if (destinations.Contains(c))
                cells[icon] = vacant.Dequeue();
        }

        foreach (var icon in order) icon.GridPosition = cells[icon].Position();
        group.ManualColumns = columns;
        group.SortBy = SortField.Manual;
        group.Icons = order.OrderBy(i => cells[i].Row).ThenBy(i => cells[i].Col).ToList();
        return true;
    }
}
