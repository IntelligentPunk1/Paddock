using Paddock.Core.Models;
using Paddock.Core.Services;

namespace Paddock.Core.Tests;

public sealed class ShortcutGridTests
{
    private static PaddockModel Group() => new()
    {
        Icons = new[] { "a", "b", "c", "d", "e" }.Select(x => new IconEntry { DesktopPath = x }).ToList()
    };

    private static Dictionary<string, Cell> Layout(PaddockModel group, int columns = 3)
        => ShortcutGrid.Project(group, PaddockManager.GetSortedIcons(group), columns)
            .ToDictionary(pair => pair.Key.DesktopPath, pair => pair.Value);

    [Fact]
    public void OldLayoutsFlowUntilFirstMoveAndGapsPersist()
    {
        var group = Group();
        Assert.Equal(new Cell(1, 1), Layout(group)["e"]);
        Assert.Equal(new Cell(0, 4), Layout(group, 5)["e"]);
        Assert.True(ShortcutGrid.Move(group, ["A"], "a", new Cell(3, 2), 3));
        var saved = SettingsService.FromJson<PaddockModel>(SettingsService.ToJson(group))!;
        var cells = Layout(saved);
        Assert.Equal(new Cell(3, 2), cells["a"]);
        Assert.Equal(new Cell(0, 1), cells["b"]);
        Assert.DoesNotContain(new Cell(0, 0), cells.Values);
        Assert.Equal(5, Layout(saved, 1).Values.Distinct().Count());
        Assert.Equal(cells, Layout(saved, 7));
    }

    [Fact]
    public void OccupiedCellSwapsWithoutPackingNeighbors()
    {
        var group = Group();
        var before = Layout(group);
        Assert.True(ShortcutGrid.Move(group, ["b"], "b", before["e"], 3));
        var after = Layout(group);
        Assert.Equal(before["e"], after["b"]);
        Assert.Equal(before["b"], after["e"]);
        Assert.Equal(before["c"], after["c"]);
    }

    [Fact]
    public void DragSelectionBySecondItemAndHandlePartialOverlap()
    {
        var group = Group();
        Assert.True(ShortcutGrid.Move(group, ["a", "b"], "b", new Cell(0, 2), 3));
        var cells = Layout(group);
        Assert.Equal(new Cell(0, 0), cells["c"]);
        Assert.Equal(new Cell(0, 1), cells["a"]);
        Assert.Equal(new Cell(0, 2), cells["b"]);
        Assert.True(ShortcutGrid.Move(group, ["a","b","c","d","e"], "b", new Cell(2, 2), 3));
        Assert.All(Layout(group).Values, c => Assert.True(c.Row >= 2));
    }

    [Fact]
    public void BadTargetsAndStaleSelectionsDoNothing()
    {
        var group = Group();
        Assert.False(ShortcutGrid.Move(group, ["a"], "a", new Cell(-1, 0), 3));
        Assert.False(ShortcutGrid.Move(group, ["a"], "a", new Cell(0, 3), 3));
        Assert.False(ShortcutGrid.Move(group, ["a","unknown"], "a", new Cell(0, 2), 3));
        Assert.False(ShortcutGrid.Move(group, ["a"], "a", new Cell(0, 0), 3));
        Assert.Null(group.ManualColumns);
    }

    [Fact]
    public void SortingThenReturningToManualKeepsGridAndNewIconsFillHoles()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(root.FullName, "settings.json");
            var manager = new PaddockManager(new SettingsService(path));
            var group = manager.CreatePaddock("Test", 0, 0, 300, 350);
            group.Icons = Group().Icons;
            Assert.True(ShortcutGrid.Move(group, ["a"], "a", new Cell(3, 0), 3));
            manager.SortPaddockIcons(group.Id, SortField.Name, false);
            Assert.Equal(new Cell(0, 0), Layout(group)["e"]);
            manager.AddIconToPaddock(group.Id, "f");
            manager.RemoveIconFromPaddock(group.Id, "c");
            manager.SortPaddockIcons(group.Id, SortField.Manual, true);
            var saved = new SettingsService(path).GetActiveCorral().Paddocks.Single();
            Assert.Equal(new Cell(3, 0), Layout(saved)["a"]);
            Assert.Equal(new Cell(0, 0), Layout(saved)["f"]);
            Assert.Equal(new Cell(1, 0), Layout(saved)["d"]);
        }
        finally { root.Delete(true); }
    }

    [Fact]
    public void SortedDragUsesVisibleCellsAndSwitchesToManual()
    {
        var group = Group();
        group.SortBy = SortField.Name;
        group.SortAscending = false;
        Assert.True(ShortcutGrid.Move(group, ["a"], "a", new Cell(3, 1), 3));
        Assert.Equal(SortField.Manual, group.SortBy);
        Assert.Equal(new Cell(0, 0), Layout(group)["e"]);
        Assert.Equal(new Cell(3, 1), Layout(group)["a"]);
    }
}
