using System;

namespace DiGi.Node.UI.Interfaces
{
    /// <summary>
    /// The turn to run jobs: one Windows profile of a computer at a time.
    /// </summary>
    public interface INodeRunTurn : IDisposable
    {
        /// <summary>
        /// Gets whether this profile has the turn.
        /// </summary>
        bool IsHeld { get; }

        /// <summary>
        /// Gets whether another profile waits for the turn.
        /// </summary>
        bool IsRequested { get; }

        /// <summary>
        /// Gives the turn up.
        /// </summary>
        void Release();

        /// <summary>
        /// Takes the turn when nobody has it, and says to the holder that this profile waits when somebody has.
        /// </summary>
        /// <returns>true when this profile has the turn now.</returns>
        bool TryTake();
    }
}
