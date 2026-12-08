



public class Podcast : MediaItem
{
    public string Host { get; }


    public Podcast(string Title,TimeSpan Duration,string host) : base(Title,Duration)
    {
        Host = host;
    }

    public override string GetDescription()
   { 
       return $"{Title} — {Host}";
   }


}