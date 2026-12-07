# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonGameliftClient](src/AmazonGamelift/AmazonGameliftClient.cs)

## AmazonGameliftApi

> Source: [AmazonGameliftApi](src/AmazonGamelift/Api/AmazonGameliftApi.cs)

<details>
<summary><code>Task AcceptMatch(AcceptMatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Registers a player's acceptance or rejection of a proposed FlexMatch match. A matchmaking configuration may require player acceptance; if so, then matches built with that configuration cannot be completed unless all players accept the proposed match within a specified time limit. When FlexMatch builds a match, all the matchmaking tickets involved in the proposed match are placed into status REQUIRES_ACCEPTANCE. This is a trigger for your game to get acceptance from all players in each ticket. Calls to this action are only valid for tickets that are in this status; calls for tickets not in this status result in an error. To register acceptance, specify the ticket ID, one or more players, and an acceptance response. When all players have accepted, Amazon GameLift Servers advances the matchmaking tickets to status PLACING, and attempts to create a new game session for the match. If any player rejects the match, or if acceptances are not received before a specified timeout, the proposed match is dropped. Each matchmaking ticket in the failed match is handled as follows: If the ticket has one or more players who rej

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.AcceptMatch(new AcceptMatchRequest { XAmzTarget = XAmzTarget.GameLiftAcceptMatch });
}
catch (ApiException<AcceptMatchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptMatchRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/AcceptMatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[AcceptMatchError](src/AmazonGamelift/Errors/AcceptMatchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ClaimGameServer(ClaimGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Locates an available game server and temporarily reserves it to host gameplay and players. This operation is called from a game client or client service (such as a matchmaker) to request hosting resources for a new game session. In response, Amazon GameLift Servers FleetIQ locates an available game server, places it in CLAIMED status for 60 seconds, and returns connection information that players can use to connect to the game server. To claim a game server, identify a game server group. You can also specify a game server ID, although this approach bypasses Amazon GameLift Servers FleetIQ placement optimization. Optionally, include game data to pass to the game server at the start of a game session, such as a game map or player information. Add filter options to further restrict how a game server is chosen, such as only allowing game servers on ACTIVE instances to be claimed. When a game server is successfully claimed, connection information is returned. A claimed game server's utilization status remains AVAILABLE while the claim status is set to CLAIMED for up to 60 seconds. This time period gives the game server time to

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ClaimGameServer(new ClaimGameServerRequest
    {
        XAmzTarget = XAmzTargetClaimGameServer.GameLiftClaimGameServer,
    });
}
catch (ApiException<ClaimGameServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ClaimGameServerRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ClaimGameServerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ClaimGameServerError](src/AmazonGamelift/Errors/ClaimGameServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateAlias(CreateAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Creates an alias for a fleet. In most situations, you can use an alias ID in place of a fleet ID. An alias provides a level of abstraction for a fleet that is useful when redirecting player traffic from one fleet to another, such as when updating your game build. Amazon GameLift Servers supports two types of routing strategies for aliases: simple and terminal. A simple alias points to an active fleet. A terminal alias is used to display messaging or link to a URL instead of routing players to an active fleet. For example, you might use a terminal alias when a game version is no longer supported and you want to direct players to an upgrade site. To create a fleet alias, specify an alias name, routing strategy, and optional description. Each simple alias can point to only one fleet, but a fleet can have multiple aliases. If successful, a new alias record is returned, including an alias ID and an ARN. You can reassign an alias to another fleet by calling UpdateAlias. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateAlias(new CreateAliasRequest
    {
        XAmzTarget = XAmzTargetCreateAlias.GameLiftCreateAlias,
    });
}
catch (ApiException<CreateAliasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAliasRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateAliasError](src/AmazonGamelift/Errors/CreateAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateBuild(CreateBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere Creates a new Amazon GameLift Servers build resource for your game server binary files. Combine game server binaries into a zip file for use with Amazon GameLift Servers. When setting up a new game build for Amazon GameLift Servers, we recommend using the CLI command upload-build . This helper command combines two tasks: (1) it uploads your build files from a file directory to an Amazon GameLift Servers Amazon S3 location, and (2) it creates a new build resource. You can use the CreateBuild operation in the following scenarios: Create a new game build with build files that are in an Amazon S3 location under an Amazon Web Services account that you control. To use this option, you give Amazon GameLift Servers access to the Amazon S3 bucket. With permissions in place, specify a build name, operating system, and the Amazon S3 storage location of your game build. Upload your build files to a Amazon GameLift Servers Amazon S3 location. To use this option, specify a build name and operating system. This operation creates a new build resource and also returns an Amazon S3 location with temporary access credentials. Use the creden

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateBuild(new CreateBuildRequest
    {
        XAmzTarget = XAmzTargetCreateBuild.GameLiftCreateBuild,
    });
}
catch (ApiException<CreateBuildError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBuildRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateBuildRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateBuildError](src/AmazonGamelift/Errors/CreateBuildError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateFleet(CreateFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Creates a fleet of compute resources to host your game servers. Use this operation to set up a fleet for the following compute types: Managed EC2 fleet An EC2 fleet is a set of Amazon Elastic Compute Cloud (Amazon EC2) instances. Your game server build is deployed to each fleet instance. Amazon GameLift Servers manages the fleet's instances and controls the lifecycle of game server processes, which host game sessions for players. EC2 fleets can have instances in multiple locations. Each instance in the fleet is designated a Compute. To create an EC2 fleet, provide these required parameters: Either BuildId or ScriptId ComputeType set to EC2 (the default value) EC2InboundPermissions EC2InstanceType FleetType Name RuntimeConfiguration with at least one ServerProcesses configuration If successful, this operation creates a new fleet resource and places it in NEW status while Amazon GameLift Servers initiates the fleet creation workflow. To debug your fleet, fetch logs, view performance metrics or other actions on the fleet, create a development fleet with port 22/3389 open. As a best practice, we recommend opening p

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateFleet(new CreateFleetRequest
    {
        XAmzTarget = XAmzTargetCreateFleet.GameLiftCreateFleet,
    });
}
catch (ApiException<CreateFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFleetRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateFleetError](src/AmazonGamelift/Errors/CreateFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateFleetLocations(CreateFleetLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Adds remote locations to an EC2 fleet and begins populating the new locations with instances. The new instances conform to the fleet's instance type, auto-scaling, and other configuration settings. You can't add remote locations to a fleet that resides in an Amazon Web Services Region that doesn't support multiple locations. Fleets created prior to March 2021 can't support multiple locations. To add fleet locations, specify the fleet to be updated and provide a list of one or more locations. If successful, this operation returns the list of added locations with their status set to NEW. Amazon GameLift Servers initiates the process of starting an instance in each added location. You can track the status of each new location by monitoring location creation events using DescribeFleetEvents. Learn more Setting up fleets Update fleet locations Amazon GameLift Servers service locations for managed hosting.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateFleetLocations(new CreateFleetLocationsRequest
    {
        XAmzTarget = XAmzTargetCreateFleetLocations.GameLiftCreateFleetLocations,
    });
}
catch (ApiException<CreateFleetLocationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFleetLocationsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateFleetLocationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateFleetLocationsError](src/AmazonGamelift/Errors/CreateFleetLocationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateGameServerGroup(CreateGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Creates a Amazon GameLift Servers FleetIQ game server group for managing game hosting on a collection of Amazon Elastic Compute Cloud instances for game hosting. This operation creates the game server group, creates an Auto Scaling group in your Amazon Web Services account, and establishes a link between the two groups. You can view the status of your game server groups in the Amazon GameLift Servers console. Game server group metrics and events are emitted to Amazon CloudWatch. Before creating a new game server group, you must have the following: An Amazon Elastic Compute Cloud launch template that specifies how to launch Amazon Elastic Compute Cloud instances with your game server build. For more information, see Launching an Instance from a Launch Template in the Amazon Elastic Compute Cloud User Guide. An IAM role that extends limited access to your Amazon Web Services account to allow Amazon GameLift Servers FleetIQ to create and interact with the Auto Scaling group. For more information, see Create IAM roles for cross-service interaction in the Amazon GameLift Servers FleetIQ Developer Guide. To create a new game se

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateGameServerGroup(new CreateGameServerGroupRequest
    {
        XAmzTarget = XAmzTargetCreateGameServerGroup.GameLiftCreateGameServerGroup,
    });
}
catch (ApiException<CreateGameServerGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGameServerGroupRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateGameServerGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateGameServerGroupError](src/AmazonGamelift/Errors/CreateGameServerGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateGameSession(CreateGameSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Creates a multiplayer game session for players in a specific fleet location. This operation prompts an available server process to start a game session and retrieves connection information for the new game session. As an alternative, consider using the Amazon GameLift Servers game session placement feature with StartGameSessionPlacement, which uses the FleetIQ algorithm and queues to optimize the placement process. When creating a game session, you specify exactly where you want to place it and provide a set of game session configuration settings. The target fleet must be in ACTIVE status. You can use this operation in the following ways: To create a game session on an instance in a fleet's home Region, provide a fleet or alias ID along with your game session configuration. To create a game session on an instance in a fleet's remote location, provide a fleet or alias ID and a location name, along with your game session configuration. To create a game session on an instance in an Anywhere fleet, specify the fleet's custom location. If successful, Amazon GameLift Servers initiates a workflow to start a new game s

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateGameSession(new CreateGameSessionRequest
    {
        XAmzTarget = XAmzTargetCreateGameSession.GameLiftCreateGameSession,
    });
}
catch (ApiException<CreateGameSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGameSessionRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateGameSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateGameSessionError](src/AmazonGamelift/Errors/CreateGameSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateGameSessionQueue(CreateGameSessionQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Creates a placement queue that processes requests for new game sessions. A queue finds the best available game server, then prompts it to start a new game session. A game session queue is configured with a set of destinations (Amazon GameLift Servers fleets or aliases) that determine where the queue can place new game sessions. These destinations can span multiple Amazon Web Services Regions, can use different instance types, and can include both Spot and On-Demand fleets. If the queue includes multi-location fleets, the queue can place game sessions in any of a fleet's remote locations. You can configure a queue to determine how it selects the best available placement for a new game session. Queues can prioritize placement decisions based on a combination of location, hosting cost, and player latency. You can set up the queue to use the default prioritization or provide alternate instructions using PriorityConfiguration. Request options Use this operation to make these common types of requests. Create a queue with the minimum required parameters. Name Destinations (This parameter isn't required, but a queue ca

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateGameSessionQueue(new CreateGameSessionQueueRequest
    {
        XAmzTarget = XAmzTargetCreateGameSessionQueue.GameLiftCreateGameSessionQueue,
    });
}
catch (ApiException<CreateGameSessionQueueError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGameSessionQueueRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateGameSessionQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateGameSessionQueueError](src/AmazonGamelift/Errors/CreateGameSessionQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateLocation(CreateLocationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Anywhere Creates a custom location for use in an Anywhere fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateLocation(new CreateLocationRequest
    {
        XAmzTarget = XAmzTargetCreateLocation.GameLiftCreateLocation,
    });
}
catch (ApiException<CreateLocationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateLocationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateLocationError](src/AmazonGamelift/Errors/CreateLocationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateMatchmakingConfiguration(CreateMatchmakingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Defines a new matchmaking configuration for use with FlexMatch. Whether you are using FlexMatch with Amazon GameLift Servers hosting or as a standalone matchmaking service, the matchmaking configuration sets out rules for matching players and forming teams. If you're also using Amazon GameLift Servers hosting, it defines how to start game sessions for each match. Your matchmaking system can use multiple configurations to handle different game scenarios. All matchmaking requests identify the matchmaking configuration to use and provide player attributes consistent with that configuration. To create a matchmaking configuration, you must provide the following: configuration name and FlexMatch mode (with or without Amazon GameLift Servers hosting); a rule set that specifies how to evaluate players and find acceptable matches; whether player acceptance is required; and the maximum time allowed for a matchmaking attempt. When using FlexMatch with Amazon GameLift Servers hosting, you also need to identify the game session queue to use when starting a game session for the match. In addition, you must set up an Amazon S

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateMatchmakingConfiguration(new CreateMatchmakingConfigurationRequest
    {
        XAmzTarget = XAmzTargetCreateMatchmakingConfiguration.GameLiftCreateMatchmakingConfiguration,
    });
}
catch (ApiException<CreateMatchmakingConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMatchmakingConfigurationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateMatchmakingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateMatchmakingConfigurationError](src/AmazonGamelift/Errors/CreateMatchmakingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateMatchmakingRuleSet(CreateMatchmakingRuleSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Creates a new rule set for FlexMatch matchmaking. A rule set describes the type of match to create, such as the number and size of teams. It also sets the parameters for acceptable player matches, such as minimum skill level or character type. To create a matchmaking rule set, provide unique rule set name and the rule set body in JSON format. Rule sets must be defined in the same Region as the matchmaking configuration they are used with. Since matchmaking rule sets cannot be edited, it is a good idea to check the rule set syntax using ValidateMatchmakingRuleSet before creating a new rule set. Learn more Build a rule set Design a matchmaker Matchmaking with FlexMatch

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateMatchmakingRuleSet(new CreateMatchmakingRuleSetRequest
    {
        XAmzTarget = XAmzTargetCreateMatchmakingRuleSet.GameLiftCreateMatchmakingRuleSet,
    });
}
catch (ApiException<CreateMatchmakingRuleSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMatchmakingRuleSetRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateMatchmakingRuleSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateMatchmakingRuleSetError](src/AmazonGamelift/Errors/CreateMatchmakingRuleSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePlayerSession(CreatePlayerSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Reserves an open player slot in a game session for a player. New player sessions can be created in any game session with an open slot that is in ACTIVE status and has a player creation policy of ACCEPT_ALL. You can add a group of players to a game session with CreatePlayerSessions . To create a player session, specify a game session ID, player ID, and optionally a set of player data. If successful, a slot is reserved in the game session for the player and a new PlayerSessions object is returned with a player session ID. The player references the player session ID when sending a connection request to the game session, and the game server can use it to validate the player reservation with the Amazon GameLift Servers service. Player sessions cannot be updated. The maximum number of players per game session is 200. It is not adjustable. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreatePlayerSession(new CreatePlayerSessionRequest
    {
        XAmzTarget = XAmzTargetCreatePlayerSession.GameLiftCreatePlayerSession,
    });
}
catch (ApiException<CreatePlayerSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePlayerSessionRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreatePlayerSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreatePlayerSessionError](src/AmazonGamelift/Errors/CreatePlayerSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePlayerSessions(CreatePlayerSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Reserves open slots in a game session for a group of players. New player sessions can be created in any game session with an open slot that is in ACTIVE status and has a player creation policy of ACCEPT_ALL. To add a single player to a game session, use CreatePlayerSession To create player sessions, specify a game session ID and a list of player IDs. Optionally, provide a set of player data for each player ID. If successful, a slot is reserved in the game session for each player, and new PlayerSession objects are returned with player session IDs. Each player references their player session ID when sending a connection request to the game session, and the game server can use it to validate the player reservation with the Amazon GameLift Servers service. Player sessions cannot be updated. The maximum number of players per game session is 200. It is not adjustable. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreatePlayerSessions(new CreatePlayerSessionsRequest
    {
        XAmzTarget = XAmzTargetCreatePlayerSessions.GameLiftCreatePlayerSessions,
    });
}
catch (ApiException<CreatePlayerSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePlayerSessionsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreatePlayerSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreatePlayerSessionsError](src/AmazonGamelift/Errors/CreatePlayerSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateScript(CreateScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere Creates a new script record for your Amazon GameLift Servers Realtime script. Realtime scripts are JavaScript that provide configuration settings and optional custom game logic for your game. The script is deployed when you create a Amazon GameLift Servers Realtime fleet to host your game sessions. Script logic is executed during an active game session. To create a new script record, specify a script name and provide the script file(s). The script files and all dependencies must be zipped into a single file. You can pull the zip file from either of these locations: A locally available directory. Use the ZipFile parameter for this option. An Amazon Simple Storage Service (Amazon S3) bucket under your Amazon Web Services account. Use the StorageLocation parameter for this option. You'll need to have an Identity Access Management (IAM) role that allows the Amazon GameLift Servers service to access your S3 bucket. If the call is successful, a new script record is created with a unique script ID. If the script file is provided as a local file, the file is uploaded to an Amazon GameLift Servers-owned S3 bucket and the script re

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateScript(new CreateScriptRequest
    {
        XAmzTarget = XAmzTargetCreateScript.GameLiftCreateScript,
    });
}
catch (ApiException<CreateScriptError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScriptRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateScriptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateScriptError](src/AmazonGamelift/Errors/CreateScriptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateVpcPeeringAuthorization(CreateVpcPeeringAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Requests authorization to create or delete a peer connection between the VPC for your Amazon GameLift Servers fleet and a virtual private cloud (VPC) in your Amazon Web Services account. VPC peering enables the game servers on your fleet to communicate directly with other Amazon Web Services resources. After you've received authorization, use CreateVpcPeeringConnection to establish the peering connection. For more information, see VPC Peering with Amazon GameLift Servers Fleets. You can peer with VPCs that are owned by any Amazon Web Services account you have access to, including the account that you use to manage your Amazon GameLift Servers fleets. You cannot peer with VPCs that are in different Regions. To request authorization to create a connection, call this operation from the Amazon Web Services account with the VPC that you want to peer to your Amazon GameLift Servers fleet. For example, to enable your game servers to retrieve data from a DynamoDB table, use the account that manages that DynamoDB resource. Identify the following values: (1) The ID of the VPC that you want to peer with, and (2) the ID of the Amazon Web Servi

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateVpcPeeringAuthorization(new CreateVpcPeeringAuthorizationRequest
    {
        XAmzTarget = XAmzTargetCreateVpcPeeringAuthorization.GameLiftCreateVpcPeeringAuthorization,
    });
}
catch (ApiException<CreateVpcPeeringAuthorizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVpcPeeringAuthorizationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateVpcPeeringAuthorizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateVpcPeeringAuthorizationError](src/AmazonGamelift/Errors/CreateVpcPeeringAuthorizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateVpcPeeringConnection(CreateVpcPeeringConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Establishes a VPC peering connection between a virtual private cloud (VPC) in an Amazon Web Services account with the VPC for your Amazon GameLift Servers fleet. VPC peering enables the game servers on your fleet to communicate directly with other Amazon Web Services resources. You can peer with VPCs in any Amazon Web Services account that you have access to, including the account that you use to manage your Amazon GameLift Servers fleets. You cannot peer with VPCs that are in different Regions. For more information, see VPC Peering with Amazon GameLift Servers Fleets. Before calling this operation to establish the peering connection, you first need to use CreateVpcPeeringAuthorization and identify the VPC you want to peer with. Once the authorization for the specified VPC is issued, you have 24 hours to establish the connection. These two operations handle all tasks necessary to peer the two VPCs, including acceptance, updating routing tables, etc. To establish the connection, call this operation from the Amazon Web Services account that is used to manage the Amazon GameLift Servers fleets. Identify the following values: (1) The I

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.CreateVpcPeeringConnection(new CreateVpcPeeringConnectionRequest
    {
        XAmzTarget = XAmzTargetCreateVpcPeeringConnection.GameLiftCreateVpcPeeringConnection,
    });
}
catch (ApiException<CreateVpcPeeringConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVpcPeeringConnectionRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/CreateVpcPeeringConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateVpcPeeringConnectionError](src/AmazonGamelift/Errors/CreateVpcPeeringConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAlias(DeleteAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Deletes an alias. This operation removes all record of the alias. Game clients attempting to access a server process using the deleted alias receive an error. To delete an alias, specify the alias ID to be deleted. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteAlias(new DeleteAliasRequest
    {
        XAmzTarget = XAmzTargetDeleteAlias.GameLiftDeleteAlias,
    });
}
catch (ApiException<DeleteAliasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAliasRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteAliasError](src/AmazonGamelift/Errors/DeleteAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteBuild(DeleteBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Deletes a build. This operation permanently deletes the build resource and any uploaded build files. Deleting a build does not affect the status of any active fleets using the build, but you can no longer create new fleets with the deleted build. To delete a build, specify the build ID. Learn more Upload a Custom Server Build All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteBuild(new DeleteBuildRequest
    {
        XAmzTarget = XAmzTargetDeleteBuild.GameLiftDeleteBuild,
    });
}
catch (ApiException<DeleteBuildError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBuildRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteBuildRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteBuildError](src/AmazonGamelift/Errors/DeleteBuildError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteFleet(DeleteFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere Deletes all resources and information related to a fleet and shuts down any currently running fleet instances, including those in remote locations. If the fleet being deleted has a VPC peering connection, you first need to get a valid authorization (good for 24 hours) by calling CreateVpcPeeringAuthorization. You don't need to explicitly delete the VPC peering connection. To delete a fleet, specify the fleet ID to be terminated. During the deletion process, the fleet status is changed to DELETING. When completed, the status switches to TERMINATED and the fleet event FLEET_DELETED is emitted. Learn more Setting up Amazon GameLift Servers Fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteFleet(new DeleteFleetRequest
    {
        XAmzTarget = XAmzTargetDeleteFleet.GameLiftDeleteFleet,
    });
}
catch (ApiException<DeleteFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFleetRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteFleetError](src/AmazonGamelift/Errors/DeleteFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteFleetLocations(DeleteFleetLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Removes locations from a multi-location fleet. When deleting a location, all game server processes and all instances that are still active in the location are shut down. To delete fleet locations, identify the fleet ID and provide a list of the locations to be deleted. If successful, GameLift sets the location status to DELETING, and begins to shut down existing server processes and terminate instances in each location being deleted. When completed, the location status changes to TERMINATED. Learn more Setting up Amazon GameLift Servers fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteFleetLocations(new DeleteFleetLocationsRequest
    {
        XAmzTarget = XAmzTargetDeleteFleetLocations.GameLiftDeleteFleetLocations,
    });
}
catch (ApiException<DeleteFleetLocationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFleetLocationsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteFleetLocationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteFleetLocationsError](src/AmazonGamelift/Errors/DeleteFleetLocationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGameServerGroup(DeleteGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Terminates a game server group and permanently deletes the game server group record. You have several options for how these resources are impacted when deleting the game server group. Depending on the type of delete operation selected, this operation might affect these resources: The game server group The corresponding Auto Scaling group All game servers that are currently running in the group To delete a game server group, identify the game server group to delete and specify the type of delete operation to initiate. Game server groups can only be deleted if they are in ACTIVE or ERROR status. If the delete request is successful, a series of operations are kicked off. The game server group status is changed to DELETE_SCHEDULED, which prevents new game servers from being registered and stops automatic scaling activity. Once all game servers in the game server group are deregistered, Amazon GameLift Servers FleetIQ can begin deleting resources. If any of the delete operations fail, the game server group is placed in ERROR status. Amazon GameLift Servers FleetIQ emits delete events to Amazon CloudWatch. Learn more Amazon Gam

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteGameServerGroup(new DeleteGameServerGroupRequest
    {
        XAmzTarget = XAmzTargetDeleteGameServerGroup.GameLiftDeleteGameServerGroup,
    });
}
catch (ApiException<DeleteGameServerGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGameServerGroupRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteGameServerGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteGameServerGroupError](src/AmazonGamelift/Errors/DeleteGameServerGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGameSessionQueue(DeleteGameSessionQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Deletes a game session queue. Once a queue is successfully deleted, unfulfilled StartGameSessionPlacement requests that reference the queue will fail. To delete a queue, specify the queue name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteGameSessionQueue(new DeleteGameSessionQueueRequest
    {
        XAmzTarget = XAmzTargetDeleteGameSessionQueue.GameLiftDeleteGameSessionQueue,
    });
}
catch (ApiException<DeleteGameSessionQueueError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGameSessionQueueRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteGameSessionQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteGameSessionQueueError](src/AmazonGamelift/Errors/DeleteGameSessionQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLocation(DeleteLocationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Anywhere Deletes a custom location. Before deleting a custom location, review any fleets currently using the custom location and deregister the location if it is in use. For more information, see DeregisterCompute.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteLocation(new DeleteLocationRequest
    {
        XAmzTarget = XAmzTargetDeleteLocation.GameLiftDeleteLocation,
    });
}
catch (ApiException<DeleteLocationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLocationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteLocationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteLocationError](src/AmazonGamelift/Errors/DeleteLocationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteMatchmakingConfiguration(DeleteMatchmakingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Permanently removes a FlexMatch matchmaking configuration. To delete, specify the configuration name. A matchmaking configuration cannot be deleted if it is being used in any active matchmaking tickets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteMatchmakingConfiguration(new DeleteMatchmakingConfigurationRequest
    {
        XAmzTarget = XAmzTargetDeleteMatchmakingConfiguration.GameLiftDeleteMatchmakingConfiguration,
    });
}
catch (ApiException<DeleteMatchmakingConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMatchmakingConfigurationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteMatchmakingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteMatchmakingConfigurationError](src/AmazonGamelift/Errors/DeleteMatchmakingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteMatchmakingRuleSet(DeleteMatchmakingRuleSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Deletes an existing matchmaking rule set. To delete the rule set, provide the rule set name. Rule sets cannot be deleted if they are currently being used by a matchmaking configuration. Learn more Build a rule set

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteMatchmakingRuleSet(new DeleteMatchmakingRuleSetRequest
    {
        XAmzTarget = XAmzTargetDeleteMatchmakingRuleSet.GameLiftDeleteMatchmakingRuleSet,
    });
}
catch (ApiException<DeleteMatchmakingRuleSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMatchmakingRuleSetRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteMatchmakingRuleSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteMatchmakingRuleSetError](src/AmazonGamelift/Errors/DeleteMatchmakingRuleSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteScalingPolicy(DeleteScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Deletes a fleet scaling policy. Once deleted, the policy is no longer in force and Amazon GameLift Servers removes all record of it. To delete a scaling policy, specify both the scaling policy name and the fleet ID it is associated with. To temporarily suspend scaling policies, use StopFleetActions. This operation suspends all policies for the fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteScalingPolicy(new DeleteScalingPolicyRequest
    {
        XAmzTarget = XAmzTargetDeleteScalingPolicy.GameLiftDeleteScalingPolicy,
    });
}
catch (ApiException<DeleteScalingPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScalingPolicyRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteScalingPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteScalingPolicyError](src/AmazonGamelift/Errors/DeleteScalingPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteScript(DeleteScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Deletes a Realtime script. This operation permanently deletes the script record. If script files were uploaded, they are also deleted (files stored in an S3 bucket are not deleted). To delete a script, specify the script ID. Before deleting a script, be sure to terminate all fleets that are deployed with the script being deleted. Fleet instances periodically check for script updates, and if the script record no longer exists, the instance will go into an error state and be unable to host game sessions. Learn more Amazon GameLift Servers Amazon GameLift Servers Realtime Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteScript(new DeleteScriptRequest
    {
        XAmzTarget = XAmzTargetDeleteScript.GameLiftDeleteScript,
    });
}
catch (ApiException<DeleteScriptError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScriptRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteScriptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteScriptError](src/AmazonGamelift/Errors/DeleteScriptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteVpcPeeringAuthorization(DeleteVpcPeeringAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Cancels a pending VPC peering authorization for the specified VPC. If you need to delete an existing VPC peering connection, use DeleteVpcPeeringConnection. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteVpcPeeringAuthorization(new DeleteVpcPeeringAuthorizationRequest
    {
        XAmzTarget = XAmzTargetDeleteVpcPeeringAuthorization.GameLiftDeleteVpcPeeringAuthorization,
    });
}
catch (ApiException<DeleteVpcPeeringAuthorizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVpcPeeringAuthorizationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteVpcPeeringAuthorizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteVpcPeeringAuthorizationError](src/AmazonGamelift/Errors/DeleteVpcPeeringAuthorizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteVpcPeeringConnection(DeleteVpcPeeringConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Removes a VPC peering connection. To delete the connection, you must have a valid authorization for the VPC peering connection that you want to delete. Once a valid authorization exists, call this operation from the Amazon Web Services account that is used to manage the Amazon GameLift Servers fleets. Identify the connection to delete by the connection ID and fleet ID. If successful, the connection is removed. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeleteVpcPeeringConnection(new DeleteVpcPeeringConnectionRequest
    {
        XAmzTarget = XAmzTargetDeleteVpcPeeringConnection.GameLiftDeleteVpcPeeringConnection,
    });
}
catch (ApiException<DeleteVpcPeeringConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVpcPeeringConnectionRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeleteVpcPeeringConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteVpcPeeringConnectionError](src/AmazonGamelift/Errors/DeleteVpcPeeringConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeregisterCompute(DeregisterComputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Anywhere Removes a compute resource from an Anywhere fleet. Deregistered computes can no longer host game sessions through Amazon GameLift Servers. Use this operation with an Anywhere fleet that doesn't use the Amazon GameLift Servers Agent. For Anywhere fleets with the Agent, the Agent handles all compute registry tasks for you. To deregister a compute, call this operation from the compute that's being deregistered and specify the compute name and the fleet ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeregisterCompute(new DeregisterComputeRequest
    {
        XAmzTarget = XAmzTargetDeregisterCompute.GameLiftDeregisterCompute,
    });
}
catch (ApiException<DeregisterComputeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterComputeRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeregisterComputeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeregisterComputeError](src/AmazonGamelift/Errors/DeregisterComputeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeregisterGameServer(DeregisterGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Removes the game server from a game server group. As a result of this operation, the deregistered game server can no longer be claimed and will not be returned in a list of active game servers. To deregister a game server, specify the game server group and game server ID. If successful, this operation emits a CloudWatch event with termination timestamp and reason. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DeregisterGameServer(new DeregisterGameServerRequest
    {
        XAmzTarget = XAmzTargetDeregisterGameServer.GameLiftDeregisterGameServer,
    });
}
catch (ApiException<DeregisterGameServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterGameServerRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DeregisterGameServerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeregisterGameServerError](src/AmazonGamelift/Errors/DeregisterGameServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAlias(DescribeAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves properties for an alias. This operation returns all alias metadata and settings. To get an alias's target fleet ID only, use ResolveAlias. To get alias properties, specify the alias ID. If successful, the requested alias record is returned. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeAlias(new DescribeAliasRequest
    {
        XAmzTarget = XAmzTargetDescribeAlias.GameLiftDescribeAlias,
    });
}
catch (ApiException<DescribeAliasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAliasRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeAliasError](src/AmazonGamelift/Errors/DescribeAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeBuild(DescribeBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves properties for a custom game build. To request a build resource, specify a build ID. If successful, an object containing the build properties is returned. Learn more Upload a Custom Server Build All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeBuild(new DescribeBuildRequest
    {
        XAmzTarget = XAmzTargetDescribeBuild.GameLiftDescribeBuild,
    });
}
catch (ApiException<DescribeBuildError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeBuildRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeBuildRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeBuildError](src/AmazonGamelift/Errors/DescribeBuildError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCompute(DescribeComputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves properties for a specific compute resource in an Amazon GameLift Servers fleet. You can list all computes in a fleet by calling ListCompute. Request options Provide the fleet ID and compute name. The compute name varies depending on the type of fleet. For a compute in a managed EC2 fleet, provide an instance ID. Each instance in the fleet is a compute. For a compute in a managed container fleet, provide a compute name. In a container fleet, each game server container group on a fleet instance is assigned a compute name. For a compute in an Anywhere fleet, provide a registered compute name. Anywhere fleet computes are created when you register a hosting resource with the fleet. Results If successful, this operation returns details for the requested compute resource. Depending on the fleet's compute type, the result includes the following information: For a managed EC2 fleet, this operation returns information about the EC2 instance. For an Anywhere fleet, this operation returns information about the registered compute.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeCompute(new DescribeComputeRequest
    {
        XAmzTarget = XAmzTargetDescribeCompute.GameLiftDescribeCompute,
    });
}
catch (ApiException<DescribeComputeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeComputeRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeComputeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeComputeError](src/AmazonGamelift/Errors/DescribeComputeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEc2InstanceLimits(DescribeEc2InstanceLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves the instance limits and current utilization for an Amazon Web Services Region or location. Instance limits control the number of instances, per instance type, per location, that your Amazon Web Services account can use. Learn more at Amazon EC2 Instance Types. The information returned includes the maximum number of instances allowed and your account's current usage across all fleets. This information can affect your ability to scale your Amazon GameLift Servers fleets. You can request a limit increase for your account by using the Service limits page in the Amazon GameLift Servers console. Instance limits differ based on whether the instances are deployed in a fleet's home Region or in a remote location. For remote locations, limits also differ based on the combination of home Region and remote location. All requests must specify an Amazon Web Services Region (either explicitly or as your default settings). To get the limit for a remote location, you must also specify the location. To learn more about how Amazon GameLift Servers handles locations, see Amazon GameLift Servers service locations. For example, the following r

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeEc2InstanceLimits(new DescribeEc2InstanceLimitsRequest
    {
        XAmzTarget = XAmzTargetDescribeEc2InstanceLimits.GameLiftDescribeEc2InstanceLimits,
    });
}
catch (ApiException<DescribeEc2InstanceLimitsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEc2InstanceLimitsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeEc2InstanceLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeEc2InstanceLimitsError](src/AmazonGamelift/Errors/DescribeEc2InstanceLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetAttributes(DescribeFleetAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere Retrieves core fleet-wide properties for fleets in an Amazon Web Services Region. Properties include the computing hardware and deployment configuration for instances in the fleet. You can use this operation in the following ways: To get attributes for specific fleets, provide a list of fleet IDs or fleet ARNs. To get attributes for all fleets, do not provide a fleet identifier. When requesting attributes for multiple fleets, use the pagination parameters to retrieve results as a set of sequential pages. If successful, a FleetAttributes object is returned for each fleet requested, unless the fleet identifier is not found. Some API operations limit the number of fleet IDs that are allowed in one request. If a request exceeds this limit, the request fails and the error message contains the maximum allowed number. Learn more Setting up Amazon GameLift Servers fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeFleetAttributes(new DescribeFleetAttributesRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetAttributes.GameLiftDescribeFleetAttributes,
    });
}
catch (ApiException<DescribeFleetAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetAttributesRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetAttributesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetAttributesError](src/AmazonGamelift/Errors/DescribeFleetAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetCapacity(DescribeFleetCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Retrieves the resource capacity settings for one or more fleets. For a container fleet, this operation also returns counts for game server container groups. With multi-location fleets, this operation retrieves data for the fleet's home Region only. To retrieve capacity for remote locations, see https://docs.aws.amazon.com/gamelift/latest/apireference/API_DescribeFleetLocationCapacity.html. This operation can be used in the following ways: To get capacity data for one or more specific fleets, provide a list of fleet IDs or fleet ARNs. To get capacity data for all fleets, do not provide a fleet identifier. When requesting multiple fleets, use the pagination parameters to retrieve results as a set of sequential pages. If successful, a FleetCapacity object is returned for each requested fleet ID. Each FleetCapacity object includes a Location property, which is set to the fleet's home Region. Capacity values are returned only for fleets that currently exist. Some API operations may limit the number of fleet IDs that are allowed in one request. If a request exceeds this limit, the request fails and the error message includes t

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeFleetCapacity(new DescribeFleetCapacityRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetCapacity.GameLiftDescribeFleetCapacity,
    });
}
catch (ApiException<DescribeFleetCapacityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetCapacityRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetCapacityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetCapacityError](src/AmazonGamelift/Errors/DescribeFleetCapacityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetEvents(DescribeFleetEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves entries from a fleet's event log. Fleet events are initiated by changes in status, such as during fleet creation and termination, changes in capacity, etc. If a fleet has multiple locations, events are also initiated by changes to status and capacity in remote locations. You can specify a time range to limit the result set. Use the pagination parameters to retrieve results as a set of sequential pages. If successful, a collection of event log entries matching the request are returned. Learn more Setting up Amazon GameLift Servers fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeFleetEvents(new DescribeFleetEventsRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetEvents.GameLiftDescribeFleetEvents,
    });
}
catch (ApiException<DescribeFleetEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetEventsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetEventsError](src/AmazonGamelift/Errors/DescribeFleetEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetLocationAttributes(DescribeFleetLocationAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves information on a fleet's remote locations, including life-cycle status and any suspended fleet activity. This operation can be used in the following ways: To get data for specific locations, provide a fleet identifier and a list of locations. Location data is returned in the order that it is requested. To get data for all locations, provide a fleet identifier only. Location data is returned in no particular order. When requesting attributes for multiple locations, use the pagination parameters to retrieve results as a set of sequential pages. If successful, a LocationAttributes object is returned for each requested location. If the fleet does not have a requested location, no information is returned. Learn more Setting up Amazon GameLift Servers fleets Amazon GameLift Servers service locations for managed hosting

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeFleetLocationAttributes(new DescribeFleetLocationAttributesRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetLocationAttributes.GameLiftDescribeFleetLocationAttributes,
    });
}
catch (ApiException<DescribeFleetLocationAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetLocationAttributesRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetLocationAttributesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetLocationAttributesError](src/AmazonGamelift/Errors/DescribeFleetLocationAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetLocationCapacity(DescribeFleetLocationCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves the resource capacity settings for a fleet location. The data returned includes the current capacity (number of EC2 instances) and some scaling settings for the requested fleet location. For a managed container fleet, this operation also returns counts for game server container groups. Use this operation to retrieve capacity information for a fleet's remote location or home Region (you can also retrieve home Region capacity by calling DescribeFleetCapacity). To retrieve capacity data, identify a fleet and location. If successful, a FleetCapacity object is returned for the requested fleet location. Learn more Setting up Amazon GameLift Servers fleets Amazon GameLift Servers service locations for managed hosting GameLift metrics for fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeFleetLocationCapacity(new DescribeFleetLocationCapacityRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetLocationCapacity.GameLiftDescribeFleetLocationCapacity,
    });
}
catch (ApiException<DescribeFleetLocationCapacityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetLocationCapacityRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetLocationCapacityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetLocationCapacityError](src/AmazonGamelift/Errors/DescribeFleetLocationCapacityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetLocationUtilization(DescribeFleetLocationUtilizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere Retrieves current usage data for a fleet location. Utilization data provides a snapshot of current game hosting activity at the requested location. Use this operation to retrieve utilization information for a fleet's remote location or home Region (you can also retrieve home Region utilization by calling DescribeFleetUtilization). To retrieve utilization data, identify a fleet and location. If successful, a FleetUtilization object is returned for the requested fleet location. Learn more Setting up Amazon GameLift Servers fleets Amazon GameLift Servers service locations for managed hosting GameLift metrics for fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeFleetLocationUtilization(new DescribeFleetLocationUtilizationRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetLocationUtilization.GameLiftDescribeFleetLocationUtilization,
    });
}
catch (ApiException<DescribeFleetLocationUtilizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetLocationUtilizationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetLocationUtilizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetLocationUtilizationError](src/AmazonGamelift/Errors/DescribeFleetLocationUtilizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetPortSettings(DescribeFleetPortSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves a fleet's inbound connection permissions. Connection permissions specify IP addresses and port settings that incoming traffic can use to access server processes in the fleet. Game server processes that are running in the fleet must use a port that falls within this range. Use this operation in the following ways: To retrieve the port settings for a fleet, identify the fleet's unique identifier. To check the status of recent updates to a fleet remote location, specify the fleet ID and a location. Port setting updates can take time to propagate across all locations. If successful, a set of IpPermission objects is returned for the requested fleet ID. When specifying a location, this operation returns a pending status. If the requested fleet has been deleted, the result set is empty. Learn more Setting up Amazon GameLift Servers fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeFleetPortSettings(new DescribeFleetPortSettingsRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetPortSettings.GameLiftDescribeFleetPortSettings,
    });
}
catch (ApiException<DescribeFleetPortSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetPortSettingsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetPortSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetPortSettingsError](src/AmazonGamelift/Errors/DescribeFleetPortSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetUtilization(DescribeFleetUtilizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves utilization statistics for one or more fleets. Utilization data provides a snapshot of how the fleet's hosting resources are currently being used. For fleets with remote locations, this operation retrieves data for the fleet's home Region only. See DescribeFleetLocationUtilization to get utilization statistics for a fleet's remote locations. This operation can be used in the following ways: To get utilization data for one or more specific fleets, provide a list of fleet IDs or fleet ARNs. To get utilization data for all fleets, do not provide a fleet identifier. When requesting multiple fleets, use the pagination parameters to retrieve results as a set of sequential pages. If successful, a FleetUtilization object is returned for each requested fleet ID, unless the fleet identifier is not found. Each fleet utilization object includes a Location property, which is set to the fleet's home Region. Some API operations may limit the number of fleet IDs allowed in one request. If a request exceeds this limit, the request fails and the error message includes the maximum allowed. Learn more Setting up Amazon GameLift Servers Fleet

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeFleetUtilization(new DescribeFleetUtilizationRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetUtilization.GameLiftDescribeFleetUtilization,
    });
}
catch (ApiException<DescribeFleetUtilizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetUtilizationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeFleetUtilizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetUtilizationError](src/AmazonGamelift/Errors/DescribeFleetUtilizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGameServer(DescribeGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Retrieves information for a registered game server. Information includes game server status, health check info, and the instance that the game server is running on. To retrieve game server information, specify the game server ID. If successful, the requested game server object is returned. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeGameServer(new DescribeGameServerRequest
    {
        XAmzTarget = XAmzTargetDescribeGameServer.GameLiftDescribeGameServer,
    });
}
catch (ApiException<DescribeGameServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGameServerRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameServerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeGameServerError](src/AmazonGamelift/Errors/DescribeGameServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGameServerGroup(DescribeGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Retrieves information on a game server group. This operation returns only properties related to Amazon GameLift Servers FleetIQ. To view or update properties for the corresponding Auto Scaling group, such as launch template, auto scaling policies, and maximum/minimum group size, access the Auto Scaling group directly. To get attributes for a game server group, provide a group name or ARN value. If successful, a GameServerGroup object is returned. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeGameServerGroup(new DescribeGameServerGroupRequest
    {
        XAmzTarget = XAmzTargetDescribeGameServerGroup.GameLiftDescribeGameServerGroup,
    });
}
catch (ApiException<DescribeGameServerGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGameServerGroupRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameServerGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeGameServerGroupError](src/AmazonGamelift/Errors/DescribeGameServerGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGameServerInstances(DescribeGameServerInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Retrieves status information about the Amazon EC2 instances associated with a Amazon GameLift Servers FleetIQ game server group. Use this operation to detect when instances are active or not available to host new game servers. To request status for all instances in the game server group, provide a game server group ID only. To request status for specific instances, provide the game server group ID and one or more instance IDs. Use the pagination parameters to retrieve results in sequential segments. If successful, a collection of GameServerInstance objects is returned. This operation is not designed to be called with every game server claim request; this practice can cause you to exceed your API limit, which results in errors. Instead, as a best practice, cache the results and refresh your cache no more than once every 10 seconds. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeGameServerInstances(new DescribeGameServerInstancesRequest
    {
        XAmzTarget = XAmzTargetDescribeGameServerInstances.GameLiftDescribeGameServerInstances,
    });
}
catch (ApiException<DescribeGameServerInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGameServerInstancesRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameServerInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeGameServerInstancesError](src/AmazonGamelift/Errors/DescribeGameServerInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGameSessionDetails(DescribeGameSessionDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves additional game session properties, including the game session protection policy in force, for a set of one or more game sessions in a specific fleet location. You can optionally filter the results by current game session status. This operation can be used in the following ways: To retrieve details for all game sessions that are currently running on all locations in a fleet, provide a fleet or alias ID, with an optional status filter. This approach returns details from the fleet's home Region and all remote locations. To retrieve details for all game sessions that are currently running on a specific fleet location, provide a fleet or alias ID and a location name, with optional status filter. The location can be the fleet's home Region or any remote location. To retrieve details for a specific game session, provide the game session ID. This approach looks for the game session ID in all fleets that reside in the Amazon Web Services Region defined in the request. Use the pagination parameters to retrieve results as a set of sequential pages. If successful, a GameSessionDetail object is returned for each

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeGameSessionDetails(new DescribeGameSessionDetailsRequest
    {
        XAmzTarget = XAmzTargetDescribeGameSessionDetails.GameLiftDescribeGameSessionDetails,
    });
}
catch (ApiException<DescribeGameSessionDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGameSessionDetailsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameSessionDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeGameSessionDetailsError](src/AmazonGamelift/Errors/DescribeGameSessionDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGameSessionPlacement(DescribeGameSessionPlacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves information, including current status, about a game session placement request. To get game session placement details, specify the placement ID. This operation is not designed to be continually called to track game session status. This practice can cause you to exceed your API limit, which results in errors. Instead, you must configure an Amazon Simple Notification Service (SNS) topic to receive notifications from FlexMatch or queues. Continuously polling with DescribeGameSessionPlacement should only be used for games in development with low game session usage. For a reference implementation of event-based game session placement tracking, see Event-based game session placement guidance in the Amazon GameLift Toolkit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeGameSessionPlacement(new DescribeGameSessionPlacementRequest
    {
        XAmzTarget = XAmzTargetDescribeGameSessionPlacement.GameLiftDescribeGameSessionPlacement,
    });
}
catch (ApiException<DescribeGameSessionPlacementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGameSessionPlacementRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameSessionPlacementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeGameSessionPlacementError](src/AmazonGamelift/Errors/DescribeGameSessionPlacementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGameSessionQueues(DescribeGameSessionQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves the properties for one or more game session queues. When requesting multiple queues, use the pagination parameters to retrieve results as a set of sequential pages. When specifying a list of queues, objects are returned only for queues that currently exist in the Region. Learn more View Your Queues

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeGameSessionQueues(new DescribeGameSessionQueuesRequest
    {
        XAmzTarget = XAmzTargetDescribeGameSessionQueues.GameLiftDescribeGameSessionQueues,
    });
}
catch (ApiException<DescribeGameSessionQueuesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGameSessionQueuesRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameSessionQueuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeGameSessionQueuesError](src/AmazonGamelift/Errors/DescribeGameSessionQueuesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGameSessions(DescribeGameSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves a set of one or more game sessions in a specific fleet location. You can optionally filter the results by current game session status. This operation can be used in the following ways: To retrieve all game sessions that are currently running on all locations in a fleet, provide a fleet or alias ID, with an optional status filter. This approach returns all game sessions in the fleet's home Region and all remote locations. To retrieve all game sessions that are currently running on a specific fleet location, provide a fleet or alias ID and a location name, with optional status filter. The location can be the fleet's home Region or any remote location. To retrieve a specific game session, provide the game session ID. This approach looks for the game session ID in all fleets that reside in the Amazon Web Services Region defined in the request. Use the pagination parameters to retrieve results as a set of sequential pages. If successful, a GameSession object is returned for each game session that matches the request. This operation is not designed to be continually called to track game session status. This

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeGameSessions(new DescribeGameSessionsRequest
    {
        XAmzTarget = XAmzTargetDescribeGameSessions.GameLiftDescribeGameSessions,
    });
}
catch (ApiException<DescribeGameSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGameSessionsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeGameSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeGameSessionsError](src/AmazonGamelift/Errors/DescribeGameSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeInstances(DescribeInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Retrieves information about the EC2 instances in an Amazon GameLift Servers managed fleet, including instance ID, connection data, and status. You can use this operation with a multi-location fleet to get location-specific instance information. As an alternative, use the operations https://docs.aws.amazon.com/gamelift/latest/apireference/API_ListCompute and https://docs.aws.amazon.com/gamelift/latest/apireference/API_DescribeCompute to retrieve information for compute resources, including EC2 and Anywhere fleets. You can call this operation in the following ways: To get information on all instances in a fleet's home Region, specify the fleet ID. To get information on all instances in a fleet's remote location, specify the fleet ID and location name. To get information on a specific instance in a fleet, specify the fleet ID and instance ID. Use the pagination parameters to retrieve results as a set of sequential pages. If successful, this operation returns Instance objects for each requested instance, listed in no particular order. If you call this operation for an Anywhere fleet, you receive an InvalidRequestException. L

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeInstances(new DescribeInstancesRequest
    {
        XAmzTarget = XAmzTargetDescribeInstances.GameLiftDescribeInstances,
    });
}
catch (ApiException<DescribeInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInstancesRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeInstancesError](src/AmazonGamelift/Errors/DescribeInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMatchmaking(DescribeMatchmakingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves one or more matchmaking tickets. Use this operation to retrieve ticket information, including--after a successful match is made--connection information for the resulting new game session. To request matchmaking tickets, provide a list of up to 10 ticket IDs. If the request is successful, a ticket object is returned for each requested ID that currently exists. This operation is not designed to be continually called to track matchmaking ticket status. This practice can cause you to exceed your API limit, which results in errors. Instead, as a best practice, set up an Amazon Simple Notification Service to receive notifications, and provide the topic ARN in the matchmaking configuration. Learn more Add FlexMatch to a game client Set Up FlexMatch event notification

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeMatchmaking(new DescribeMatchmakingRequest
    {
        XAmzTarget = XAmzTargetDescribeMatchmaking.GameLiftDescribeMatchmaking,
    });
}
catch (ApiException<DescribeMatchmakingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMatchmakingRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeMatchmakingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeMatchmakingError](src/AmazonGamelift/Errors/DescribeMatchmakingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMatchmakingConfigurations(DescribeMatchmakingConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves the details of FlexMatch matchmaking configurations. This operation offers the following options: (1) retrieve all matchmaking configurations, (2) retrieve configurations for a specified list, or (3) retrieve all configurations that use a specified rule set name. When requesting multiple items, use the pagination parameters to retrieve results as a set of sequential pages. If successful, a configuration is returned for each requested name. When specifying a list of names, only configurations that currently exist are returned. Learn more Setting up FlexMatch matchmakers

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeMatchmakingConfigurations(new DescribeMatchmakingConfigurationsRequest
    {
        XAmzTarget = XAmzTargetDescribeMatchmakingConfigurations.GameLiftDescribeMatchmakingConfigurations,
    });
}
catch (ApiException<DescribeMatchmakingConfigurationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMatchmakingConfigurationsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeMatchmakingConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeMatchmakingConfigurationsError](src/AmazonGamelift/Errors/DescribeMatchmakingConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMatchmakingRuleSets(DescribeMatchmakingRuleSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves the details for FlexMatch matchmaking rule sets. You can request all existing rule sets for the Region, or provide a list of one or more rule set names. When requesting multiple items, use the pagination parameters to retrieve results as a set of sequential pages. If successful, a rule set is returned for each requested name. Learn more Build a rule set

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeMatchmakingRuleSets(new DescribeMatchmakingRuleSetsRequest
    {
        XAmzTarget = XAmzTargetDescribeMatchmakingRuleSets.GameLiftDescribeMatchmakingRuleSets,
    });
}
catch (ApiException<DescribeMatchmakingRuleSetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMatchmakingRuleSetsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeMatchmakingRuleSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeMatchmakingRuleSetsError](src/AmazonGamelift/Errors/DescribeMatchmakingRuleSetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePlayerSessions(DescribePlayerSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves properties for one or more player sessions. This action can be used in the following ways: To retrieve a specific player session, provide the player session ID only. To retrieve all player sessions in a game session, provide the game session ID only. To retrieve all player sessions for a specific player, provide a player ID only. To request player sessions, specify either a player session ID, game session ID, or player ID. You can filter this request by player session status. If you provide a specific PlayerSessionId or PlayerId, Amazon GameLift Servers ignores the filter criteria. Use the pagination parameters to retrieve results as a set of sequential pages. If successful, a PlayerSession object is returned for each session that matches the request. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribePlayerSessions(new DescribePlayerSessionsRequest
    {
        XAmzTarget = XAmzTargetDescribePlayerSessions.GameLiftDescribePlayerSessions,
    });
}
catch (ApiException<DescribePlayerSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePlayerSessionsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribePlayerSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribePlayerSessionsError](src/AmazonGamelift/Errors/DescribePlayerSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRuntimeConfiguration(DescribeRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves a fleet's runtime configuration settings. The runtime configuration determines which server processes run, and how, on computes in the fleet. For managed EC2 fleets, the runtime configuration describes server processes that run on each fleet instance. You can update a fleet's runtime configuration at any time using UpdateRuntimeConfiguration. To get the current runtime configuration for a fleet, provide the fleet ID. If successful, a RuntimeConfiguration object is returned for the requested fleet. If the requested fleet has been deleted, the result set is empty. Learn more Setting up Amazon GameLift Servers fleets Running multiple processes on a fleet

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeRuntimeConfiguration(new DescribeRuntimeConfigurationRequest
    {
        XAmzTarget = XAmzTargetDescribeRuntimeConfiguration.GameLiftDescribeRuntimeConfiguration,
    });
}
catch (ApiException<DescribeRuntimeConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRuntimeConfigurationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeRuntimeConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeRuntimeConfigurationError](src/AmazonGamelift/Errors/DescribeRuntimeConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeScalingPolicies(DescribeScalingPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Retrieves all scaling policies applied to a fleet. To get a fleet's scaling policies, specify the fleet ID. You can filter this request by policy status, such as to retrieve only active scaling policies. Use the pagination parameters to retrieve results as a set of sequential pages. If successful, set of ScalingPolicy objects is returned for the fleet. A fleet may have all of its scaling policies suspended. This operation does not affect the status of the scaling policies, which remains ACTIVE.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeScalingPolicies(new DescribeScalingPoliciesRequest
    {
        XAmzTarget = XAmzTargetDescribeScalingPolicies.GameLiftDescribeScalingPolicies,
    });
}
catch (ApiException<DescribeScalingPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScalingPoliciesRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeScalingPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeScalingPoliciesError](src/AmazonGamelift/Errors/DescribeScalingPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeScript(DescribeScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves properties for a Realtime script. To request a script record, specify the script ID. If successful, an object containing the script properties is returned. Learn more Amazon GameLift Servers Amazon GameLift Servers Realtime Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeScript(new DescribeScriptRequest
    {
        XAmzTarget = XAmzTargetDescribeScript.GameLiftDescribeScript,
    });
}
catch (ApiException<DescribeScriptError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScriptRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeScriptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeScriptError](src/AmazonGamelift/Errors/DescribeScriptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeVpcPeeringAuthorizations(DescribeVpcPeeringAuthorizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves valid VPC peering authorizations that are pending for the Amazon Web Services account. This operation returns all VPC peering authorizations and requests for peering. This includes those initiated and received by this account. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeVpcPeeringAuthorizations(new DescribeVpcPeeringAuthorizationsRequest
    {
        XAmzTarget = XAmzTargetDescribeVpcPeeringAuthorizations.GameLiftDescribeVpcPeeringAuthorizations,
    });
}
catch (ApiException<DescribeVpcPeeringAuthorizationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVpcPeeringAuthorizationsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeVpcPeeringAuthorizationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeVpcPeeringAuthorizationsError](src/AmazonGamelift/Errors/DescribeVpcPeeringAuthorizationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeVpcPeeringConnections(DescribeVpcPeeringConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves information on VPC peering connections. Use this operation to get peering information for all fleets or for one specific fleet ID. To retrieve connection information, call this operation from the Amazon Web Services account that is used to manage the Amazon GameLift Servers fleets. Specify a fleet ID or leave the parameter empty to retrieve all connection records. If successful, the retrieved information includes both active and pending connections. Active connections identify the IpV4 CIDR block that the VPC uses to connect. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.DescribeVpcPeeringConnections(new DescribeVpcPeeringConnectionsRequest
    {
        XAmzTarget = XAmzTargetDescribeVpcPeeringConnections.GameLiftDescribeVpcPeeringConnections,
    });
}
catch (ApiException<DescribeVpcPeeringConnectionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVpcPeeringConnectionsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/DescribeVpcPeeringConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeVpcPeeringConnectionsError](src/AmazonGamelift/Errors/DescribeVpcPeeringConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetComputeAccess(GetComputeAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Requests authorization to remotely connect to a hosting resource in a Amazon GameLift Servers managed fleet. This operation is not used with Amazon GameLift Servers Anywhere fleets. Request options Provide the fleet ID and compute name. The compute name varies depending on the type of fleet. For a compute in a managed EC2 fleet, provide an instance ID. Each instance in the fleet is a compute. For a compute in a managed container fleet, provide a compute name. In a container fleet, each game server container group on a fleet instance is assigned a compute name. Results If successful, this operation returns a set of temporary Amazon Web Services credentials, including a two-part access key and a session token. With a managed EC2 fleet (where compute type is EC2), use these credentials with Amazon EC2 Systems Manager (SSM) to start a session with the compute. For more details, see Starting a session (CLI) in the Amazon EC2 Systems Manager User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.GetComputeAccess(new GetComputeAccessRequest
    {
        XAmzTarget = XAmzTargetGetComputeAccess.GameLiftGetComputeAccess,
    });
}
catch (ApiException<GetComputeAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetComputeAccessRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/GetComputeAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetComputeAccessError](src/AmazonGamelift/Errors/GetComputeAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetComputeAuthToken(GetComputeAuthTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Requests an authentication token from Amazon GameLift Servers for a compute resource in an Amazon GameLift Servers fleet. Game servers that are running on the compute use this token to communicate with the Amazon GameLift Servers service, such as when calling the Amazon GameLift Servers server SDK action InitSDK(). Authentication tokens are valid for a limited time span, so you need to request a fresh token before the current token expires. Request options For managed EC2 fleets (compute type EC2), auth token retrieval and refresh is handled automatically. All game servers that are running on all fleet instances have access to a valid auth token. For Anywhere fleets (compute type ANYWHERE), if you're using the Amazon GameLift Servers Agent, auth token retrieval and refresh is handled automatically for any compute where the Agent is running. If you're not using the Agent, create a mechanism to retrieve and refresh auth tokens for computes that are running game server processes. Learn more Create an Anywhere fleet Test your integration Server SDK reference guides (for version 5.x)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.GetComputeAuthToken(new GetComputeAuthTokenRequest
    {
        XAmzTarget = XAmzTargetGetComputeAuthToken.GameLiftGetComputeAuthToken,
    });
}
catch (ApiException<GetComputeAuthTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetComputeAuthTokenRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/GetComputeAuthTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetComputeAuthTokenError](src/AmazonGamelift/Errors/GetComputeAuthTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetGameSessionLogUrl(GetGameSessionLogUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves the location of stored game session logs for a specified game session on Amazon GameLift Servers managed fleets. When a game session is terminated, Amazon GameLift Servers automatically stores the logs in Amazon S3 and retains them for 14 days. Use this URL to download the logs. See the Amazon Web Services Service Limits page for maximum log file sizes. Log files that exceed this limit are not saved. All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.GetGameSessionLogUrl(new GetGameSessionLogUrlRequest
    {
        XAmzTarget = XAmzTargetGetGameSessionLogUrl.GameLiftGetGameSessionLogUrl,
    });
}
catch (ApiException<GetGameSessionLogUrlError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGameSessionLogUrlRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/GetGameSessionLogUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetGameSessionLogUrlError](src/AmazonGamelift/Errors/GetGameSessionLogUrlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetInstanceAccess(GetInstanceAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Requests authorization to remotely connect to an instance in an Amazon GameLift Servers managed fleet. Use this operation to connect to instances with game servers that use Amazon GameLift Servers server SDK 4.x or earlier. To connect to instances with game servers that use server SDK 5.x or later, call https://docs.aws.amazon.com/gamelift/latest/apireference/API_GetComputeAccess. To request access to an instance, specify IDs for the instance and the fleet it belongs to. You can retrieve instance IDs for a fleet by calling DescribeInstances with the fleet ID. If successful, this operation returns an IP address and credentials. The returned credentials match the operating system of the instance, as follows: For a Windows instance: returns a user name and secret (password) for use with a Windows Remote Desktop client. For a Linux instance: returns a user name and secret (RSA private key) for use with an SSH client. You must save the secret to a .pem file. If you're using the CLI, see the example Get credentials for a Linux instance for tips on automatically saving the secret to a .pem file. Learn more Remotely connect to fleet instan

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.GetInstanceAccess(new GetInstanceAccessRequest
    {
        XAmzTarget = XAmzTargetGetInstanceAccess.GameLiftGetInstanceAccess,
    });
}
catch (ApiException<GetInstanceAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInstanceAccessRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/GetInstanceAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetInstanceAccessError](src/AmazonGamelift/Errors/GetInstanceAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAliases(ListAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves all aliases for this Amazon Web Services account. You can filter the result set by alias name and/or routing strategy type. Use the pagination parameters to retrieve results in sequential pages. Returned aliases are not listed in any particular order. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListAliases(new ListAliasesRequest
    {
        XAmzTarget = XAmzTargetListAliases.GameLiftListAliases,
    });
}
catch (ApiException<ListAliasesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAliasesRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListAliasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListAliasesError](src/AmazonGamelift/Errors/ListAliasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListBuilds(ListBuildsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves build resources for all builds associated with the Amazon Web Services account in use. You can limit results to builds that are in a specific status by using the Status parameter. Use the pagination parameters to retrieve results in Build resources are not listed in any particular order. Learn more Upload a Custom Server Build All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListBuilds(new ListBuildsRequest
    {
        XAmzTarget = XAmzTargetListBuilds.GameLiftListBuilds,
    });
}
catch (ApiException<ListBuildsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBuildsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListBuildsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListBuildsError](src/AmazonGamelift/Errors/ListBuildsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCompute(ListComputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves information on the compute resources in an Amazon GameLift Servers fleet. Use the pagination parameters to retrieve results in a set of sequential pages. Request options Retrieve a list of all computes in a fleet. Specify a fleet ID. Retrieve a list of all computes in a specific fleet location. Specify a fleet ID and location. Results If successful, this operation returns information on a set of computes. Depending on the type of fleet, the result includes the following information: For a managed EC2 fleet (compute type EC2), this operation returns information about the EC2 instance. Compute names are EC2 instance IDs. For an Anywhere fleet (compute type ANYWHERE), this operation returns compute names and details from when the compute was registered with RegisterCompute. This includes GameLiftServiceSdkEndpoint or GameLiftAgentEndpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListCompute(new ListComputeRequest
    {
        XAmzTarget = XAmzTargetListCompute.GameLiftListCompute,
    });
}
catch (ApiException<ListComputeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComputeRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListComputeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListComputeError](src/AmazonGamelift/Errors/ListComputeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListFleets(ListFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves a collection of fleet resources in an Amazon Web Services Region. You can filter the result set to find only those fleets that are deployed with a specific build or script. For fleets that have multiple locations, this operation retrieves fleets based on their home Region only. You can use this operation in the following ways: To get a list of all fleets in a Region, don't provide a build or script identifier. To get a list of all fleets where a specific game build is deployed, provide the build ID. To get a list of all Amazon GameLift Servers Realtime fleets with a specific configuration script, provide the script ID. Use the pagination parameters to retrieve results as a set of sequential pages. If successful, this operation returns a list of fleet IDs that match the request parameters. A NextToken value is also returned if there are more result pages to retrieve. Fleet IDs are returned in no particular order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListFleets(new ListFleetsRequest
    {
        XAmzTarget = XAmzTargetListFleets.GameLiftListFleets,
    });
}
catch (ApiException<ListFleetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListFleetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListFleetsError](src/AmazonGamelift/Errors/ListFleetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGameServerGroups(ListGameServerGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Lists game server groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListGameServerGroups(new ListGameServerGroupsRequest
    {
        XAmzTarget = XAmzTargetListGameServerGroups.GameLiftListGameServerGroups,
    });
}
catch (ApiException<ListGameServerGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGameServerGroupsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListGameServerGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListGameServerGroupsError](src/AmazonGamelift/Errors/ListGameServerGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGameServers(ListGameServersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Retrieves information on all game servers that are currently active in a specified game server group. You can opt to sort the list by game server age. Use the pagination parameters to retrieve results in a set of sequential segments. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListGameServers(new ListGameServersRequest
    {
        XAmzTarget = XAmzTargetListGameServers.GameLiftListGameServers,
    });
}
catch (ApiException<ListGameServersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGameServersRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListGameServersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListGameServersError](src/AmazonGamelift/Errors/ListGameServersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLocations(ListLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Lists all custom and Amazon Web Services locations where Amazon GameLift Servers can host game servers. This operation also returns UDP ping beacon information for locations, which you can use to measure network latency between player devices and potential hosting locations. Learn more Service locations

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListLocations(new ListLocationsRequest
    {
        XAmzTarget = XAmzTargetListLocations.GameLiftListLocations,
    });
}
catch (ApiException<ListLocationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLocationsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListLocationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListLocationsError](src/AmazonGamelift/Errors/ListLocationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListScripts(ListScriptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves script records for all Realtime scripts that are associated with the Amazon Web Services account in use. Learn more Amazon GameLift Servers Amazon GameLift Servers Realtime Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListScripts(new ListScriptsRequest
    {
        XAmzTarget = XAmzTargetListScripts.GameLiftListScripts,
    });
}
catch (ApiException<ListScriptsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListScriptsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListScriptsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListScriptsError](src/AmazonGamelift/Errors/ListScriptsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves all tags assigned to a Amazon GameLift Servers resource. Use resource tags to organize Amazon Web Services resources for a range of purposes. This operation handles the permissions necessary to manage tags for Amazon GameLift Servers resources that support tagging. To list tags for a resource, specify the unique ARN value for the resource. Learn more Tagging Amazon Web Services Resources in the Amazon Web Services General Reference Amazon Web Services Tagging Strategies Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.GameLiftListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonGamelift/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GameliftstreamsListTagsForResourceResponse&gt; ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all tags assigned to a Amazon GameLift Streams resource. To list tags for a resource, specify the ARN value for the resource. Learn more Tagging Amazon Web Services Resources in the Amazon Web Services General Reference Amazon Web Services Tagging Strategies

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonGameliftApi.ListTagsForResource2(new ListTagsForResource2Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type GameliftstreamsListTagsForResourceResponse
}
catch (ApiException<ListTagsForResource2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource2Request](src/AmazonGamelift/Requests/AmazonGameliftApi/ListTagsForResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GameliftstreamsListTagsForResourceResponse](src/AmazonGamelift/Models/GameliftstreamsListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource2Error](src/AmazonGamelift/Errors/ListTagsForResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutScalingPolicy(PutScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Creates or updates a scaling policy for a fleet. Scaling policies are used to automatically scale a fleet's hosting capacity to meet player demand. An active scaling policy instructs Amazon GameLift Servers to track a fleet metric and automatically change the fleet's capacity when a certain threshold is reached. There are two types of scaling policies: target-based and rule-based. Use a target-based policy to quickly and efficiently manage fleet scaling; this option is the most commonly used. Use rule-based policies when you need to exert fine-grained control over auto-scaling. Fleets can have multiple scaling policies of each type in force at the same time; you can have one target-based policy, one or multiple rule-based scaling policies, or both. We recommend caution, however, because multiple auto-scaling policies can have unintended consequences. Learn more about how to work with auto-scaling in Set Up Fleet Automatic Scaling. Target-based policy A target-based policy tracks a single metric: PercentAvailableGameSessions. This metric tells us how much of a fleet's hosting capacity is ready to host game sessions but is

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.PutScalingPolicy(new PutScalingPolicyRequest
    {
        XAmzTarget = XAmzTargetPutScalingPolicy.GameLiftPutScalingPolicy,
    });
}
catch (ApiException<PutScalingPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutScalingPolicyRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/PutScalingPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[PutScalingPolicyError](src/AmazonGamelift/Errors/PutScalingPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterCompute(RegisterComputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Anywhere Registers a compute resource in an Amazon GameLift Servers Anywhere fleet. For an Anywhere fleet that's running the Amazon GameLift Servers Agent, the Agent handles all compute registry tasks for you. For an Anywhere fleet that doesn't use the Agent, call this operation to register fleet computes. To register a compute, give the compute a name (must be unique within the fleet) and specify the compute resource's DNS name or IP address. Provide a fleet ID and a fleet location to associate with the compute being registered. You can optionally include the path to a TLS certificate on the compute resource. If successful, this operation returns compute details, including an Amazon GameLift Servers SDK endpoint or Agent endpoint. Game server processes running on the compute can use this endpoint to communicate with the Amazon GameLift Servers service. Each server process includes the SDK endpoint in its call to the Amazon GameLift Servers server SDK action InitSDK(). To view compute details, call DescribeCompute with the compute name. Learn more Create an Anywhere fleet Test your integration Server SDK reference guides (for version 5

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.RegisterCompute(new RegisterComputeRequest
    {
        XAmzTarget = XAmzTargetRegisterCompute.GameLiftRegisterCompute,
    });
}
catch (ApiException<RegisterComputeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterComputeRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/RegisterComputeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[RegisterComputeError](src/AmazonGamelift/Errors/RegisterComputeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterGameServer(RegisterGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Creates a new game server resource and notifies Amazon GameLift Servers FleetIQ that the game server is ready to host gameplay and players. This operation is called by a game server process that is running on an instance in a game server group. Registering game servers enables Amazon GameLift Servers FleetIQ to track available game servers and enables game clients and services to claim a game server for a new game session. To register a game server, identify the game server group and instance where the game server is running, and provide a unique identifier for the game server. You can also include connection and game server data. Once a game server is successfully registered, it is put in status AVAILABLE. A request to register a game server may fail if the instance it is running on is in the process of shutting down as part of instance balancing or scale-down activity. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.RegisterGameServer(new RegisterGameServerRequest
    {
        XAmzTarget = XAmzTargetRegisterGameServer.GameLiftRegisterGameServer,
    });
}
catch (ApiException<RegisterGameServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterGameServerRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/RegisterGameServerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[RegisterGameServerError](src/AmazonGamelift/Errors/RegisterGameServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RequestUploadCredentials(RequestUploadCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves a fresh set of credentials for use when uploading a new set of game build files to Amazon GameLift Servers's Amazon S3. This is done as part of the build creation process; see CreateBuild. To request new credentials, specify the build ID as returned with an initial CreateBuild request. If successful, a new set of credentials are returned, along with the S3 storage location associated with the build ID. Learn more Create a Build with Files in S3 All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.RequestUploadCredentials(new RequestUploadCredentialsRequest
    {
        XAmzTarget = XAmzTargetRequestUploadCredentials.GameLiftRequestUploadCredentials,
    });
}
catch (ApiException<RequestUploadCredentialsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RequestUploadCredentialsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/RequestUploadCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[RequestUploadCredentialsError](src/AmazonGamelift/Errors/RequestUploadCredentialsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResolveAlias(ResolveAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Attempts to retrieve a fleet ID that is associated with an alias. Specify a unique alias identifier. If the alias has a SIMPLE routing strategy, Amazon GameLift Servers returns a fleet ID. If the alias has a TERMINAL routing strategy, the result is a TerminalRoutingStrategyException. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ResolveAlias(new ResolveAliasRequest
    {
        XAmzTarget = XAmzTargetResolveAlias.GameLiftResolveAlias,
    });
}
catch (ApiException<ResolveAliasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResolveAliasRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ResolveAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ResolveAliasError](src/AmazonGamelift/Errors/ResolveAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResumeGameServerGroup(ResumeGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Reinstates activity on a game server group after it has been suspended. A game server group might be suspended by the SuspendGameServerGroup operation, or it might be suspended involuntarily due to a configuration problem. In the second case, you can manually resume activity on the group once the configuration problem has been resolved. Refer to the game server group status and status reason for more information on why group activity is suspended. To resume activity, specify a game server group ARN and the type of activity to be resumed. If successful, a GameServerGroup object is returned showing that the resumed activity is no longer listed in SuspendedActions. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ResumeGameServerGroup(new ResumeGameServerGroupRequest
    {
        XAmzTarget = XAmzTargetResumeGameServerGroup.GameLiftResumeGameServerGroup,
    });
}
catch (ApiException<ResumeGameServerGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeGameServerGroupRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ResumeGameServerGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ResumeGameServerGroupError](src/AmazonGamelift/Errors/ResumeGameServerGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SearchGameSessions(SearchGameSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Retrieves all active game sessions that match a set of search criteria and sorts them into a specified order. This operation is not designed to continually track game session status because that practice can cause you to exceed your API limit and generate errors. Instead, configure an Amazon Simple Notification Service (Amazon SNS) topic to receive notifications from a matchmaker or a game session placement queue. When searching for game sessions, you specify exactly where you want to search and provide a search filter expression, a sort expression, or both. A search request can search only one fleet, but it can search all of a fleet's locations. This operation can be used in the following ways: To search all game sessions that are currently running on all locations in a fleet, provide a fleet or alias ID. This approach returns game sessions in the fleet's home Region and all remote locations that fit the search criteria. To search all game sessions that are currently running on a specific fleet location, provide a fleet or alias ID and a location name. For location, you can specify a fleet's home Region or any

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.SearchGameSessions(new SearchGameSessionsRequest
    {
        XAmzTarget = XAmzTargetSearchGameSessions.GameLiftSearchGameSessions,
    });
}
catch (ApiException<SearchGameSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchGameSessionsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/SearchGameSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[SearchGameSessionsError](src/AmazonGamelift/Errors/SearchGameSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartFleetActions(StartFleetActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Resumes certain types of activity on fleet instances that were suspended with StopFleetActions. For multi-location fleets, fleet actions are managed separately for each location. Currently, this operation is used to restart a fleet's auto-scaling activity. This operation can be used in the following ways: To restart actions on instances in the fleet's home Region, provide a fleet ID and the type of actions to resume. To restart actions on instances in one of the fleet's remote locations, provide a fleet ID, a location name, and the type of actions to resume. If successful, Amazon GameLift Servers once again initiates scaling events as triggered by the fleet's scaling policies. If actions on the fleet location were never stopped, this operation will have no effect. Learn more Setting up Amazon GameLift Servers fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.StartFleetActions(new StartFleetActionsRequest
    {
        XAmzTarget = XAmzTargetStartFleetActions.GameLiftStartFleetActions,
    });
}
catch (ApiException<StartFleetActionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartFleetActionsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/StartFleetActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[StartFleetActionsError](src/AmazonGamelift/Errors/StartFleetActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartGameSessionPlacement(StartGameSessionPlacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Makes a request to start a new game session using a game session queue. When processing a placement request, Amazon GameLift Servers looks for the best possible available resource to host the game session, based on how the queue is configured to prioritize factors such as resource cost, latency, and location. After selecting an available resource, Amazon GameLift Servers prompts the resource to start a game session. A placement request can include a list of players to create a set of player sessions. The request can also include information to pass to the new game session, such as to specify a game map or other options. Request options Use this operation to make the following types of requests. Request a placement using the queue's default prioritization process (see the default prioritization described in PriorityConfiguration). Include these required parameters: GameSessionQueueName MaximumPlayerSessionCount PlacementID Request a placement and prioritize based on latency. Include these parameters: Required parameters GameSessionQueueName, MaximumPlayerSessionCount, PlacementID. PlayerLatencies. Include a set

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.StartGameSessionPlacement(new StartGameSessionPlacementRequest
    {
        XAmzTarget = XAmzTargetStartGameSessionPlacement.GameLiftStartGameSessionPlacement,
    });
}
catch (ApiException<StartGameSessionPlacementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartGameSessionPlacementRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/StartGameSessionPlacementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[StartGameSessionPlacementError](src/AmazonGamelift/Errors/StartGameSessionPlacementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMatchBackfill(StartMatchBackfillRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Finds new players to fill open slots in currently running game sessions. The backfill match process is essentially identical to the process of forming new matches. Backfill requests use the same matchmaker that was used to make the original match, and they provide matchmaking data for all players currently in the game session. FlexMatch uses this information to select new players so that the backfilled match continues to meet the original match requirements. When using FlexMatch with Amazon GameLift Servers managed hosting, you can request a backfill match from a client service by calling this operation with a GameSessions ID. You also have the option of making backfill requests directly from your game server. In response to a request, FlexMatch creates player sessions for the new players, updates the GameSession resource, and sends updated matchmaking data to the game server. You can request a backfill match at any point after a game session is started. Each game session can have only one active backfill request at a time; a subsequent request automatically replaces the earlier request. When using FlexMatch as

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.StartMatchBackfill(new StartMatchBackfillRequest
    {
        XAmzTarget = XAmzTargetStartMatchBackfill.GameLiftStartMatchBackfill,
    });
}
catch (ApiException<StartMatchBackfillError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMatchBackfillRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/StartMatchBackfillRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[StartMatchBackfillError](src/AmazonGamelift/Errors/StartMatchBackfillError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMatchmaking(StartMatchmakingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Uses FlexMatch to create a game match for a group of players based on custom matchmaking rules. With games that use Amazon GameLift Servers managed hosting, this operation also triggers Amazon GameLift Servers to find hosting resources and start a new game session for the new match. Each matchmaking request includes information on one or more players and specifies the FlexMatch matchmaker to use. When a request is for multiple players, FlexMatch attempts to build a match that includes all players in the request, placing them in the same team and finding additional players as needed to fill the match. To start matchmaking, provide a unique ticket ID, specify a matchmaking configuration, and include the players to be matched. You must also include any player attributes that are required by the matchmaking configuration's rule set. If successful, a matchmaking ticket is returned with status set to QUEUED. Track matchmaking events to respond as needed and acquire game session connection information for successfully completed matches. Ticket status updates are tracked using event notification through Amazon Simple N

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.StartMatchmaking(new StartMatchmakingRequest
    {
        XAmzTarget = XAmzTargetStartMatchmaking.GameLiftStartMatchmaking,
    });
}
catch (ApiException<StartMatchmakingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMatchmakingRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/StartMatchmakingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[StartMatchmakingError](src/AmazonGamelift/Errors/StartMatchmakingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopFleetActions(StopFleetActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Suspends certain types of activity in a fleet location. Currently, this operation is used to stop auto-scaling activity. For multi-location fleets, fleet actions are managed separately for each location. Stopping fleet actions has several potential purposes. It allows you to temporarily stop auto-scaling activity but retain your scaling policies for use in the future. For multi-location fleets, you can set up fleet-wide auto-scaling, and then opt out of it for certain locations. This operation can be used in the following ways: To stop actions on instances in the fleet's home Region, provide a fleet ID and the type of actions to suspend. To stop actions on instances in one of the fleet's remote locations, provide a fleet ID, a location name, and the type of actions to suspend. If successful, Amazon GameLift Servers no longer initiates scaling events except in response to manual changes using UpdateFleetCapacity. To restart fleet actions again, call StartFleetActions. Learn more Setting up Amazon GameLift Servers Fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.StopFleetActions(new StopFleetActionsRequest
    {
        XAmzTarget = XAmzTargetStopFleetActions.GameLiftStopFleetActions,
    });
}
catch (ApiException<StopFleetActionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopFleetActionsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/StopFleetActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[StopFleetActionsError](src/AmazonGamelift/Errors/StopFleetActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopGameSessionPlacement(StopGameSessionPlacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Cancels a game session placement that's in PENDING status. To stop a placement, provide the placement ID value. Results If successful, this operation removes the placement request from the queue and moves the GameSessionPlacement to CANCELLED status. This operation results in an InvalidRequestException (400) error if a game session has already been created for this placement. You can clean up an unneeded game session by calling TerminateGameSession.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.StopGameSessionPlacement(new StopGameSessionPlacementRequest
    {
        XAmzTarget = XAmzTargetStopGameSessionPlacement.GameLiftStopGameSessionPlacement,
    });
}
catch (ApiException<StopGameSessionPlacementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopGameSessionPlacementRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/StopGameSessionPlacementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[StopGameSessionPlacementError](src/AmazonGamelift/Errors/StopGameSessionPlacementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopMatchmaking(StopMatchmakingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Cancels a matchmaking ticket or match backfill ticket that is currently being processed. To stop the matchmaking operation, specify the ticket ID. If successful, work on the ticket is stopped, and the ticket status is changed to CANCELLED. This call is also used to turn off automatic backfill for an individual game session. This is for game sessions that are created with a matchmaking configuration that has automatic backfill enabled. The ticket ID is included in the MatchmakerData of an updated game session object, which is provided to the game server. If the operation is successful, the service sends back an empty JSON struct with the HTTP 200 response (not an empty HTTP body). Learn more Add FlexMatch to a game client

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.StopMatchmaking(new StopMatchmakingRequest
    {
        XAmzTarget = XAmzTargetStopMatchmaking.GameLiftStopMatchmaking,
    });
}
catch (ApiException<StopMatchmakingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopMatchmakingRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/StopMatchmakingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[StopMatchmakingError](src/AmazonGamelift/Errors/StopMatchmakingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SuspendGameServerGroup(SuspendGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Temporarily stops activity on a game server group without terminating instances or the game server group. You can restart activity by calling ResumeGameServerGroup. You can suspend the following activity: Instance type replacement - This activity evaluates the current game hosting viability of all Spot instance types that are defined for the game server group. It updates the Auto Scaling group to remove nonviable Spot Instance types, which have a higher chance of game server interruptions. It then balances capacity across the remaining viable Spot Instance types. When this activity is suspended, the Auto Scaling group continues with its current balance, regardless of viability. Instance protection, utilization metrics, and capacity scaling activities continue to be active. To suspend activity, specify a game server group ARN and the type of activity to be suspended. If successful, a GameServerGroup object is returned showing that the activity is listed in SuspendedActions. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.SuspendGameServerGroup(new SuspendGameServerGroupRequest
    {
        XAmzTarget = XAmzTargetSuspendGameServerGroup.GameLiftSuspendGameServerGroup,
    });
}
catch (ApiException<SuspendGameServerGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuspendGameServerGroupRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/SuspendGameServerGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[SuspendGameServerGroupError](src/AmazonGamelift/Errors/SuspendGameServerGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Assigns a tag to an Amazon GameLift Servers resource. You can use tags to organize resources, create IAM permissions policies to manage access to groups of resources, customize Amazon Web Services cost breakdowns, and more. This operation handles the permissions necessary to manage tags for Amazon GameLift Servers resources that support tagging. To add a tag to a resource, specify the unique ARN value for the resource and provide a tag list containing one or more tags. The operation succeeds even if the list includes tags that are already assigned to the resource. Learn more Tagging Amazon Web Services Resources in the Amazon Web Services General Reference Amazon Web Services Tagging Strategies Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.GameLiftTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonGamelift/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns one or more tags to a Amazon GameLift Streams resource. Use tags to organize Amazon Web Services resources for a range of purposes. You can assign tags to the following Amazon GameLift Streams resource types: Application StreamGroup Learn more Tagging Amazon Web Services Resources in the Amazon Web Services General Reference Amazon Web Services Tagging Strategies

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonGameliftApi.TagResource2(new TagResource2Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResource2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource2Request](src/AmazonGamelift/Requests/AmazonGameliftApi/TagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[TagResource2Error](src/AmazonGamelift/Errors/TagResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Removes a tag assigned to a Amazon GameLift Servers resource. You can use resource tags to organize Amazon Web Services resources for a range of purposes. This operation handles the permissions necessary to manage tags for Amazon GameLift Servers resources that support tagging. To remove a tag from a resource, specify the unique ARN value for the resource and provide a string list containing one or more tags to remove. This operation succeeds even if the list includes tags that aren't assigned to the resource. Learn more Tagging Amazon Web Services Resources in the Amazon Web Services General Reference Amazon Web Services Tagging Strategies Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.GameLiftUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonGamelift/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from a Amazon GameLift Streams resource. To remove tags, specify the Amazon GameLift Streams resource and a list of one or more tags to remove.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonGameliftApi.UntagResource2(new UntagResource2Request
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResource2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource2Request](src/AmazonGamelift/Requests/AmazonGameliftApi/UntagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UntagResource2Error](src/AmazonGamelift/Errors/UntagResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAlias(UpdateAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Updates properties for an alias. Specify the unique identifier of the alias to be updated and the new property values. When reassigning an alias to a new fleet, provide an updated routing strategy. If successful, the updated alias record is returned. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateAlias(new UpdateAliasRequest
    {
        XAmzTarget = XAmzTargetUpdateAlias.GameLiftUpdateAlias,
    });
}
catch (ApiException<UpdateAliasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAliasRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateAliasError](src/AmazonGamelift/Errors/UpdateAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateBuild(UpdateBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Updates metadata in a build resource, including the build name and version. To update the metadata, specify the build ID to update and provide the new values. If successful, a build object containing the updated metadata is returned. Learn more Upload a Custom Server Build All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateBuild(new UpdateBuildRequest
    {
        XAmzTarget = XAmzTargetUpdateBuild.GameLiftUpdateBuild,
    });
}
catch (ApiException<UpdateBuildError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBuildRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateBuildRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateBuildError](src/AmazonGamelift/Errors/UpdateBuildError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateFleetAttributes(UpdateFleetAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere Updates a fleet's mutable attributes, such as game session protection and resource creation limits. To update fleet attributes, specify the fleet ID and the property values that you want to change. If successful, Amazon GameLift Servers returns the identifiers for the updated fleet. A managed fleet's runtime environment, which depends on the fleet's Amazon Machine Image (AMI) version, can't be updated. You must create a new fleet. As a best practice, we recommend replacing your managed fleets every 30 days to maintain a secure and up-to-date runtime environment for your hosted game servers. For guidance, see Security best practices for Amazon GameLift Servers. Learn more Setting up Amazon GameLift Servers fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateFleetAttributes(new UpdateFleetAttributesRequest
    {
        XAmzTarget = XAmzTargetUpdateFleetAttributes.GameLiftUpdateFleetAttributes,
    });
}
catch (ApiException<UpdateFleetAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFleetAttributesRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateFleetAttributesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateFleetAttributesError](src/AmazonGamelift/Errors/UpdateFleetAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateFleetCapacity(UpdateFleetCapacityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Container Updates capacity settings for a managed EC2 fleet or managed container fleet. For these fleets, you adjust capacity by changing the number of instances in the fleet. Fleet capacity determines the number of game sessions and players that the fleet can host based on its configuration. For fleets with multiple locations, use this operation to manage capacity settings in each location individually. Minimum/maximum size: Set hard limits on the number of Amazon EC2 instances allowed. If Amazon GameLift Servers receives a request--either through manual update or automatic scaling--it won't change the capacity to a value outside of this range. Desired capacity: As an alternative to automatic scaling, manually set the number of Amazon EC2 instances to be maintained. Before changing a fleet's desired capacity, check the maximum capacity of the fleet's Amazon EC2 instance type by calling DescribeEC2InstanceLimits. To update capacity for a fleet's home Region, or if the fleet has no remote locations, omit the Location parameter. The fleet must be in ACTIVE status. To update capacity for a fleet's remote location, set the Location pa

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateFleetCapacity(new UpdateFleetCapacityRequest
    {
        XAmzTarget = XAmzTargetUpdateFleetCapacity.GameLiftUpdateFleetCapacity,
    });
}
catch (ApiException<UpdateFleetCapacityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFleetCapacityRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateFleetCapacityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateFleetCapacityError](src/AmazonGamelift/Errors/UpdateFleetCapacityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateFleetPortSettings(UpdateFleetPortSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Updates permissions that allow inbound traffic to connect to game sessions in the fleet. To update settings, specify the fleet ID to be updated and specify the changes to be made. List the permissions you want to add in InboundPermissionAuthorizations, and permissions you want to remove in InboundPermissionRevocations. Permissions to be removed must match existing fleet permissions. If successful, the fleet identifiers for the updated fleet are returned. For fleets with remote locations, port setting updates can take time to propagate across all locations. You can check the status of updates in each location by calling DescribeFleetPortSettings with a location name. Learn more Setting up Amazon GameLift Servers fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateFleetPortSettings(new UpdateFleetPortSettingsRequest
    {
        XAmzTarget = XAmzTargetUpdateFleetPortSettings.GameLiftUpdateFleetPortSettings,
    });
}
catch (ApiException<UpdateFleetPortSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFleetPortSettingsRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateFleetPortSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateFleetPortSettingsError](src/AmazonGamelift/Errors/UpdateFleetPortSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGameServer(UpdateGameServerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Updates information about a registered game server to help Amazon GameLift Servers FleetIQ track game server availability. This operation is called by a game server process that is running on an instance in a game server group. Use this operation to update the following types of game server information. You can make all three types of updates in the same request: To update the game server's utilization status from AVAILABLE (when the game server is available to be claimed) to UTILIZED (when the game server is currently hosting games). Identify the game server and game server group and specify the new utilization status. You can't change the status from UTILIZED to AVAILABLE . To report health status, identify the game server and game server group and set health check to HEALTHY. If a game server does not report health status for a certain length of time, the game server is no longer considered healthy. As a result, it will be eventually deregistered from the game server group to avoid affecting utilization metrics. The best practice is to report health every 60 seconds. To change game server metadata, provide updated game

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateGameServer(new UpdateGameServerRequest
    {
        XAmzTarget = XAmzTargetUpdateGameServer.GameLiftUpdateGameServer,
    });
}
catch (ApiException<UpdateGameServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGameServerRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateGameServerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateGameServerError](src/AmazonGamelift/Errors/UpdateGameServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGameServerGroup(UpdateGameServerGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Updates Amazon GameLift Servers FleetIQ-specific properties for a game server group. Many Auto Scaling group properties are updated on the Auto Scaling group directly, including the launch template, Auto Scaling policies, and maximum/minimum/desired instance counts. To update the game server group, specify the game server group ID and provide the updated values. Before applying the updates, the new values are validated to ensure that Amazon GameLift Servers FleetIQ can continue to perform instance balancing activity. If successful, a GameServerGroup object is returned. Target tracking Auto Scaling policies on the Auto Scaling group cannot be updated through the Amazon Web Services Management Console. Instead, use the Amazon Elastic Compute Cloud Auto Scaling PutScalingPolicy API action to update these policies. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateGameServerGroup(new UpdateGameServerGroupRequest
    {
        XAmzTarget = XAmzTargetUpdateGameServerGroup.GameLiftUpdateGameServerGroup,
    });
}
catch (ApiException<UpdateGameServerGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGameServerGroupRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateGameServerGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateGameServerGroupError](src/AmazonGamelift/Errors/UpdateGameServerGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGameSession(UpdateGameSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Updates the mutable properties of a game session. To update a game session, specify the game session ID and the values you want to change. If successful, the updated GameSession object is returned. All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateGameSession(new UpdateGameSessionRequest
    {
        XAmzTarget = XAmzTargetUpdateGameSession.GameLiftUpdateGameSession,
    });
}
catch (ApiException<UpdateGameSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGameSessionRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateGameSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateGameSessionError](src/AmazonGamelift/Errors/UpdateGameSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGameSessionQueue(UpdateGameSessionQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Updates the configuration of a game session queue, which determines how the queue processes new game session requests. To update settings, specify the queue name to be updated and provide the new settings. When updating destinations, provide a complete list of destinations. Learn more Using Multi-Region Queues

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateGameSessionQueue(new UpdateGameSessionQueueRequest
    {
        XAmzTarget = XAmzTargetUpdateGameSessionQueue.GameLiftUpdateGameSessionQueue,
    });
}
catch (ApiException<UpdateGameSessionQueueError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGameSessionQueueRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateGameSessionQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateGameSessionQueueError](src/AmazonGamelift/Errors/UpdateGameSessionQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateMatchmakingConfiguration(UpdateMatchmakingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Updates settings for a FlexMatch matchmaking configuration. These changes affect all matches and game sessions that are created after the update. To update settings, specify the configuration name to be updated and provide the new settings. Learn more Design a FlexMatch matchmaker

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateMatchmakingConfiguration(new UpdateMatchmakingConfigurationRequest
    {
        XAmzTarget = XAmzTargetUpdateMatchmakingConfiguration.GameLiftUpdateMatchmakingConfiguration,
    });
}
catch (ApiException<UpdateMatchmakingConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMatchmakingConfigurationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateMatchmakingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateMatchmakingConfigurationError](src/AmazonGamelift/Errors/UpdateMatchmakingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRuntimeConfiguration(UpdateRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Updates the runtime configuration for the specified fleet. The runtime configuration tells Amazon GameLift Servers how to launch server processes on computes in managed EC2 and Anywhere fleets. You can update a fleet's runtime configuration at any time after the fleet is created; it does not need to be in ACTIVE status. To update runtime configuration, specify the fleet ID and provide a RuntimeConfiguration with an updated set of server process configurations. If successful, the fleet's runtime configuration settings are updated. Fleet computes that run game server processes regularly check for and receive updated runtime configurations. The computes immediately take action to comply with the new configuration by launching new server processes or by not replacing existing processes when they shut down. Updating a fleet's runtime configuration never affects existing server processes. Learn more Setting up Amazon GameLift Servers fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateRuntimeConfiguration(new UpdateRuntimeConfigurationRequest
    {
        XAmzTarget = XAmzTargetUpdateRuntimeConfiguration.GameLiftUpdateRuntimeConfiguration,
    });
}
catch (ApiException<UpdateRuntimeConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRuntimeConfigurationRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateRuntimeConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateRuntimeConfigurationError](src/AmazonGamelift/Errors/UpdateRuntimeConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateScript(UpdateScriptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Updates Realtime script metadata and content. To update script metadata, specify the script ID and provide updated name and/or version values. To update script content, provide an updated zip file by pointing to either a local file or an Amazon S3 bucket location. You can use either method regardless of how the original script was uploaded. Use the Version parameter to track updates to the script. If the call is successful, the updated metadata is stored in the script record and a revised script is uploaded to the Amazon GameLift Servers service. Once the script is updated and acquired by a fleet instance, the new version is used for all new game sessions. Learn more Amazon GameLift Servers Amazon GameLift Servers Realtime Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.UpdateScript(new UpdateScriptRequest
    {
        XAmzTarget = XAmzTargetUpdateScript.GameLiftUpdateScript,
    });
}
catch (ApiException<UpdateScriptError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScriptRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/UpdateScriptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateScriptError](src/AmazonGamelift/Errors/UpdateScriptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ValidateMatchmakingRuleSet(ValidateMatchmakingRuleSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Validates the syntax of a matchmaking rule or rule set. This operation checks that the rule set is using syntactically correct JSON and that it conforms to allowed property expressions. To validate syntax, provide a rule set JSON string. Learn more Build a rule set

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonGameliftApi.ValidateMatchmakingRuleSet(new ValidateMatchmakingRuleSetRequest
    {
        XAmzTarget = XAmzTargetValidateMatchmakingRuleSet.GameLiftValidateMatchmakingRuleSet,
    });
}
catch (ApiException<ValidateMatchmakingRuleSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidateMatchmakingRuleSetRequest](src/AmazonGamelift/Requests/AmazonGameliftApi/ValidateMatchmakingRuleSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ValidateMatchmakingRuleSetError](src/AmazonGamelift/Errors/ValidateMatchmakingRuleSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Applications

> Source: [Applications](src/AmazonGamelift/Api/Applications.cs)

<details>
<summary><code>Task&lt;CreateApplicationOutput&gt; CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an application resource in Amazon GameLift Streams, which specifies the application content you want to stream, such as a game build or other software, and configures the settings to run it. Before you create an application, upload your application content files to an Amazon Simple Storage Service (Amazon S3) bucket. For more information, see Getting Started in the Amazon GameLift Streams Developer Guide. Make sure that your files in the Amazon S3 bucket are the correct version you want to use. If you change the files at a later time, you will need to create a new Amazon GameLift Streams application. Creating an application is the only time Amazon GameLift Streams accesses your Amazon S3 bucket. After the application reaches READY status, you can delete the original files from your Amazon S3 bucket without affecting the application. If the request is successful, Amazon GameLift Streams begins to create an application and sets the status to INITIALIZED. When an application reaches READY status, you can use the application to set up stream groups and start streams. To track application status, call GetApplication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.CreateApplication(new CreateApplicationRequest());
    // TODO: Handle 'response' of type CreateApplicationOutput
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationRequest](src/AmazonGamelift/Requests/Applications/CreateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateApplicationOutput](src/AmazonGamelift/Models/CreateApplicationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonGamelift/Errors/CreateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes an Amazon GameLift Streams application resource. This also deletes the application content files stored with Amazon GameLift Streams. However, this does not delete the original files that you uploaded to your Amazon S3 bucket; you can delete these any time after Amazon GameLift Streams creates an application, which is the only time Amazon GameLift Streams accesses your Amazon S3 bucket. You can only delete an application that meets the following conditions: The application is in READY or ERROR status. You cannot delete an application that's in PROCESSING or INITIALIZED status. The application is not the default application of any stream groups. You must first delete the stream group by using DeleteStreamGroup. The application is not linked to any stream groups. You must first unlink the stream group by using DisassociateApplications. An application is not streaming in any ongoing stream session. You must wait until the client ends the stream session or call TerminateStreamSession to end the stream. If any active stream groups exist for this application, this request returns a ValidationException.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.DeleteApplication(new DeleteApplicationRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationRequest](src/AmazonGamelift/Requests/Applications/DeleteApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonGamelift/Errors/DeleteApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetApplicationOutput&gt; GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves properties for an Amazon GameLift Streams application resource. Specify the ID of the application that you want to retrieve. If the operation is successful, it returns properties for the requested application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApplication(new GetApplicationRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetApplicationOutput
}
catch (ApiException<GetApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationRequest](src/AmazonGamelift/Requests/Applications/GetApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetApplicationOutput](src/AmazonGamelift/Models/GetApplicationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetApplicationError](src/AmazonGamelift/Errors/GetApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApplicationsOutput&gt; ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of all Amazon GameLift Streams applications that are associated with the Amazon Web Services account in use. This operation returns applications in all statuses, in no particular order. You can paginate the results as needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListApplications(new ListApplicationsRequest());
    // TODO: Handle 'response' of type ListApplicationsOutput
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsRequest](src/AmazonGamelift/Requests/Applications/ListApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApplicationsOutput](src/AmazonGamelift/Models/ListApplicationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonGamelift/Errors/ListApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateApplicationOutput&gt; UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the mutable configuration settings for a Amazon GameLift Streams application resource. You can change the Description, ApplicationLogOutputUri, and ApplicationLogPaths. To update application settings, specify the application ID and provide the new values. If the operation is successful, it returns the complete updated set of settings for the application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.UpdateApplication(new UpdateApplicationRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateApplicationOutput
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationRequest](src/AmazonGamelift/Requests/Applications/UpdateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateApplicationOutput](src/AmazonGamelift/Models/UpdateApplicationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonGamelift/Errors/UpdateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ContainerFleetApi

> Source: [ContainerFleetApi](src/AmazonGamelift/Api/ContainerFleetApi.cs)

<details>
<summary><code>Task CreateContainerFleet(CreateContainerFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Creates a managed fleet of Amazon Elastic Compute Cloud (Amazon EC2) instances to host your containerized game servers. Use this operation to define how to deploy a container architecture onto each fleet instance and configure fleet settings. You can create a container fleet in any Amazon Web Services Regions that Amazon GameLift Servers supports for multi-location fleets. A container fleet can be deployed to a single location or multiple locations. Container fleets are deployed with Amazon Linux 2023 as the instance operating system. Define the fleet's container architecture using container group definitions. Each fleet can have one of the following container group types: The game server container group runs your game server build and dependent software. Amazon GameLift Servers deploys one or more replicas of this container group to each fleet instance. The number of replicas depends on the computing capabilities of the fleet instance in use. An optional per-instance container group might be used to run other software that only needs to run once per instance, such as background services, logging, or test processes. One per-i

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerFleetApi.CreateContainerFleet(new CreateContainerFleetRequest
    {
        XAmzTarget = XAmzTargetAmazonGameLiftContainerFleetApi.GameLiftCreateContainerFleet,
    });
}
catch (ApiException<CreateContainerFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateContainerFleetRequest](src/AmazonGamelift/Requests/ContainerFleetApi/CreateContainerFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateContainerFleetError](src/AmazonGamelift/Errors/CreateContainerFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteContainerFleet(DeleteContainerFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Deletes all resources and information related to a container fleet and shuts down currently running fleet instances, including those in remote locations. The container fleet must be in ACTIVE status to be deleted. To delete a fleet, specify the fleet ID to be terminated. During the deletion process, the fleet status is changed to DELETING. Learn more Setting up Amazon GameLift Servers Fleets

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerFleetApi.DeleteContainerFleet(new DeleteContainerFleetRequest
    {
        XAmzTarget = XAmzTargetDeleteContainerFleet.GameLiftDeleteContainerFleet,
    });
}
catch (ApiException<DeleteContainerFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContainerFleetRequest](src/AmazonGamelift/Requests/ContainerFleetApi/DeleteContainerFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteContainerFleetError](src/AmazonGamelift/Errors/DeleteContainerFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeContainerFleet(DescribeContainerFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Retrieves the properties for a container fleet. When requesting attributes for multiple fleets, use the pagination parameters to retrieve results as a set of sequential pages. Request options Get container fleet properties for a single fleet. Provide either the fleet ID or ARN value. Results If successful, a ContainerFleet object is returned. This object includes the fleet properties, including information about the most recent deployment. Some API operations limit the number of fleet IDs that are allowed in one request. If a request exceeds this limit, the request fails and the error message contains the maximum allowed number.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerFleetApi.DescribeContainerFleet(new DescribeContainerFleetRequest
    {
        XAmzTarget = XAmzTargetDescribeContainerFleet.GameLiftDescribeContainerFleet,
    });
}
catch (ApiException<DescribeContainerFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeContainerFleetRequest](src/AmazonGamelift/Requests/ContainerFleetApi/DescribeContainerFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeContainerFleetError](src/AmazonGamelift/Errors/DescribeContainerFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListContainerFleets(ListContainerFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Retrieves a collection of container fleet resources in an Amazon Web Services Region. For fleets that have multiple locations, this operation retrieves fleets based on their home Region only. Request options Get a list of all fleets. Call this operation without specifying a container group definition. Get a list of fleets filtered by container group definition. Provide the container group definition name or ARN value. To get a list of all Amazon GameLift Servers Realtime fleets with a specific configuration script, provide the script ID. Use the pagination parameters to retrieve results as a set of sequential pages. If successful, this operation returns a collection of container fleets that match the request parameters. A NextToken value is also returned if there are more result pages to retrieve. Fleet IDs are returned in no particular order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerFleetApi.ListContainerFleets(new ListContainerFleetsRequest
    {
        XAmzTarget = XAmzTargetListContainerFleets.GameLiftListContainerFleets,
    });
}
catch (ApiException<ListContainerFleetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContainerFleetsRequest](src/AmazonGamelift/Requests/ContainerFleetApi/ListContainerFleetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListContainerFleetsError](src/AmazonGamelift/Errors/ListContainerFleetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateContainerFleet(UpdateContainerFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Updates the properties of a managed container fleet. Depending on the properties being updated, this operation might initiate a fleet deployment. You can track deployments for a fleet using https://docs.aws.amazon.com/gamelift/latest/apireference/API_DescribeFleetDeployment.html. A managed fleet's runtime environment, which depends on the fleet's Amazon Machine Image (AMI) version, can't be updated. You must create a new fleet. As a best practice, we recommend replacing your managed fleets every 30 days to maintain a secure and up-to-date runtime environment for your hosted game servers. For guidance, see Security best practices for Amazon GameLift Servers. Request options As with CreateContainerFleet, many fleet properties use common defaults or are calculated based on the fleet's container group definitions. Update fleet properties that result in a fleet deployment. Include only those properties that you want to change. Specify deployment configuration settings. Update fleet properties that don't result in a fleet deployment. Include only those properties that you want to change. Changes to the following properties initiate

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerFleetApi.UpdateContainerFleet(new UpdateContainerFleetRequest
    {
        XAmzTarget = XAmzTargetUpdateContainerFleet.GameLiftUpdateContainerFleet,
    });
}
catch (ApiException<UpdateContainerFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContainerFleetRequest](src/AmazonGamelift/Requests/ContainerFleetApi/UpdateContainerFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateContainerFleetError](src/AmazonGamelift/Errors/UpdateContainerFleetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ContainerGroupDefinitionApi

> Source: [ContainerGroupDefinitionApi](src/AmazonGamelift/Api/ContainerGroupDefinitionApi.cs)

<details>
<summary><code>Task CreateContainerGroupDefinition(CreateContainerGroupDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Creates a ContainerGroupDefinition that describes a set of containers for hosting your game server with Amazon GameLift Servers managed containers hosting. An Amazon GameLift Servers container group is similar to a container task or pod. Use container group definitions when you create a container fleet with CreateContainerFleet. A container group definition determines how Amazon GameLift Servers deploys your containers to each instance in a container fleet. You can maintain multiple versions of a container group definition. There are two types of container groups: A game server container group has the containers that run your game server application and supporting software. A game server container group can have these container types: Game server container. This container runs your game server. You can define one game server container in a game server container group. Support container. This container runs software in parallel with your game server. You can define up to 8 support containers in a game server group. When building a game server container group definition, you can choose to bundle your game server executable and

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerGroupDefinitionApi.CreateContainerGroupDefinition(new CreateContainerGroupDefinitionRequest
    {
        XAmzTarget = XAmzTargetAmazonGameLiftContainerGroupDefinitionApi.GameLiftCreateContainerGroupDefinition,
    });
}
catch (ApiException<CreateContainerGroupDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateContainerGroupDefinitionRequest](src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/CreateContainerGroupDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateContainerGroupDefinitionError](src/AmazonGamelift/Errors/CreateContainerGroupDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteContainerGroupDefinition(DeleteContainerGroupDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Request options: Deletes a container group definition. Delete an entire container group definition, including all versions. Specify the container group definition name, or use an ARN value without the version number. Delete a particular version. Specify the container group definition name and a version number, or use an ARN value that includes the version number. Keep the newest versions and delete all older versions. Specify the container group definition name and the number of versions to retain. For example, set VersionCountToRetain to 5 to delete all but the five most recent versions. Result If successful, Amazon GameLift Servers removes the container group definition versions that you request deletion for. This request will fail for any requested versions if the following is true: If the version is being used in an active fleet If the version is being deployed to a fleet in a deployment that's currently in progress. If the version is designated as a rollback definition in a fleet deployment that's currently in progress. Learn more Manage a container group definition

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerGroupDefinitionApi.DeleteContainerGroupDefinition(new DeleteContainerGroupDefinitionRequest
    {
        XAmzTarget = XAmzTargetDeleteContainerGroupDefinition.GameLiftDeleteContainerGroupDefinition,
    });
}
catch (ApiException<DeleteContainerGroupDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContainerGroupDefinitionRequest](src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/DeleteContainerGroupDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteContainerGroupDefinitionError](src/AmazonGamelift/Errors/DeleteContainerGroupDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeContainerGroupDefinition(DescribeContainerGroupDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Retrieves the properties of a container group definition, including all container definitions in the group. Request options: Retrieve the latest version of a container group definition. Specify the container group definition name only, or use an ARN value without a version number. Retrieve a particular version. Specify the container group definition name and a version number, or use an ARN value that includes the version number. Results: If successful, this operation returns the complete properties of a container group definition version. Learn more Manage a container group definition

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerGroupDefinitionApi.DescribeContainerGroupDefinition(
        new DescribeContainerGroupDefinitionRequest
        {
            XAmzTarget = XAmzTargetDescribeContainerGroupDefinition.GameLiftDescribeContainerGroupDefinition,
        });
}
catch (ApiException<DescribeContainerGroupDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeContainerGroupDefinitionRequest](src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/DescribeContainerGroupDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeContainerGroupDefinitionError](src/AmazonGamelift/Errors/DescribeContainerGroupDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListContainerGroupDefinitions(ListContainerGroupDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Retrieves container group definitions for the Amazon Web Services account and Amazon Web Services Region. Use the pagination parameters to retrieve results in a set of sequential pages. This operation returns only the latest version of each definition. To retrieve all versions of a container group definition, use ListContainerGroupDefinitionVersions. Request options: Retrieve the most recent versions of all container group definitions. Retrieve the most recent versions of all container group definitions, filtered by type. Specify the container group type to filter on. Results: If successful, this operation returns the complete properties of a set of container group definition versions that match the request. This operation returns the list of container group definitions in no particular order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerGroupDefinitionApi.ListContainerGroupDefinitions(new ListContainerGroupDefinitionsRequest
    {
        XAmzTarget = XAmzTargetListContainerGroupDefinitions.GameLiftListContainerGroupDefinitions,
    });
}
catch (ApiException<ListContainerGroupDefinitionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContainerGroupDefinitionsRequest](src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/ListContainerGroupDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListContainerGroupDefinitionsError](src/AmazonGamelift/Errors/ListContainerGroupDefinitionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateContainerGroupDefinition(UpdateContainerGroupDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Updates properties in an existing container group definition. This operation doesn't replace the definition. Instead, it creates a new version of the definition and saves it separately. You can access all versions that you choose to retain. The only property you can't update is the container group type. Request options: Update based on the latest version of the container group definition. Specify the container group definition name only, or use an ARN value without a version number. Provide updated values for the properties that you want to change only. All other values remain the same as the latest version. Update based on a specific version of the container group definition. Specify the container group definition name and a source version number, or use an ARN value with a version number. Provide updated values for the properties that you want to change only. All other values remain the same as the source version. Change a game server container definition. Provide a complete set of container definitions, including the updated definition. Add or change a support container definition. Provide a complete set of container defin

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerGroupDefinitionApi.UpdateContainerGroupDefinition(new UpdateContainerGroupDefinitionRequest
    {
        XAmzTarget = XAmzTargetUpdateContainerGroupDefinition.GameLiftUpdateContainerGroupDefinition,
    });
}
catch (ApiException<UpdateContainerGroupDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContainerGroupDefinitionRequest](src/AmazonGamelift/Requests/ContainerGroupDefinitionApi/UpdateContainerGroupDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateContainerGroupDefinitionError](src/AmazonGamelift/Errors/UpdateContainerGroupDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonGamelift/Api/Operations.cs)

<details>
<summary><code>Task&lt;AddStreamGroupLocationsOutput&gt; AddStreamGroupLocations(AddStreamGroupLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add locations that can host stream sessions. To add a location, the stream group must be in ACTIVE status. You configure locations and their corresponding capacity for each stream group. Creating a stream group in a location that's nearest to your end users can help minimize latency and improve quality. This operation provisions stream capacity at the specified locations. By default, all locations have 1 or 2 capacity, depending on the stream class option: 2 for 'High' and 1 for 'Ultra' and 'Win2022'. This operation also copies the content files of all associated applications to an internal S3 bucket at each location. This allows Amazon GameLift Streams to host performant stream sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AddStreamGroupLocations(new AddStreamGroupLocationsRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type AddStreamGroupLocationsOutput
}
catch (ApiException<AddStreamGroupLocationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddStreamGroupLocationsRequest](src/AmazonGamelift/Requests/Operations/AddStreamGroupLocationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddStreamGroupLocationsOutput](src/AmazonGamelift/Models/AddStreamGroupLocationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[AddStreamGroupLocationsError](src/AmazonGamelift/Errors/AddStreamGroupLocationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssociateApplicationsOutput&gt; AssociateApplications(AssociateApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

When you associate, or link, an application with a stream group, then Amazon GameLift Streams can launch the application using the stream group's allocated compute resources. The stream group must be in ACTIVE status. You can reverse this action by using DisassociateApplications. If a stream group does not already have a linked application, Amazon GameLift Streams will automatically assign the first application provided in ApplicationIdentifiers as the default.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateApplications(new AssociateApplicationsRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type AssociateApplicationsOutput
}
catch (ApiException<AssociateApplicationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateApplicationsRequest](src/AmazonGamelift/Requests/Operations/AssociateApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateApplicationsOutput](src/AmazonGamelift/Models/AssociateApplicationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[AssociateApplicationsError](src/AmazonGamelift/Errors/AssociateApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ClaimGameServer2(ClaimGameServer2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Locates an available game server and temporarily reserves it to host gameplay and players. This operation is called from a game client or client service (such as a matchmaker) to request hosting resources for a new game session. In response, Amazon GameLift Servers FleetIQ locates an available game server, places it in CLAIMED status for 60 seconds, and returns connection information that players can use to connect to the game server. To claim a game server, identify a game server group. You can also specify a game server ID, although this approach bypasses Amazon GameLift Servers FleetIQ placement optimization. Optionally, include game data to pass to the game server at the start of a game session, such as a game map or player information. Add filter options to further restrict how a game server is chosen, such as only allowing game servers on ACTIVE instances to be claimed. When a game server is successfully claimed, connection information is returned. A claimed game server's utilization status remains AVAILABLE while the claim status is set to CLAIMED for up to 60 seconds. This time period gives the game server time to

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ClaimGameServer2(new ClaimGameServer2Request
    {
        XAmzTarget = XAmzTargetClaimGameServer.GameLiftClaimGameServer,
    });
}
catch (ApiException<ClaimGameServer2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ClaimGameServer2Request](src/AmazonGamelift/Requests/Operations/ClaimGameServer2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ClaimGameServer2Error](src/AmazonGamelift/Errors/ClaimGameServer2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateStreamSessionAdminShellOutput&gt; CreateStreamSessionAdminShell(CreateStreamSessionAdminShellRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an administrative terminal session with full access to the live runtime environment of the Amazon GameLift Streams stream session. Use the returned credentials (SessionId, StreamUrl and TokenValue) with the Amazon Web Services Systems Manager Session Manager plugin for the CLI to access the terminal session. The stream session must be in one of the following statuses: ACTIVE, CONNECTED, PENDING_CLIENT_RECONNECTION, or RECONNECTING. The StreamUrl is valid for 60 seconds. After it expires, call this operation again to get a new URL. The returned credentials grant full access to the live runtime environment of the Amazon GameLift Streams stream session. The operator who connects to the terminal session has the same level of access that your Amazon GameLift Streams applications have, including potentially user input, screen images, and application data files. Grant permissions to call this operation only to trusted IAM identities that require live runtime environment access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateStreamSessionAdminShell(new CreateStreamSessionAdminShellRequest
    {
        Identifier = "some example string",
        StreamSessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateStreamSessionAdminShellOutput
}
catch (ApiException<CreateStreamSessionAdminShellError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStreamSessionAdminShellRequest](src/AmazonGamelift/Requests/Operations/CreateStreamSessionAdminShellRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStreamSessionAdminShellOutput](src/AmazonGamelift/Models/CreateStreamSessionAdminShellOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateStreamSessionAdminShellError](src/AmazonGamelift/Errors/CreateStreamSessionAdminShellError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateStreamSessionConnectionOutput&gt; CreateStreamSessionConnection(CreateStreamSessionConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables clients to reconnect to a stream session while preserving all session state and data in the disconnected session. This reconnection process can be initiated when a stream session is in either PENDING_CLIENT_RECONNECTION or ACTIVE status. The process works as follows: Initial disconnect: When a client disconnects or loses connection, the stream session transitions from CONNECTED to PENDING_CLIENT_RECONNECTION Reconnection time window: Clients have ConnectionTimeoutSeconds (defined in StartStreamSession) to reconnect before session termination Your backend server must call CreateStreamSessionConnection to initiate reconnection Session transitions to RECONNECTING status Reconnection completion: On successful CreateStreamSessionConnection, session status changes to ACTIVE Provide the new connection information to the requesting client Client must establish connection within ConnectionTimeoutSeconds Session terminates automatically if client fails to connect in time For more information about the stream session lifecycle, see Stream sessions in the Amazon GameLift Streams Developer Guide. To begin re-connecting to an existing stream session, specify the stream group ID and strea

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateStreamSessionConnection(new CreateStreamSessionConnectionRequest
    {
        Identifier = "some example string",
        StreamSessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateStreamSessionConnectionOutput
}
catch (ApiException<CreateStreamSessionConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStreamSessionConnectionRequest](src/AmazonGamelift/Requests/Operations/CreateStreamSessionConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStreamSessionConnectionOutput](src/AmazonGamelift/Models/CreateStreamSessionConnectionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateStreamSessionConnectionError](src/AmazonGamelift/Errors/CreateStreamSessionConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeContainerGroupPortMappings(DescribeContainerGroupPortMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Retrieves the port mappings for a container group running on a container fleet. Port mappings show how container ports are mapped to connection ports on the fleet instance. Use this operation to find the connection port for a specific container on a fleet instance. Request options Get port mappings for a game server container group. Provide the fleet ID, set ContainerGroupType to GAME_SERVER, and specify the ComputeName for the game server container group. Get port mappings for a per-instance container group. Provide the fleet ID, set ContainerGroupType to PER_INSTANCE, and specify the InstanceId for the instance. Optionally filter results to a single container by providing a ContainerName. Results This operation returns the fleet ID, fleet ARN, location, container group definition ARN, container group type, compute name (for game server container groups), instance ID, and a list of ContainerGroupPortMapping objects. Each object contains the container name, runtime ID, and a list of port mappings that show how container ports map to connection ports on the instance. Learn more Connect to containers Create a container group de

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeContainerGroupPortMappings(new DescribeContainerGroupPortMappingsRequest
    {
        XAmzTarget = XAmzTargetDescribeContainerGroupPortMappings.GameLiftDescribeContainerGroupPortMappings,
    });
}
catch (ApiException<DescribeContainerGroupPortMappingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeContainerGroupPortMappingsRequest](src/AmazonGamelift/Requests/Operations/DescribeContainerGroupPortMappingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeContainerGroupPortMappingsError](src/AmazonGamelift/Errors/DescribeContainerGroupPortMappingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFleetDeployment(DescribeFleetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Retrieves information about a managed container fleet deployment. Request options Get information about the latest deployment for a specific fleet. Provide the fleet ID or ARN. Get information about a specific deployment. Provide the fleet ID or ARN and the deployment ID. Results If successful, a FleetDeployment object is returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeFleetDeployment(new DescribeFleetDeploymentRequest
    {
        XAmzTarget = XAmzTargetDescribeFleetDeployment.GameLiftDescribeFleetDeployment,
    });
}
catch (ApiException<DescribeFleetDeploymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetDeploymentRequest](src/AmazonGamelift/Requests/Operations/DescribeFleetDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetDeploymentError](src/AmazonGamelift/Errors/DescribeFleetDeploymentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateApplicationsOutput&gt; DisassociateApplications(DisassociateApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

When you disassociate, or unlink, an application from a stream group, you can no longer stream this application by using that stream group's allocated compute resources. Any streams in process will continue until they terminate, which helps avoid interrupting an end-user's stream. Amazon GameLift Streams will not initiate new streams in the stream group using the disassociated application. The disassociate action does not affect the stream capacity of a stream group. To disassociate an application, the stream group must be in ACTIVE status. If you disassociate the default application, Amazon GameLift Streams will automatically choose a new default application from the remaining associated applications. To change which application is the default application, call UpdateStreamGroup and specify a new DefaultApplicationIdentifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisassociateApplications(new DisassociateApplicationsRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type DisassociateApplicationsOutput
}
catch (ApiException<DisassociateApplicationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateApplicationsRequest](src/AmazonGamelift/Requests/Operations/DisassociateApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateApplicationsOutput](src/AmazonGamelift/Models/DisassociateApplicationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DisassociateApplicationsError](src/AmazonGamelift/Errors/DisassociateApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ExportStreamSessionFiles(ExportStreamSessionFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Export the files that your application modifies or generates in a stream session, which can help you debug or verify your application. When your application runs, it generates output files such as logs, diagnostic information, crash dumps, save files, user data, screenshots, and so on. The files can be defined by the engine or frameworks that your application uses, or information that you've programmed your application to output. You can only call this action on a stream session that is in progress, specifically in one of the following statuses ACTIVE, CONNECTED, PENDING_CLIENT_RECONNECTION, and RECONNECTING. You must provide an Amazon Simple Storage Service (Amazon S3) bucket to store the files in. When the session ends, Amazon GameLift Streams produces a compressed folder that contains all of the files and directories that were modified or created by the application during the stream session. AWS uses your security credentials to authenticate and authorize access to your Amazon S3 bucket. Amazon GameLift Streams collects the following generated and modified files. Find them in the corresponding folders in the .zip archive. application/: The folder where your application or game i

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ExportStreamSessionFiles(new ExportStreamSessionFilesRequest
    {
        Identifier = "some example string",
        StreamSessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ExportStreamSessionFilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportStreamSessionFilesRequest](src/AmazonGamelift/Requests/Operations/ExportStreamSessionFilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ExportStreamSessionFilesError](src/AmazonGamelift/Errors/ExportStreamSessionFilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPlayerConnectionDetails(GetPlayerConnectionDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (server SDK 5.x or later), Container Retrieves connection details for game clients to connect to game sessions. Player gateway benefits: DDoS protection with negligible impact to latency. To enable player gateway on your fleet, set PlayerGatewayMode to ENABLED or REQUIRED when calling CreateFleet or CreateContainerFleet. How to use: After creating a game session and adding players, call this operation with the game session ID and player IDs. When player gateway is enabled, the response includes connection endpoints and player gateway tokens that your game clients can use to connect to the game session through player gateway. To learn more about player gateway integration, see DDoS protection with Amazon GameLift Servers player gateway. When player gateway is disabled or in locations where player gateway is not supported, this operation returns game server connection information without player gateway tokens, so that your game clients directly connect to the game server endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetPlayerConnectionDetails(new GetPlayerConnectionDetailsRequest
    {
        XAmzTarget = XAmzTargetGetPlayerConnectionDetails.GameLiftGetPlayerConnectionDetails,
    });
}
catch (ApiException<GetPlayerConnectionDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPlayerConnectionDetailsRequest](src/AmazonGamelift/Requests/Operations/GetPlayerConnectionDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetPlayerConnectionDetailsError](src/AmazonGamelift/Errors/GetPlayerConnectionDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApplicationShaderCachesOutput&gt; ListApplicationShaderCaches(ListApplicationShaderCachesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the shader caches associated with an Amazon GameLift Streams application. Each shader cache entry includes its status, associated stream groups, and size in bytes. Returns shader caches associated with the specified Amazon GameLift Streams application in all statuses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListApplicationShaderCaches(new ListApplicationShaderCachesRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type ListApplicationShaderCachesOutput
}
catch (ApiException<ListApplicationShaderCachesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationShaderCachesRequest](src/AmazonGamelift/Requests/Operations/ListApplicationShaderCachesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApplicationShaderCachesOutput](src/AmazonGamelift/Models/ListApplicationShaderCachesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListApplicationShaderCachesError](src/AmazonGamelift/Errors/ListApplicationShaderCachesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListContainerGroupDefinitionVersions(ListContainerGroupDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Retrieves all versions of a container group definition. Use the pagination parameters to retrieve results in a set of sequential pages. Request options: Get all versions of a specified container group definition. Specify the container group definition name or ARN value. (If the ARN value has a version number, it's ignored.) Results: If successful, this operation returns the complete properties of a set of container group definition versions that match the request. This operation returns the list of container group definitions in descending version order (latest first). Learn more Manage a container group definition

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListContainerGroupDefinitionVersions(new ListContainerGroupDefinitionVersionsRequest
    {
        XAmzTarget = XAmzTargetListContainerGroupDefinitionVersions.GameLiftListContainerGroupDefinitionVersions,
    });
}
catch (ApiException<ListContainerGroupDefinitionVersionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContainerGroupDefinitionVersionsRequest](src/AmazonGamelift/Requests/Operations/ListContainerGroupDefinitionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListContainerGroupDefinitionVersionsError](src/AmazonGamelift/Errors/ListContainerGroupDefinitionVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListFleetDeployments(ListFleetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: Container Retrieves a collection of container fleet deployments in an Amazon Web Services Region. Use the pagination parameters to retrieve results as a set of sequential pages. Request options Get a list of all deployments. Call this operation without specifying a fleet ID. Get a list of all deployments for a fleet. Specify the container fleet ID or ARN value. Results If successful, this operation returns a list of deployments that match the request parameters. A NextToken value is also returned if there are more result pages to retrieve. Deployments are returned starting with the latest.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListFleetDeployments(new ListFleetDeploymentsRequest
    {
        XAmzTarget = XAmzTargetListFleetDeployments.GameLiftListFleetDeployments,
    });
}
catch (ApiException<ListFleetDeploymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetDeploymentsRequest](src/AmazonGamelift/Requests/Operations/ListFleetDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListFleetDeploymentsError](src/AmazonGamelift/Errors/ListFleetDeploymentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; RemoveStreamGroupLocations(RemoveStreamGroupLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a set of remote locations from this stream group. To remove a location, the stream group must be in ACTIVE status. When you remove a location, Amazon GameLift Streams releases allocated compute resources in that location. Stream sessions can no longer start from removed locations in a stream group. Amazon GameLift Streams also deletes the content files of all associated applications that were in Amazon GameLift Streams's internal Amazon S3 bucket at this location. You cannot remove the Amazon Web Services Region location where you initially created this stream group, known as the primary location. However, you can set the stream capacity to zero to avoid incurring costs for allocated compute resources in that location.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RemoveStreamGroupLocations(new RemoveStreamGroupLocationsRequest
    {
        Identifier = "some example string",
        Locations = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RemoveStreamGroupLocationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveStreamGroupLocationsRequest](src/AmazonGamelift/Requests/Operations/RemoveStreamGroupLocationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[RemoveStreamGroupLocationsError](src/AmazonGamelift/Errors/RemoveStreamGroupLocationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RequestUploadCredentials2(RequestUploadCredentials2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 Retrieves a fresh set of credentials for use when uploading a new set of game build files to Amazon GameLift Servers's Amazon S3. This is done as part of the build creation process; see CreateBuild. To request new credentials, specify the build ID as returned with an initial CreateBuild request. If successful, a new set of credentials are returned, along with the S3 storage location associated with the build ID. Learn more Create a Build with Files in S3 All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RequestUploadCredentials2(new RequestUploadCredentials2Request
    {
        XAmzTarget = XAmzTargetRequestUploadCredentials.GameLiftRequestUploadCredentials,
    });
}
catch (ApiException<RequestUploadCredentials2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RequestUploadCredentials2Request](src/AmazonGamelift/Requests/Operations/RequestUploadCredentials2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[RequestUploadCredentials2Error](src/AmazonGamelift/Errors/RequestUploadCredentials2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResolveAlias2(ResolveAlias2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Attempts to retrieve a fleet ID that is associated with an alias. Specify a unique alias identifier. If the alias has a SIMPLE routing strategy, Amazon GameLift Servers returns a fleet ID. If the alias has a TERMINAL routing strategy, the result is a TerminalRoutingStrategyException. Related actions All APIs by task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ResolveAlias2(new ResolveAlias2Request
    {
        XAmzTarget = XAmzTargetResolveAlias.GameLiftResolveAlias,
    });
}
catch (ApiException<ResolveAlias2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResolveAlias2Request](src/AmazonGamelift/Requests/Operations/ResolveAlias2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ResolveAlias2Error](src/AmazonGamelift/Errors/ResolveAlias2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResumeGameServerGroup2(ResumeGameServerGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Reinstates activity on a game server group after it has been suspended. A game server group might be suspended by the SuspendGameServerGroup operation, or it might be suspended involuntarily due to a configuration problem. In the second case, you can manually resume activity on the group once the configuration problem has been resolved. Refer to the game server group status and status reason for more information on why group activity is suspended. To resume activity, specify a game server group ARN and the type of activity to be resumed. If successful, a GameServerGroup object is returned showing that the resumed activity is no longer listed in SuspendedActions. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ResumeGameServerGroup2(new ResumeGameServerGroup2Request
    {
        XAmzTarget = XAmzTargetResumeGameServerGroup.GameLiftResumeGameServerGroup,
    });
}
catch (ApiException<ResumeGameServerGroup2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeGameServerGroup2Request](src/AmazonGamelift/Requests/Operations/ResumeGameServerGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ResumeGameServerGroup2Error](src/AmazonGamelift/Errors/ResumeGameServerGroup2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; RevokeStreamUrl(RevokeStreamUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes a stream URL so that it can no longer start new stream sessions. By default, stream sessions that are already running continue until they end on their own. To also end running sessions, set RevocationMode to REVOKE_AND_TERMINATE_SESSIONS. Revoking a stream URL is permanent. The status of the stream URL changes to REVOKED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RevokeStreamUrl(new RevokeStreamUrlRequest
    {
        Identifier = "some example string",
        StreamUrlIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RevokeStreamUrlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeStreamUrlRequest](src/AmazonGamelift/Requests/Operations/RevokeStreamUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[RevokeStreamUrlError](src/AmazonGamelift/Errors/RevokeStreamUrlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SuspendGameServerGroup2(SuspendGameServerGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2 (FleetIQ) Temporarily stops activity on a game server group without terminating instances or the game server group. You can restart activity by calling ResumeGameServerGroup. You can suspend the following activity: Instance type replacement - This activity evaluates the current game hosting viability of all Spot instance types that are defined for the game server group. It updates the Auto Scaling group to remove nonviable Spot Instance types, which have a higher chance of game server interruptions. It then balances capacity across the remaining viable Spot Instance types. When this activity is suspended, the Auto Scaling group continues with its current balance, regardless of viability. Instance protection, utilization metrics, and capacity scaling activities continue to be active. To suspend activity, specify a game server group ARN and the type of activity to be suspended. If successful, a GameServerGroup object is returned showing that the activity is listed in SuspendedActions. Learn more Amazon GameLift Servers FleetIQ Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SuspendGameServerGroup2(new SuspendGameServerGroup2Request
    {
        XAmzTarget = XAmzTargetSuspendGameServerGroup.GameLiftSuspendGameServerGroup,
    });
}
catch (ApiException<SuspendGameServerGroup2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuspendGameServerGroup2Request](src/AmazonGamelift/Requests/Operations/SuspendGameServerGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[SuspendGameServerGroup2Error](src/AmazonGamelift/Errors/SuspendGameServerGroup2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TerminateGameSession(TerminateGameSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API works with the following fleet types: EC2, Anywhere, Container Ends a game session that's currently in progress. Use this action to terminate any game session that isn't in ERROR status. Terminating a game session is the most efficient way to free up a server process when it's hosting a game session that's in a bad state or not ending properly. You can use this action to terminate a game session that's being hosted on any type of Amazon GameLift Servers fleet compute, including computes for managed EC2, managed container, and Anywhere fleets. The game server must be integrated with Amazon GameLift Servers server SDK 5.x or greater. Request options Request termination for a single game session. Provide the game session ID and the termination mode. There are two potential methods for terminating a game session: Initiate a graceful termination using the normal game session shutdown sequence. With this mode, the Amazon GameLift Servers service prompts the server process that's hosting the game session by calling the server SDK callback method OnProcessTerminate(). The callback implementation is part of the custom game server code. It might involve a variety of actions to grace

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TerminateGameSession(new TerminateGameSessionRequest
    {
        XAmzTarget = XAmzTargetTerminateGameSession.GameLiftTerminateGameSession,
    });
}
catch (ApiException<TerminateGameSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateGameSessionRequest](src/AmazonGamelift/Requests/Operations/TerminateGameSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[TerminateGameSessionError](src/AmazonGamelift/Errors/TerminateGameSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Streamgroups

> Source: [Streamgroups](src/AmazonGamelift/Api/Streamgroups.cs)

<details>
<summary><code>Task&lt;CreateStreamGroupOutput&gt; CreateStreamGroup(CreateStreamGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stream groups manage how Amazon GameLift Streams allocates resources and handles concurrent streams, allowing you to effectively manage capacity and costs. Within a stream group, you specify an application to stream, streaming locations and their capacity, and the stream class you want to use when streaming applications to your end-users. A stream class defines the hardware configuration of the compute resources that Amazon GameLift Streams will use when streaming, such as the CPU, GPU, and memory. Stream capacity represents the number of concurrent streams that can be active at a time. You set stream capacity per location, per stream group. The following capacity settings are available: Always-on capacity: This setting, if non-zero, indicates minimum streaming capacity which is allocated to you and is never released back to the service. You pay for this base level of capacity at all times, whether used or idle. Maximum capacity: This indicates the maximum capacity that the service can allocate for you. Newly created streams may take a few minutes to start. Capacity is released back to the service when idle. You pay for capacity that is allocated to you until it is released. Target

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamgroups.CreateStreamGroup(new CreateStreamGroupRequest());
    // TODO: Handle 'response' of type CreateStreamGroupOutput
}
catch (ApiException<CreateStreamGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStreamGroupRequest](src/AmazonGamelift/Requests/Streamgroups/CreateStreamGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStreamGroupOutput](src/AmazonGamelift/Models/CreateStreamGroupOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateStreamGroupError](src/AmazonGamelift/Errors/CreateStreamGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteStreamGroup(DeleteStreamGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes all compute resources and information related to a stream group. To delete a stream group, specify the unique stream group identifier. During the deletion process, the stream group's status is DELETING. This operation stops streams in progress and prevents new streams from starting. As a best practice, before deleting the stream group, call ListStreamSessions to check for streams in progress and take action to stop them. When you delete a stream group, any application associations referring to that stream group are automatically removed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamgroups.DeleteStreamGroup(new DeleteStreamGroupRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteStreamGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStreamGroupRequest](src/AmazonGamelift/Requests/Streamgroups/DeleteStreamGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[DeleteStreamGroupError](src/AmazonGamelift/Errors/DeleteStreamGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStreamGroupOutput&gt; GetStreamGroup(GetStreamGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves properties for a Amazon GameLift Streams stream group resource. Specify the ID of the stream group that you want to retrieve. If the operation is successful, it returns properties for the requested stream group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamgroups.GetStreamGroup(new GetStreamGroupRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetStreamGroupOutput
}
catch (ApiException<GetStreamGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamGroupRequest](src/AmazonGamelift/Requests/Streamgroups/GetStreamGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStreamGroupOutput](src/AmazonGamelift/Models/GetStreamGroupOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetStreamGroupError](src/AmazonGamelift/Errors/GetStreamGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStreamGroupsOutput&gt; ListStreamGroups(ListStreamGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of all Amazon GameLift Streams stream groups that are associated with the Amazon Web Services account in use. This operation returns stream groups in all statuses, in no particular order. You can paginate the results as needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamgroups.ListStreamGroups(new ListStreamGroupsRequest());
    // TODO: Handle 'response' of type ListStreamGroupsOutput
}
catch (ApiException<ListStreamGroupsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamGroupsRequest](src/AmazonGamelift/Requests/Streamgroups/ListStreamGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamGroupsOutput](src/AmazonGamelift/Models/ListStreamGroupsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListStreamGroupsError](src/AmazonGamelift/Errors/ListStreamGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateStreamGroupOutput&gt; UpdateStreamGroup(UpdateStreamGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration settings for an Amazon GameLift Streams stream group resource. To update a stream group, it must be in ACTIVE status. You can change the description, the set of locations, and the requested capacity of a stream group per location. If you want to change the stream class, create a new stream group. Stream capacity represents the number of concurrent streams that can be active at a time. You set stream capacity per location, per stream group. The following capacity settings are available: Always-on capacity: This setting, if non-zero, indicates minimum streaming capacity which is allocated to you and is never released back to the service. You pay for this base level of capacity at all times, whether used or idle. Maximum capacity: This indicates the maximum capacity that the service can allocate for you. Newly created streams may take a few minutes to start. Capacity is released back to the service when idle. You pay for capacity that is allocated to you until it is released. Target-idle capacity: This indicates idle capacity which the service pre-allocates and holds for you in anticipation of future activity. This helps to insulate your users from capacity-a

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamgroups.UpdateStreamGroup(new UpdateStreamGroupRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateStreamGroupOutput
}
catch (ApiException<UpdateStreamGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStreamGroupRequest](src/AmazonGamelift/Requests/Streamgroups/UpdateStreamGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateStreamGroupOutput](src/AmazonGamelift/Models/UpdateStreamGroupOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[UpdateStreamGroupError](src/AmazonGamelift/Errors/UpdateStreamGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Streamsessions

> Source: [Streamsessions](src/AmazonGamelift/Api/Streamsessions.cs)

<details>
<summary><code>Task&lt;GetStreamSessionOutput&gt; GetStreamSession(GetStreamSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves properties for a Amazon GameLift Streams stream session resource. Specify the Amazon Resource Name (ARN) of the stream session that you want to retrieve and its stream group ARN. If the operation is successful, it returns properties for the requested resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamsessions.GetStreamSession(new GetStreamSessionRequest
    {
        Identifier = "some example string",
        StreamSessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetStreamSessionOutput
}
catch (ApiException<GetStreamSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamSessionRequest](src/AmazonGamelift/Requests/Streamsessions/GetStreamSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStreamSessionOutput](src/AmazonGamelift/Models/GetStreamSessionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetStreamSessionError](src/AmazonGamelift/Errors/GetStreamSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStreamSessionsOutput&gt; ListStreamSessions(ListStreamSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of Amazon GameLift Streams stream sessions that a stream group is hosting. To retrieve stream sessions, specify the stream group, and optionally filter by stream session status. You can paginate the results as needed. This operation returns the requested stream sessions in no particular order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamsessions.ListStreamSessions(new ListStreamSessionsRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type ListStreamSessionsOutput
}
catch (ApiException<ListStreamSessionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamSessionsRequest](src/AmazonGamelift/Requests/Streamsessions/ListStreamSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamSessionsOutput](src/AmazonGamelift/Models/ListStreamSessionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListStreamSessionsError](src/AmazonGamelift/Errors/ListStreamSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStreamSessionsByAccountOutput&gt; ListStreamSessionsByAccount(ListStreamSessionsByAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of Amazon GameLift Streams stream sessions that this user account has access to. In the returned list of stream sessions, the ExportFilesMetadata property only shows the Status value. To get the OutpurUri and StatusReason values, use GetStreamSession. We don't recommend using this operation to regularly check stream session statuses because it's costly. Instead, to check status updates for a specific stream session, use GetStreamSession.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamsessions.ListStreamSessionsByAccount(new ListStreamSessionsByAccountRequest());
    // TODO: Handle 'response' of type ListStreamSessionsByAccountOutput
}
catch (ApiException<ListStreamSessionsByAccountError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamSessionsByAccountRequest](src/AmazonGamelift/Requests/Streamsessions/ListStreamSessionsByAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamSessionsByAccountOutput](src/AmazonGamelift/Models/ListStreamSessionsByAccountOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListStreamSessionsByAccountError](src/AmazonGamelift/Errors/ListStreamSessionsByAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartStreamSessionOutput&gt; StartStreamSession(StartStreamSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action initiates a new stream session and outputs connection information that clients can use to access the stream. A stream session refers to an instance of a stream that Amazon GameLift Streams transmits from the server to the end-user. A stream session runs on a compute resource that a stream group has allocated. The start stream session process works as follows: Prerequisites: You must have a stream group in ACTIVE status You must have idle or on-demand capacity in a stream group in the location you want to stream from You must have at least one application associated to the stream group (use AssociateApplications if needed) Start stream request: Your backend server calls StartStreamSession to initiate connection Amazon GameLift Streams creates the stream session resource, assigns an Amazon Resource Name (ARN) value, and begins searching for available stream capacity to run the stream Session transitions to ACTIVATING status Placement completion: If Amazon GameLift Streams is successful in finding capacity for the stream, the stream session status changes to ACTIVE status and StartStreamSession returns stream connection information If Amazon GameLift Streams was not succes

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamsessions.StartStreamSession(new StartStreamSessionRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type StartStreamSessionOutput
}
catch (ApiException<StartStreamSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartStreamSessionRequest](src/AmazonGamelift/Requests/Streamsessions/StartStreamSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartStreamSessionOutput](src/AmazonGamelift/Models/StartStreamSessionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[StartStreamSessionError](src/AmazonGamelift/Errors/StartStreamSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TerminateStreamSession(TerminateStreamSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently terminates an active stream session. When called, the stream session status changes to TERMINATING. You can terminate a stream session in any status except ACTIVATING. If the stream session is in ACTIVATING status, an exception is thrown.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamsessions.TerminateStreamSession(new TerminateStreamSessionRequest
    {
        Identifier = "some example string",
        StreamSessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<TerminateStreamSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateStreamSessionRequest](src/AmazonGamelift/Requests/Streamsessions/TerminateStreamSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[TerminateStreamSessionError](src/AmazonGamelift/Errors/TerminateStreamSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Streamurls

> Source: [Streamurls](src/AmazonGamelift/Api/Streamurls.cs)

<details>
<summary><code>Task&lt;CreateStreamUrlOutput&gt; CreateStreamUrl(CreateStreamUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a stream URL that grants temporary access to a stream session in a web browser without requiring an Amazon Web Services account or client integration. You can use the stream URL to start a stream session up to the number of times set by UsageLimit, until it expires after UrlExpiresAfterMinutes. Each successful use starts a new stream session. To make the request idempotent, provide a ClientToken.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamurls.CreateStreamUrl(new CreateStreamUrlRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateStreamUrlOutput
}
catch (ApiException<CreateStreamUrlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStreamUrlRequest](src/AmazonGamelift/Requests/Streamurls/CreateStreamUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStreamUrlOutput](src/AmazonGamelift/Models/CreateStreamUrlOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[CreateStreamUrlError](src/AmazonGamelift/Errors/CreateStreamUrlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStreamUrlOutput&gt; GetStreamUrl(GetStreamUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves properties for a stream URL, including its current status, usage, and the stream sessions started through it. If you delete the stream group or application that backs the stream URL, this operation updates the status of the stream URL to REVOKED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamurls.GetStreamUrl(new GetStreamUrlRequest
    {
        Identifier = "some example string",
        StreamUrlIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetStreamUrlOutput
}
catch (ApiException<GetStreamUrlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamUrlRequest](src/AmazonGamelift/Requests/Streamurls/GetStreamUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStreamUrlOutput](src/AmazonGamelift/Models/GetStreamUrlOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[GetStreamUrlError](src/AmazonGamelift/Errors/GetStreamUrlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStreamUrlsOutput&gt; ListStreamUrls(ListStreamUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the stream URLs in the current Amazon Web Services Region for your Amazon Web Services account. You can filter the results by status or by stream group. Use the pagination parameters to retrieve results as a set of sequential pages. If you delete the stream group or application that backs a stream URL, this operation updates that stream URL's status to REVOKED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streamurls.ListStreamUrls(new ListStreamUrlsRequest());
    // TODO: Handle 'response' of type ListStreamUrlsOutput
}
catch (ApiException<ListStreamUrlsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamUrlsRequest](src/AmazonGamelift/Requests/Streamurls/ListStreamUrlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamUrlsOutput](src/AmazonGamelift/Models/ListStreamUrlsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGamelift/Core/Exceptions/ApiException.cs)&lt;[ListStreamUrlsError](src/AmazonGamelift/Errors/ListStreamUrlsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

