using WarGame.ConsoleApp;

namespace WarGame.Tests;

[TestClass]
public sealed class BoardTests
{
    // ---------- IsInside ----------

    [TestMethod]
    public void IsInside_CornerCells_ReturnsTrue()
    {
        Board board = new Board(10, 8);
        Assert.IsTrue(board.IsInside(0, 0));        // левый верхний угол
        Assert.IsTrue(board.IsInside(9, 7));        // правый нижний угол
        Assert.IsTrue(board.IsInside(9, 0));        // правый верхний
        Assert.IsTrue(board.IsInside(0, 7));        // левый нижний
    }

    [TestMethod]
    public void IsInside_OutsideCells_ReturnsFalse()
    {
        Board board = new Board(10, 8);
        Assert.IsFalse(board.IsInside(-1, 0));      // левее края
        Assert.IsFalse(board.IsInside(0, -1));      // выше края
        Assert.IsFalse(board.IsInside(10, 0));      // x == Width уже за полем
        Assert.IsFalse(board.IsInside(0, 8));       // y == Height уже за полем
        Assert.IsFalse(board.IsInside(100, 100));
    }

    // ---------- AddBarrier / IsBlocked ----------

    [TestMethod]
    public void AddBarrier_ThenIsBlocked_ReturnsTrue()
    {
        Board board = new Board(10, 8);
        Assert.IsFalse(board.IsBlocked(3, 4));      // до добавления клетка свободна
        board.AddBarrier(3, 4);
        Assert.IsTrue(board.IsBlocked(3, 4));       // после добавления заблокирована
    }

    [TestMethod]
    public void IsBlocked_EmptyBoard_ReturnsFalseForAnyCell()
    {
        Board board = new Board(10, 8);
        Assert.IsFalse(board.IsBlocked(0, 0));
        Assert.IsFalse(board.IsBlocked(5, 5));
        Assert.IsFalse(board.IsBlocked(9, 7));
    }

    [TestMethod]
    public void AddBarrier_TwoBarriers_DoNotAffectOtherCells()
    {
        Board board = new Board(10, 8);
        board.AddBarrier(1, 1);
        board.AddBarrier(2, 2);
        Assert.IsTrue(board.IsBlocked(1, 1));
        Assert.IsTrue(board.IsBlocked(2, 2));
        Assert.IsFalse(board.IsBlocked(1, 2));      // соседние клетки свободны
        Assert.IsFalse(board.IsBlocked(2, 1));
    }

    // ---------- GenerateBarriers ----------

    [TestMethod]
    public void GenerateBarriers_CreatesExactCount()
    {
        Board board = new Board(22, 15);
        board.GenerateBarriers(17);
        Assert.HasCount(17, board.barriers);
    }

    [TestMethod]
    public void GenerateBarriers_AllInsideFieldAndNotOnBorder()
    {
        Board board = new Board(22, 15);
        board.GenerateBarriers(50);
        foreach (WarGame.ConsoleApp.Barrier b in board.barriers)
        {
            // генератор берёт координаты от 1 до Width-2 / Height-2,
            // то есть преграды не должны появляться на самой границе
            Assert.IsTrue(b.X >= 1 && b.X < board.Width - 1, $"X={b.X} вне допустимого диапазона");
            Assert.IsTrue(b.Y >= 1 && b.Y < board.Height - 1, $"Y={b.Y} вне допустимого диапазона");
        }
    }

    [TestMethod]
    public void GenerateBarriers_NoDuplicates()
    {
        Board board = new Board(22, 15);
        board.GenerateBarriers(100);
        int unique = board.barriers.Select(b => (b.X, b.Y)).Distinct().Count();
        Assert.AreEqual(board.barriers.Count, unique, "Есть преграды-дубликаты на одной клетке");
    }

    [TestMethod]
    public void GenerateBarriers_NegativeCount_AddsNothing()
    {
        Board board = new Board(10, 8);
        board.GenerateBarriers(-5);
        Assert.IsEmpty(board.barriers);
    }

    [TestMethod]
    public void GenerateBarriers_CountBiggerThanField_AddsNothing()
    {
        Board board = new Board(10, 8);
        board.GenerateBarriers(81); // больше чем 10*8 = 80 клеток
        Assert.IsEmpty(board.barriers);
    }
}
