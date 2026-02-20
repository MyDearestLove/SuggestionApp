using Microsoft.Extensions.Caching.Memory;

namespace SuggestionAppLibrary.DataAccess;

public class MongoStatusData : IStatusData
{
   private readonly IMongoCollection<StatusModel> _statuses;
   private readonly IMemoryCache cache;
   private const string CacheName = "StatusData";

   public MongoStatusData(IDBConnection db, IMemoryCache cache)
   {
      this.cache = cache;
      _statuses = db.StatusCollection;

   }

   public async Task<List<StatusModel>> GetAllStatuses()
   {
      var output = this.cache.Get<List<StatusModel>>(CacheName);
      if (output is null)
      {
         var results = await _statuses.FindAsync(_ => true);
         output = results.ToList();

         this.cache.Set(CacheName, output, TimeSpan.FromDays(value: 1));
      }

      return output;
   }

   public Task CreateStatus(StatusModel status)
   {
      return _statuses.InsertOneAsync(status);
   }
}
