using MongoDB.Bson;
using MongoDB.Driver;

namespace BAD_MA2A_Solution_grp10.Services
{
    public class LogEntryDto
    {
        public DateTime Timestamp { get; set; }
        public string Level { get; set; } = "";
        public string Message { get; set; } = "";
        public string? User { get; set; }
        public string? Method { get; set; }
        public string? Path { get; set; }
    }

    public class LogService
    {
        private readonly IMongoCollection<BsonDocument> _collection;

        public LogService(IConfiguration config)
        {
            var client = new MongoClient(config["LogDb:ConnectionString"]);
            var db = client.GetDatabase(config["LogDb:Database"]);
            _collection = db.GetCollection<BsonDocument>(config["LogDb:Collection"]);
        }

        public async Task<List<LogEntryDto>> SearchAsync(
            string? user,
            DateTime? from,
            DateTime? to,
            string? operation)
        {
            var filters = new List<FilterDefinition<BsonDocument>>();
            var builder = Builders<BsonDocument>.Filter;

            if (from.HasValue)
                filters.Add(builder.Gte("Timestamp", from.Value));

            if (to.HasValue)
                filters.Add(builder.Lte("Timestamp", to.Value));

            if (!string.IsNullOrWhiteSpace(operation))
                filters.Add(builder.Eq("Properties.Method", operation.ToUpper()));

            if (!string.IsNullOrWhiteSpace(user))
                filters.Add(builder.Eq("Properties.User", user));

            var filter = filters.Count > 0 ? builder.And(filters) : builder.Empty;

            var results = await _collection.Find(filter)
                                           .Sort("{ Timestamp: -1 }")
                                           .Limit(200)
                                           .ToListAsync();

            var list = new List<LogEntryDto>();

            foreach (var doc in results)
            {
                var dto = new LogEntryDto();

                if (doc.Contains("Timestamp"))
                    dto.Timestamp = doc["Timestamp"].ToUniversalTime();

                if (doc.Contains("Level"))
                    dto.Level = doc["Level"].AsString;

                if (doc.Contains("RenderedMessage"))
                    dto.Message = doc["RenderedMessage"].AsString;

                if (doc.Contains("Properties"))
                {
                    var props = doc["Properties"].AsBsonDocument;

                    if (props.Contains("User"))
                        dto.User = props["User"].ToString();

                    if (props.Contains("Method"))
                        dto.Method = props["Method"].ToString();

                    if (props.Contains("Path"))
                        dto.Path = props["Path"].ToString();
                }

                list.Add(dto);
            }

            return list;
        }
    }
}
