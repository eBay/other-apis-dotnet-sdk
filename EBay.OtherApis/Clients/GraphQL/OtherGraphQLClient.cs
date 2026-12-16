// Copyright 2026 eBay Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using EBay.OtherApis.Configuration;
using EBay.OtherApis.Generated.GraphQL;
using System.Text.Json;

namespace EBay.OtherApis.Clients.GraphQL;

public sealed class OtherGraphQLClient
{
    private readonly GraphQLExecutor _executor;
    private readonly DynamicGraphQLClient _dynamic;
    private readonly ITokenContext _tokenContext;

    internal OtherGraphQLClient(
        GraphQLExecutor executor,
        DynamicGraphQLClient dynamic,
        ITokenContext tokenContext)
        => (_executor, _dynamic, _tokenContext) = (executor, dynamic, tokenContext);

    public Task<IUser_User?> UserAsync(
        string? accessToken = null,
        CancellationToken ct = default)
        => _tokenContext.RunAsync(accessToken, async () =>
        {
            var result = await GraphQLInvocation.ExecuteAsync(() => _executor.ExecuteAsync(
                UserOperation.OperationName,
                UserOperation.Document,
                null,
                UserOperation.Parse,
                ct)).ConfigureAwait(false);
            GraphQLInvocation.EnsureNoErrors(result);
            return result.Data?.User;
        });

    public Task<JsonDocument> ExecuteRawUnsafeAsync(
        string query, object? variables = null, string? accessToken = null, CancellationToken ct = default)
        => _dynamic.ExecuteRawUnsafeAsync(query, variables, accessToken, ct);
}
