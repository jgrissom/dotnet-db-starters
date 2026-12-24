// ═══════════════════════════════════════════════════════════════════
//  KDXR 88.1 "The Owl" — one look at the transmitter's power meter.
//
//  The instructor's file this week. NOT one of your tasks.
//
//  It gets finished during the demo, and Task 2 gives you the command
//  that copies the finished one over this one.
//
//  The transmitter is what puts the station on the air. A few times a
//  night, the DJ reads its meter and writes the number down.
// ═══════════════════════════════════════════════════════════════════

public class MeterReading
{
    // When the DJ looked.
    public string Time { get; }

    // How much power the transmitter was putting out.
    public int Watts { get; }

    public MeterReading(string time, int watts)
    {
        Time = time;
        Watts = watts;
    }
}
