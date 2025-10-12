using MongoDB.Driver;
using Microsoft.Extensions.Logging;
using Emulator.Repository.Entities;

namespace Emulator.Repository.Configuration;

/// <summary>
/// MongoDB index configuration for performance optimization
/// </summary>
public static class MongoDbIndexConfiguration
{
    public static async Task ConfigureIndexesAsync(
        IMongoDatabase database,
        ILogger logger)
    {
        var emulationsCollection = database.GetCollection<Emulation>("emulations");

        logger.LogInformation("Creating MongoDB indexes for Emulator service...");

        // Index 1: EmulationId (unique)
        var emulationIdIndex = Builders<Emulation>.IndexKeys.Ascending(e => e.EmulationId);
        await emulationsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Emulation>(emulationIdIndex, new CreateIndexOptions { Unique = true })
        );

        // Index 2: Slug (unique)
        var slugIndex = Builders<Emulation>.IndexKeys.Ascending(e => e.Slug);
        await emulationsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Emulation>(slugIndex, new CreateIndexOptions { Unique = true })
        );

        // Index 3: CreatedBy + CreatedAt (for user's emulations)
        var createdByIndex = Builders<Emulation>.IndexKeys
            .Ascending(e => e.CreatedBy)
            .Descending(e => e.CreatedAt);
        await emulationsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Emulation>(createdByIndex)
        );

        // Index 4: Status + Visibility (for listing/filtering)
        var statusVisibilityIndex = Builders<Emulation>.IndexKeys
            .Ascending(e => e.Status)
            .Ascending(e => e.Visibility);
        await emulationsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Emulation>(statusVisibilityIndex)
        );

        // Index 5: Tags (multikey index for searching by tags)
        var tagsIndex = Builders<Emulation>.IndexKeys.Ascending("definition.metadata.tags");
        await emulationsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Emulation>(tagsIndex)
        );

        // Index 6: Text search on Name + Description
        var textIndex = Builders<Emulation>.IndexKeys
            .Text(e => e.Name)
            .Text(e => e.Description);
        await emulationsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Emulation>(textIndex)
        );

        // Index 7: IsDeleted (for soft delete filtering)
        var isDeletedIndex = Builders<Emulation>.IndexKeys.Ascending(e => e.IsDeleted);
        await emulationsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Emulation>(isDeletedIndex)
        );

        logger.LogInformation("MongoDB indexes created successfully for Emulator service");
    }
}
