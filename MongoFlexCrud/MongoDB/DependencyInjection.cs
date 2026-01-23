using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using MongoFlexCrud.Repositories;
using MongoFlexCrud.Settings;

namespace MongoFlexCrud.MongoDB
{
    public static class DependencyInjection
    {
        // Extension methods for setting up MongoDB services would go here

        public static IServiceCollection AddMongo(this IServiceCollection services)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));
            BsonSerializer.RegisterSerializer(new DateTimeOffsetSerializer(BsonType.String));

            services.AddSingleton(serviceProvider =>
            {
                var configuration = serviceProvider.GetService<IConfiguration>();
                var serviceSettings = configuration.GetSection(nameof(ServiceSettings)).Get<ServiceSettings>();
                var mongoDbSettings = configuration.GetSection(nameof(MongoDbSettings)).Get<MongoDbSettings>();

                var mongoClient = new MongoClient(mongoDbSettings.ConnectionString);
                return mongoClient.GetDatabase(serviceSettings.ServiceName);

                ////or use this code for retry logic and comment out lines 27 and 28
                //var mongoClientSettings = MongoClientSettings.FromConnectionString(
                //    mongoDbSettings.ConnectionString);

                //// 🔁 Enable retries
                //mongoClientSettings.RetryWrites = true;
                //mongoClientSettings.RetryReads = true;

                //// Optional but recommended
                //mongoClientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(10);
                //mongoClientSettings.ConnectTimeout = TimeSpan.FromSeconds(10);
                //mongoClientSettings.SocketTimeout = TimeSpan.FromSeconds(30);

                //var mongoClient = new MongoClient(mongoClientSettings);

                //return mongoClient.GetDatabase(serviceSettings.ServiceName);
            });

            return services;
        }

        public static IServiceCollection AddMongoRepository<T>(this IServiceCollection services, string collectionName)
            where T : IEntity
        {
            services.AddSingleton<IRepository<T>>(serviceProvider =>
            {
                var database = serviceProvider.GetService<IMongoDatabase>();
                return new MongoRepository<T>(database, collectionName);
            });

            return services;
        }
    }
}
