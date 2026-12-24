// ═══════════════════════════════════════════════════════════════════
//  KDXR 88.1 "The Owl" — the log: what happened on the desk tonight.
//
//  The instructor's file this week. NOT one of your tasks.
//
//  It gets finished during the demo, and Tasks 2, 3 and 5 each give you
//  the command that copies the new one over this one. Press l at the
//  desk to see the log.
// ═══════════════════════════════════════════════════════════════════

public class DeskLog
{
    private readonly List<PhoneCall> _calls = new List<PhoneCall>();
    private readonly List<MeterReading> _readings = new List<MeterReading>();

    // The night so far, before your shift.
    public DeskLog()
    {
        _calls.Add(new PhoneCall("00:40", "Dorothy"));
        _calls.Add(new PhoneCall("01:25", "Teodoro"));
        _calls.Add(new PhoneCall("02:05", "Dorothy"));
        _calls.Add(new PhoneCall("02:50", "Bex"));
        _calls.Add(new PhoneCall("03:30", "Dorothy"));

        _readings.Add(new MeterReading("01:00", 4950));
        _readings.Add(new MeterReading("03:00", 4900));
    }

    // Somebody called during your shift.
    public void TookCall(string who)
    {
        _calls.Add(new PhoneCall("04:01", who));
    }

    // The DJ read the meter during your shift.
    public void TookReading(int watts)
    {
        _readings.Add(new MeterReading("04:01", watts));
    }

    // One line of text for each thing that happened. The desk prints them.
    public List<string> Lines()
    {
        List<string> lines = new List<string>();

        foreach (PhoneCall call in _calls)
        {
            lines.Add($"{call.Time}  CALL   {call.Who} called the desk");
        }

        foreach (MeterReading reading in _readings)
        {
            lines.Add($"{reading.Time}  METER  transmitter at {reading.Watts} watts");
        }

        return lines;
    }

    // The last number on the transmitter's meter.
    public int LastWatts()
    {
        return 0;
    }
}
