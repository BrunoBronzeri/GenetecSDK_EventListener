// Copyright 2025 Genetec Inc.
// Licensed under the Apache License, Version 2.0

namespace Genetec.Dap.CodeSamples;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Genetec.Sdk;
using Genetec.Sdk.Queries;
using GenetecEventListener;

public abstract class SampleBase
{
  private readonly ILogger<SampleBase> _logger;
  private readonly GenetecConfiguration _loginOptions;

  // static SampleBase() => SdkResolver.Initialize();

  protected SampleBase(ILogger<SampleBase> logger, IOptions<GenetecConfiguration> genetecConfiguration)
  {
    _logger = logger;
    _loginOptions = genetecConfiguration.Value;
  }

  public async Task RunAsync()
  {
    var server = _loginOptions.Directory;
    var username = _loginOptions.Username;
    var password = _loginOptions.Password;

    // Create the SDK engine instance that provides access to Security Center APIs
    using var engine = new Engine();

    // Configure connection event handlers to provide feedback during authentication
    // These events help track the connection state and diagnose authentication issues
    engine.LoginManager.LogonStatusChanged += (sender, args) => _logger.LogInformation($"Status changed: {args.Status}");
    engine.LoginManager.LoggedOn += (sender, e) => _logger.LogInformation($"Logged on to server '{e.ServerName}' as user '{e.UserName}'");
    engine.LoginManager.LoggingOff += (sender, e) => _logger.LogInformation("Logging off");
    engine.LoginManager.LoggedOff += (sender, e) => _logger.LogInformation($"Logged off. AutoReconnect={e.AutoReconnect}");
    engine.LoginManager.LogonFailed += (sender, e) => _logger.LogInformation($"Logon Failed | Error Message: {e.FormattedErrorMessage} | Error Code: {e.FailureCode}");

    // Set up cancellation support to allow graceful shutdown via Ctrl+C
    using var cancellationTokenSource = new CancellationTokenSource();
    Console.CancelKeyPress += OnCancelKeyPress;

    _logger.LogInformation($"Logging in to {server}... Press Ctrl+C to cancel");

    // Attempt to connect to Security Center using the provided credentials
    ConnectionStateCode state = await engine.LoginManager.LogOnAsync(server, username, password, cancellationTokenSource.Token);

    if (state == ConnectionStateCode.Success)
    {
      try
      {
        // Execute the sample-specific logic implemented by the derived class
        await RunAsync(engine, cancellationTokenSource.Token);
      }
      catch (OperationCanceledException)
      {
        // Operation was cancelled, likely due to Ctrl+C being pressed
        _logger.LogInformation("Operation cancelled");
      }
      catch (Exception ex)
      {
        // Handle any unexpected exceptions during sample execution
        _logger.LogError("Exception: {message} | {stacktrace} | {innerexception}", ex.Message, ex.StackTrace, ex.InnerException);
      }
      Console.CancelKeyPress -= OnCancelKeyPress;
    }
    else
    {
      _logger.LogInformation($"Logon failed: {state}");
    }

    // Only prompt for keypress if the app wasn't cancelled via Ctrl+C
    if (!cancellationTokenSource.IsCancellationRequested)
    {
      _logger.LogInformation("Press any key to exit...");
      Console.ReadKey(true);
    }

    void OnCancelKeyPress(object sender, ConsoleCancelEventArgs e)
    {
      if (!cancellationTokenSource.IsCancellationRequested)
      {
        _logger.LogInformation("Cancelling...");
        cancellationTokenSource.Cancel();
        // Prevent the default Ctrl+C behavior (which would terminate immediately)
        e.Cancel = true;
      }
    }
  }

  protected abstract Task RunAsync(Engine engine, CancellationToken token);

  /*/// <summary>
  /// Loads entities of the specified types into the SDK's entity cache using proper paging.
  /// This demonstrates the recommended approach for entity loading in Security Center SDK applications.
  /// </summary>
  /// <param name="engine">The SDK engine instance</param>
  /// <param name="token">Cancellation token to allow operation cancellation</param>
  /// <param name="types">The entity types to load (e.g., EntityType.Camera, EntityType.Door)</param>
  protected async Task LoadEntities(Engine engine, CancellationToken token, params EntityType[] types)
  {
    _logger.LogInformation($"Loading entities: {string.Join(", ", types)}...");

    // Create an EntityConfiguration query to load entities into the cache
    var query = (EntityConfigurationQuery)engine.ReportManager.CreateReportQuery(ReportType.EntityConfiguration);

    // Specify which entity types to load
    query.EntityTypeFilter.AddRange(types);

    // Download all related entity data (recommended in most cases)
    query.DownloadAllRelatedData = true;

    // Use paging to handle large datasets efficiently (1000 entities per page)
    query.PageSize = 1000;
    query.Page = 1;

    int totalLoaded = 0;
    QueryCompletedEventArgs args;
    do
    {
      // Check for cancellation before each page
      token.ThrowIfCancellationRequested();

      // Execute the query asynchronously. This loads entities into the cache
      // The returned DataTable contains GUIDs of the loaded entities
      args = await Task.Factory.FromAsync(query.BeginQuery, query.EndQuery, null);
      totalLoaded += args.Data.Rows.Count;

      _logger.LogInformation($"  Page {query.Page}: loaded {args.Data.Rows.Count} entities");

      // Move to the next page for subsequent iterations
      query.Page++;

    } while (args.Data.Rows.Count >= query.PageSize); // Continue until fewer results than page size are returned

    _logger.LogInformation($"Completed loading {totalLoaded} entities total");
  }*/
}