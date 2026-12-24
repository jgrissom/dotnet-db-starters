// ═══════════════════════════════════════════════════════════════════
//  KDXR 88.1 "The Owl" — one call, written in the desk's log.
//
//  The instructor's file this week. NOT one of your tasks.
//
//  It gets finished during the demo, and Task 2 gives you the command
//  that copies the finished one over this one.
// ═══════════════════════════════════════════════════════════════════

public class PhoneCall
{
    // When the phone rang.
    public string Time { get; }

    // Who it was.
    public string Who { get; }

    public PhoneCall(string time, string who)
    {
        Time = time;
        Who = who;
    }
}
