namespace NightmareRebalance;

internal enum PortalVisitPhase { None, EntryQueued, Entering, Visiting, ReturnQueued, Returning, Complete, Faulted }

// The return position is session-owned. Saving while away would lose that
// position on reload, so only a verified castle settlement releases this fence.
internal sealed class PortalVisitRules
{
    internal long Session { get; private set; }
    internal PortalVisitPhase Phase { get; private set; }
    internal bool BlocksSave => Phase is not (PortalVisitPhase.None or PortalVisitPhase.Complete);
    internal bool TransitionPending => Phase is PortalVisitPhase.EntryQueued or PortalVisitPhase.Entering or
        PortalVisitPhase.ReturnQueued or PortalVisitPhase.Returning or PortalVisitPhase.Faulted;
    internal int NativeRequests { get; private set; }
    internal bool QueueEntry(bool ownedContext)
    {
        if (!ownedContext || BlocksSave) return false;
        Session++;
        NativeRequests = 0;
        Phase = PortalVisitPhase.EntryQueued;
        return true;
    }
    internal bool QueueReturn(long session, bool ownedContext)
    {
        if (session != Session || Phase != PortalVisitPhase.Visiting || !ownedContext) return false;
        Phase = PortalVisitPhase.ReturnQueued;
        return true;
    }
    internal bool Launch(long session, bool sameOwner, bool idle, bool inputReleased)
    {
        if (session != Session || !sameOwner || !idle || !inputReleased) return false;
        if (Phase == PortalVisitPhase.EntryQueued) Phase = PortalVisitPhase.Entering;
        else if (Phase == PortalVisitPhase.ReturnQueued) Phase = PortalVisitPhase.Returning;
        else return false;
        NativeRequests++;
        return true;
    }
    internal bool Settle(long session, bool sameOwner, bool destination, bool sourceVerified, bool idle)
    {
        if (session != Session || !sameOwner || !destination || !sourceVerified || !idle) return false;
        if (Phase == PortalVisitPhase.Entering) Phase = PortalVisitPhase.Visiting;
        else if (Phase == PortalVisitPhase.Returning) Phase = PortalVisitPhase.Complete;
        else return false;
        return true;
    }
    internal bool CancelQueued(long session)
    {
        if (session != Session) return false;
        if (Phase == PortalVisitPhase.EntryQueued) Phase = PortalVisitPhase.None;
        else if (Phase == PortalVisitPhase.ReturnQueued) Phase = PortalVisitPhase.Visiting;
        else return false;
        return true;
    }
    internal void Fault(long session)
    {
        if (session == Session && BlocksSave) Phase = PortalVisitPhase.Faulted;
    }
    internal void ResetAfterNativeLoad() { Session++; Phase = PortalVisitPhase.None; NativeRequests = 0; }
}
