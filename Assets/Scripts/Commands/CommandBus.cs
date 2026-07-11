namespace BZ.Commands
{
    /// <summary>
    /// FIFO queue for commands headed into the sim. RED-stage stub: compiles so the
    /// failing tests can run; behavior lands next commit.
    /// </summary>
    public sealed class CommandBus
    {
        public void Enqueue(ICommand command)
        {
            // RED stub — swallows the command
        }

        public CommandBuffer Drain()
        {
            return CommandBuffer.Empty; // RED stub — always empty
        }
    }
}
