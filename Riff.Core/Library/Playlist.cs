using System.Collections.Generic;
using System.Collections;

public class Playlist : IEnumerable<MediaItem>,ICloneable
{
    private readonly LinkedList<MediaItem> _items = new();

    public string Name { get; set; }

    public int Count => _items.Count;

    public Playlist(string name)
    {
        Name = name;
    }

    public void Add(MediaItem item)
    {
        _items.AddLast(item);
    }

    public bool Remove(MediaItem item)
    {
        return _items.Remove(item);
    }


    public IEnumerator<MediaItem> GetEnumerator()
    {
        return _items.GetEnumerator();
    }
    
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    public object Clone()
    {
        Playlist copy = new Playlist(Name);
    
        foreach (var item in _items)
        {
            copy.Add(item);
        }
    
        return copy;
    }
    
}