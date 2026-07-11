using System.Collections.Generic;

namespace BZ.Commands
{
    /// <summary>
    /// FIFO queue for commands headed into the sim — the single entrance for player
    /// input, AI orders, and (at Phase 12) the network. The driver drains it exactly
    /// once per tick: <c>world.Step(bus.Drain())</c>. Double-buffered: Drain swaps
    /// the pending list with the previously drained one, so steady-state draining
    /// allocates nothing.
    /// </summary>
    public sealed class CommandBus
    {
        private List<ICommand> _pending = new List<ICommand>(capacity: 16);
        private List<ICommand> _drained = new List<ICommand>(capacity: 16);

        public void Enqueue(ICommand command)
        {
            _pending.Add(command);
        }

        /// <summary>
        /// Return everything enqueued since the last drain, in FIFO order, and leave
        /// the bus empty. The returned buffer is valid until the NEXT Drain call —
        /// its backing list is recycled; never cache a buffer across ticks.
        /// </summary>
        public CommandBuffer Drain()
        {
            List<ICommand> toApply = _pending;
            _drained.Clear();
            _pending = _drained;
            _drained = toApply;
            return new CommandBuffer(toApply);
        }
    }
}
