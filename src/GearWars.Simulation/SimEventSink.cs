using System.Collections.Generic;
using GearWars.Domain;

namespace GearWars.Simulation;

/// <summary>
/// A caller-owned collector for <see cref="SimEvent"/>s produced during a step.
/// The host allocates one and reuses it across ticks (calling <see cref="Clear"/>
/// each tick), so the step itself performs no per-tick heap allocation.
/// Events are appended in deterministic order.
/// </summary>
public sealed class SimEventSink
{
    private readonly List<SimEvent> _events;

    /// <summary>Creates a sink with an optional initial capacity.</summary>
    public SimEventSink(int capacity = 32)
    {
        _events = new List<SimEvent>(capacity);
    }

    /// <summary>The events emitted so far, in order.</summary>
    public IReadOnlyList<SimEvent> Events => _events;

    /// <summary>Number of events currently buffered.</summary>
    public int Count => _events.Count;

    /// <summary>Appends an event. Called by the simulation in deterministic order.</summary>
    public void Add(in SimEvent e) => _events.Add(e);

    /// <summary>Resets the buffer for reuse on the next tick (keeps capacity).</summary>
    public void Clear() => _events.Clear();
}
