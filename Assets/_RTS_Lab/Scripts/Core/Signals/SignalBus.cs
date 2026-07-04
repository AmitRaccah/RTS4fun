#nullable enable
using System;
using System.Collections.Generic;

namespace RTSLab.Core.Signals
{
    /// <summary>
    /// Minimal typed publish/subscribe hub. One signal type == one message struct.
    /// Mirrors the studio SignalBus API (Subscribe / TryUnsubscribe / Fire) so it can be
    /// swapped for the packaged version later without touching call sites.
    /// Not reentrancy-safe by design — keep handlers cheap and side-effect-light.
    /// </summary>
    public sealed class SignalBus
    {
        private readonly Dictionary<Type, Delegate> handlers = new();

        public void Subscribe<TSignal>(Action<TSignal> handler)
        {
            var type = typeof(TSignal);
            this.handlers[type] = this.handlers.TryGetValue(type, out var existing)
                ? Delegate.Combine(existing, handler)
                : handler;
        }

        public void Unsubscribe<TSignal>(Action<TSignal> handler)
        {
            if (!this.TryUnsubscribe(handler))
                throw new InvalidOperationException($"No subscriber to remove for signal {typeof(TSignal).Name}.");
        }

        public bool TryUnsubscribe<TSignal>(Action<TSignal> handler)
        {
            var type = typeof(TSignal);
            if (!this.handlers.TryGetValue(type, out var existing))
                return false;

            var remaining = Delegate.Remove(existing, handler);
            if (remaining is null)
                this.handlers.Remove(type);
            else
                this.handlers[type] = remaining;
            return true;
        }

        public void Fire<TSignal>(in TSignal signal)
        {
            if (this.handlers.TryGetValue(typeof(TSignal), out var existing) && existing is Action<TSignal> action)
                action(signal);
        }
    }
}
