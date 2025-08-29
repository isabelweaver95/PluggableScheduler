namespace PluggableScheduler.Patterns.Commands;

public interface IUndoableCommand
{
    string Label { get; }
    void Execute();
    void Undo();
}
