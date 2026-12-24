// ═══════════════════════════════════════════════════════════════════
//  KDXR 88.1 "The Owl" — what's in rotation tonight.
//
//  THE INSTRUCTOR'S FILE THIS WEEK — NOT A TASK. You don't write in
//  here. Your instructor finishes it on the projector, a piece at a
//  time, and each lab task starts by copying the newest version in over
//  this one.
//
//  The top three members are week 4's and ship finished. The four at
//  the bottom start out EMPTY, which is why a fresh copy of the desk
//  says "0 plays tonight" and can't find a cart by its name.
//
//  ⚠️ Worth a second look tonight, because it is only half the story.
//  All() copies the LIST. It does not copy the songs in it — and the
//  Switchboard you write tonight has exactly the same property.
// ═══════════════════════════════════════════════════════════════════

public class Rotation
{
    // The night's rotation. PRIVATE — nothing outside this class can touch
    // this list, which is why the members below are the only way in.
    private readonly List<Song> _songs = new List<Song>();

    // Week 4, finished.
    public void Add(Song song)
    {
        _songs.Add(song);
    }

    // Week 4, finished. Ask the list. A second count is a second thing that can be wrong.
    public int Count => _songs.Count;

    // Week 4, finished. A COPY. Return _songs itself and the `private` above stops
    // meaning anything — whoever asked could empty the rotation, and Count
    // would agree with them.
    public List<Song> All()
    {
        return new List<Song>(_songs);
    }

    // ── the instructor's, not a task ───────────────────────────────────────

    // How many carts have gone out tonight, all of them together.
    public int TotalPlays()
    {
        return 0;
    }

    // The cart with that title, or nothing.
    public Song? Find(string title)
    {
        return null;
    }

    // Play one cart by its title. Says whether there was one to play.
    public bool PlayByTitle(string title)
    {
        return false;
    }

    // The carts that have not gone out tonight.
    public List<Song> Unplayed()
    {
        return new List<Song>();
    }
}
