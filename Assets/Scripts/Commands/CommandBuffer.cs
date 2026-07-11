using System.Collections.Generic;

namespace BZ.Commands
{
    /// <summary>
    /// An ordered batch of commands drained from the CommandBus for exactly one tick.
    /// A buffer is valid until the next Drain() call — the bus recycles the backing
    /// list so steady-state draining allocates nothing. Iterate with a plain indexed
    /// for-loop; never cache a buffer across ticks.
    /// </summary>
    public readonly struct CommandBuffer
    {
        private static readonly List<ICommand> s_emptyList = new List<ICommand>();

        private readonly List<ICommand> _commands;

        public CommandBuffer(List<ICommand> commands)
        {
            _commands = commands;
        }

        /// <summary>A buffer with no commands. default(CommandBuffer) behaves identically.</summary>
        public static CommandBuffer Empty => new CommandBuffer(s_emptyList);

        public int Count => _commands == null ? 0 : _commands.Count;

        public ICommand this[int index] => _commands[index];
    }
}
