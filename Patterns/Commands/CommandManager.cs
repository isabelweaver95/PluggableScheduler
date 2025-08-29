namespace PluggableScheduler.Patterns.Commands;

public sealed class CommandManager
{
    private readonly Stack<IUndoableCommand> _history = new();

    public void Run(IUndoableCommand cmd)
    {
        cmd.Execute();
        _history.Push(cmd);
    }

    public bool UndoLast()
    {
        if (_history.Count == 0) return false;
        _history.Pop().Undo();
        return true;
    }
}
