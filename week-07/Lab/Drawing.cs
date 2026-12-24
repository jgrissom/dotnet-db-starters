// ═══════════════════════════════════════════════════════════════════
//  KDXR 88.1 "The Owl" — tonight's ticket drawing.
//
//  YOUR INSTRUCTOR'S FILE, not a task. The station is giving away two
//  concert tickets. Callers go in the drawing, and at the end of the
//  shift the DJ picks a number.
//
//  It starts the night with two bugs. Your instructor finds them in
//  class, and writes a test for each one before fixing it. You copy the
//  finished file in.
//
//  It is here for this week only.
// ═══════════════════════════════════════════════════════════════════

public class Drawing
{
    private readonly List<Caller> _entries = new List<Caller>();

    public int Count => _entries.Count;

    // A copy, so nobody outside this class can empty the drawing.
    public List<Caller> All()
    {
        return new List<Caller>(_entries);
    }

    // Put a caller in the drawing. True means they went in.
    public bool Enter(Caller caller)
    {
        _entries.Add(caller);
        return true;
    }

    // The DJ picks a number, and this hands back the caller with that
    // number. Null means nobody has it.
    public Caller? Winner(int number)
    {
        if (number < 1 || number > _entries.Count)
        {
            return null;
        }

        return _entries[number];
    }
}
