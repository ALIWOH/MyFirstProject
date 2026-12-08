


public abstract class MediaItem
{
   private static int _nextId;

   public int Id { get; protected set; }

    public string Title { get; protected set;}

    public TimeSpan Duration { get; protected set;}

    public abstract string GetDescription();

    public MediaItem(string Title,TimeSpan Duration)
    {
      this.Title = Title;
      this.Duration = Duration;
      Id = ++_nextId;
    }

}

