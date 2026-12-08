

public class Song : MediaItem
{
   public string Artist { get; }

    public Song(string Title,TimeSpan Duration,string Artist) : base(Title,Duration)
    {
        this.Artist = Artist;
    }

   public override string GetDescription()
   { 
       return $"{Title} — {Artist}";
   }

    

}