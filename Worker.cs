using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Genetec.Sdk;
using Genetec.Sdk.Entities;
using Genetec.Sdk.Queries;
using Genetec.Dap.CodeSamples;

namespace GenetecEventListener;

public class Worker : SampleBase
{
  private readonly ILogger<Worker> _logger;
  private readonly GenetecConfiguration _config;

  public Worker(ILogger<Worker> logger, IOptions<GenetecConfiguration> options) : base(logger, options)
  {
    _logger = logger;
    _config = options.Value;
  }

  protected override async Task RunAsync(Engine engine, CancellationToken token)
  {
    _logger.LogInformation("Starting Genetec event listener");

    await LoadCache(engine, token);

    SubscribeEvents(engine);

    _logger.LogInformation("Listener ready");

    await Task.Delay(Timeout.Infinite, token);
  }

  private async Task LoadCache(Engine engine, CancellationToken token)
  {
    _logger.LogInformation("Loading entity cache...");

    var query = engine.ReportManager.CreateReportQuery(ReportType.EntityConfiguration) as EntityConfigurationQuery;

    query.EntityTypes.Add(EntityType.Cardholder);
    query.EntityTypes.Add(EntityType.Credential);
    query.EntityTypes.Add(EntityType.Door);
    query.EntityTypes.Add(EntityType.AccessRule);
    query.EntityTypes.Add(EntityType.CardholderGroup);
    query.EntityTypes.Add(EntityType.Schedule);

    query.DownloadAllRelatedData = true;
    query.PageSize = 1000;
    query.Page = 1;

    // // Partition filter
    // if (_config.Partitions != null && _config.Partitions.Any())
    // {
    //   var partitions = engine.GetEntities(EntityType.Partition).Cast<Partition>();

    //   foreach (var partitionNameOrGuid in _config.Partitions)
    //   {
    //     if (Guid.TryParse(partitionNameOrGuid, out var guid))
    //     {
    //       query.PartitionGuids.Add(guid);
    //     }
    //     else
    //     {
    //       var partition = partitions
    //         .FirstOrDefault(p => p.Name.Equals(partitionNameOrGuid, StringComparison.OrdinalIgnoreCase));

    //       if (partition != null)
    //         query.PartitionGuids.Add(partition.Guid);
    //     }
    //   }

    //   _logger.LogInformation("Partition filter enabled ({count})", query.PartitionGuids.Count);
    // }
    // else
    // {
    //   _logger.LogInformation("No partition filter configured — loading full system");
    // }

    int totalLoaded = 0;
    QueryCompletedEventArgs args;

    do
    {
      token.ThrowIfCancellationRequested();

      args = await Task.Factory.FromAsync(query.BeginQuery, query.EndQuery, null);

      totalLoaded += args.Data.Rows.Count;

      _logger.LogInformation("Cache page {page} loaded {count} entities", query.Page, args.Data.Rows.Count);

      query.Page++;

    } while (args.Data.Rows.Count >= query.PageSize);

    _logger.LogInformation("Cache loading complete ({total})", totalLoaded);
  }

  private void SubscribeEvents(Engine engine)
  {
    engine.EntitiesAdded += OnEntitiesAdded;
    engine.EntitiesRemoved += OnEntitiesRemoved;
    engine.EntitiesInvalidated += OnEntitiesInvalidated;

    _logger.LogInformation("Event subscriptions registered");
  }

  private void OnEntitiesAdded(object sender, EntitiesAddedEventArgs e)
  {
    var engine = (Engine)sender;

    var guids = e.Entities.Select(x => x.EntityGuid).ToList();

    PrefetchEntities(engine, guids);

    foreach (var entity in e.Entities)
    {
      engine.GetEntity(entity.EntityGuid);

      switch (entity.EntityType)
      {
        case EntityType.Cardholder:
			    var cardholder = engine.GetEntity<Cardholder>(entity.EntityGuid);
          _logger.LogInformation("Cardholder CREATED | {name} | {guid}", cardholder.Name, entity.EntityGuid);
          break;

        case EntityType.Credential:
			    var credential = engine.GetEntity<Credential>(entity.EntityGuid);
          _logger.LogInformation("Credential CREATED | {name} | {guid}", credential.Name, entity.EntityGuid);
          break;

        case EntityType.Door:
			    var door = engine.GetEntity<Door>(entity.EntityGuid);
          _logger.LogInformation("Door CREATED | {name} | {guid}", door.Name, entity.EntityGuid);
          break;

        case EntityType.CardholderGroup:
			    var cardholderGroup = engine.GetEntity<CardholderGroup>(entity.EntityGuid);
          _logger.LogInformation("CardholderGroup CREATED | {name} | {guid}", cardholderGroup.Name, entity.EntityGuid);
          break;

        case EntityType.Schedule:
			    var schedule = engine.GetEntity<Schedule>(entity.EntityGuid);
          _logger.LogInformation("Schedule CREATED | {name} | {guid}", schedule.Name, entity.EntityGuid);
          break;

        case EntityType.AccessRule:
			    var accessRule = engine.GetEntity<AccessRule>(entity.EntityGuid);
          _logger.LogInformation("AccessRule CREATED | {name} | {guid}", accessRule.Name, entity.EntityGuid);
          break;
      }
    }
  }

  private void OnEntitiesRemoved(object sender, EntitiesRemovedEventArgs e)
  {
    foreach (var entity in e.Entities)
    {
      switch (entity.EntityType)
      {
        case EntityType.Cardholder:
          _logger.LogInformation("Cardholder DELETED | {guid}", entity.EntityGuid);
          break;

        case EntityType.Credential:
          _logger.LogInformation("Credential DELETED | {guid}", entity.EntityGuid);
          break;

        case EntityType.Door:
          _logger.LogInformation("Door DELETED | {guid}", entity.EntityGuid);
          break;

        case EntityType.CardholderGroup:
          _logger.LogInformation("CardholderGroup DELETED | {guid}", entity.EntityGuid);
          break;

        case EntityType.Schedule:
          _logger.LogInformation("Schedule DELETED | {guid}", entity.EntityGuid);
          break;

        case EntityType.AccessRule:
          _logger.LogInformation("AccessRule DELETED | {guid}", entity.EntityGuid);
          break;
      }
    }
  }

  private void OnEntitiesInvalidated(object sender, EntitiesInvalidatedEventArgs e)
  {
    var engine = (Engine)sender;

    foreach (var update in e.Entities)
    {
      switch (update.EntityType)
      {
        case EntityType.Cardholder:
			    var cardholder = engine.GetEntity<Cardholder>(update.EntityGuid);
          _logger.LogInformation("Cardholder UPDATED | {name}", cardholder.Name);
          break;

        case EntityType.Credential:
			    var credential = engine.GetEntity<Credential>(update.EntityGuid);
          _logger.LogInformation("Credential UPDATED | {name}", credential.Name);
          break;

        case EntityType.Door:
			    var door = engine.GetEntity<Door>(update.EntityGuid);
          _logger.LogInformation("Door UPDATED | {name}", door.Name);
          break;

        case EntityType.CardholderGroup:
			    var cardholderGroup = engine.GetEntity<CardholderGroup>(update.EntityGuid);
          _logger.LogInformation("CardholderGroup UPDATED | {name}", cardholderGroup.Name);
          break;

        case EntityType.Schedule:
			    var schedule = engine.GetEntity<Schedule>(update.EntityGuid);
          _logger.LogInformation("Schedule UPDATED | {name}", schedule.Name);
          break;

        case EntityType.AccessRule:
			    var accessRule = engine.GetEntity<AccessRule>(update.EntityGuid);
          _logger.LogInformation("AccessRule UPDATED | {name}", accessRule.Name);
          break;
      }
    }
  }

  private void PrefetchEntities(Engine engine, List<Guid> guids)
  {
    var query = engine.ReportManager.CreateReportQuery(
      ReportType.EntityConfiguration) as EntityConfigurationQuery;

    // query.EntityGuids.AddRange(guids);
    foreach (var guid in guids)
    {
      query.EntityGuids.Add(guid);
    }

    query.DownloadAllRelatedData = true;
    query.StrictResults = true;

    var result = query.Query();

    if (!result.Success)
      _logger.LogWarning("Prefetch query failed");
  }
}
