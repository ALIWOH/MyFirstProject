
using System.Collections.Generic;




public interface IMediaCatalog
{
    void Add(MediaItem MediaItem);

    MediaItem? GetById(int id);

    IEnumerable<MediaItem> Search(string find);

    IEnumerable<MediaItem> GetAll();

}