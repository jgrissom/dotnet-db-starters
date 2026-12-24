// ═══════════════════════════════════════════════════════════════════
//  KDXR 88.1 "The Owl" — who has called the desk tonight.
//
//  WEEK 5, FINISHED. Nothing in here needs touching. Check 1 goes red
//  if it changes.
// ═══════════════════════════════════════════════════════════════════

public class Switchboard
{
    private readonly List<Caller> _callers = new List<Caller>();

    public void Add(Caller caller)
    {
        _callers.Add(caller);
    }

    public int Count => _callers.Count;

    public List<Caller> All()
    {
        return new List<Caller>(_callers);
    }

    // Walk the board; hand back the caller, or nothing.
    // The `return null` goes AFTER the loop — inside it, the method gives
    // up on the first caller whose name doesn't match.
    public Caller? Find(string name)
    {
        foreach (Caller caller in _callers)
        {
            if (caller.Name == name)
            {
                return caller;
            }
        }

        return null;
    }

    // One door for "a call came in".
    //
    // Both roads end in the same place: the call is counted whether they
    // were already on the board or not, so Calls() sits after the `if`
    // rather than in one branch of it.
    public Caller Take(string name)
    {
        Caller? caller = Find(name);

        if (caller == null)
        {
            caller = new Caller(name);
            Add(caller);
        }

        caller.Calls();
        return caller;
    }
}
