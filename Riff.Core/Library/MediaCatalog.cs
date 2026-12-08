
using System;
using System.Collections.Generic;

public class MediaCatalog : IMediaCatalog
{
    private readonly List<MediaItem> _items = new();

    private readonly Dictionary<int, MediaItem> _byId = new();

    public void Add(MediaItem item)
    {
        _items.Add(item);
        _byId.Add(item.Id, item);
    }

    public MediaItem? GetById(int id)
    {
        _byId.TryGetValue(id, out var result);
        return result;
    }

    public IEnumerable<MediaItem> Search(string find)
    {
        foreach (var item in _items)
        {
            if (item.Title.Contains(find, StringComparison.OrdinalIgnoreCase))
            {
                yield return item;  
            }
        }
    }

    public IEnumerable<MediaItem> GetAll()
    {
        return _items;
    }
}
