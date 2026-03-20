// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Net.Http;
// using System.Net.Http.Headers;
// using System.Text;
// using System.Threading;
// using System.Threading.Tasks;
// using Microsoft.Extensions.Configuration;

// // using Microsoft.Extensions.Hosting;
// using Microsoft.Extensions.Logging;
// using Microsoft.Extensions.Options;
// using Genetec.Dap.CodeSamples;
// using Genetec.Sdk;
// using Genetec.Sdk.Entities;
// using Genetec.Sdk.Queries;
// using Newtonsoft.Json;

// namespace GenetecEventListener;

// public class Worker : SampleBase
// {
//   private readonly ILogger<Worker> _logger;

//   public Worker(ILogger<Worker> logger, IOptions<GenetecConfiguration> options) : base(logger, options)
//   {
//     _logger = logger;
//   }

//   protected override async Task RunAsync(Engine engine, CancellationToken token)
//   {
//     // Load the specified entity types into the entity cache
//     await LoadEntities(engine, token, EntityType.Credential, EntityType.AccessPoint, EntityType.Schedule, EntityType.AccessRule, EntityType.Cardholder, EntityType.Credential);
    
//     List<Guid> doorGuids = engine.GetEntities(EntityType.Door).Select(door => door.Guid).ToList();
//     _logger.LogInformation("Doors found: {doorCount}", doorGuids.Count);
//     foreach (var door in doorGuids)
//     {
//       _logger.LogInformation("Door GUID found: {doorGuid}", door);
//     }

//     List<Guid> cardholderGuids = engine.GetEntities(EntityType.Cardholder).Select(cardholder => cardholder.Guid).ToList();
//     _logger.LogInformation("Cardholders found: {cardholderCount}", cardholderGuids.Count);
//     foreach (var ch in cardholderGuids)
//     {
//       _logger.LogInformation("Cardholder GUID found: {cardholderGuid}", ch);
//     }

//     var cardholders = engine.GetEntities(EntityType.Cardholder).ToList();
//     _logger.LogInformation("Cardholders found: {cardholdersList}", JsonConvert.SerializeObject(cardholders));

//     engine.EventReceived += OnEventReceived;

//     engine.EntitiesAdded += OnEntitiesAdded;
//     engine.EntitiesRemoved += OnEntitiesRemoved;
//     engine.EntitiesInvalidated += OnEntitiesInvalidated;

//     cardholder.Updated += OnCardholderUpdated;
//     // engine.EntityManager.EntityChanged += OnEntityChanged;

//     Thread.Sleep(Timeout.Infinite);    
//   }

//   private void OnEventReceived(object sender, EventReceivedEventArgs e)
//   {
//     _logger.LogInformation("----------------------------");
//     _logger.LogInformation("Event from entity: {entity}", e.EventType);
//     _logger.LogInformation("Event name: {name}", JsonConvert.SerializeObject(e.Event));
//     _logger.LogInformation("Event source Guid: {srcGUID}", e.SourceGuid);
//   }

//   private void OnEntitiesAdded(object sender, EntitiesAddedEventArgs e) // EntitiesRemovedEventArgs
//   {
//     foreach (var entity in e.Entities)
//     {
//       _logger.LogInformation("Entity created: {name} ({guid})", entity.EntityType, entity.EntityGuid);
//     }
//   }

//   private void OnEntitiesRemoved(object sender, EntitiesRemovedEventArgs e) // EntitiesRemovedEventArgs
//   {
//     foreach (var entity in e.Entities)
//     {
//       _logger.LogInformation("Entity removed: {name} ({guid})", entity.EntityType, entity.EntityGuid);
//     }
//   }

//   private void OnEntitiesInvalidated(object sender, EntitiesInvalidatedEventArgs e)
//   {
//     foreach (var entity in e.Entities)
//     {
//       _logger.LogInformation("Entity updated: {name} ({guid})", entity.EntityType, entity.EntityGuid);
//     }
//   }

//   private void OnCardholderUpdated(object sender, EntityUpdatedEventArgs e)
//   {
//     foreach (var property in e.UpdatedProperties)
//     {
//       _logger.LogInformation("Property changed: {prop}", property);
//     }
//   }

//   // private void OnEntityChanged(object sender, EntityChangedEventArgs e)
//   // {
//   //   if (e.Entity.EntityType != EntityType.Cardholder &&
//   //       e.Entity.EntityType != EntityType.Credential)
//   //       return;

//   //   switch (e.ChangeType)
//   //   {
//   //     case EntityChangeType.Added:
//   //       _logger.LogInformation("Entity created: {type} {name} ({guid})", e.Entity.EntityType, e.Entity.Name, e.Entity.Guid);
//   //       break;

//   //     case EntityChangeType.Deleted:
//   //       _logger.LogInformation("Entity deleted: {type} ({guid})", e.Entity.EntityType, e.Entity.Guid);
//   //       break;

//   //     case EntityChangeType.Modified:
//   //       _logger.LogInformation("Entity updated: {type} {name}",e.Entity.EntityType, e.Entity.Name);
//   //       break;
//   //   }
//   // } 
// }
