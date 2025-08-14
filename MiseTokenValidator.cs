//------------------------------------------------------------------------------
// <copyright file="MiseTokenValidator.cs" company="Microsoft">
//     Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------

using System.Security.Claims;
using Microsoft.Identity.ServiceEssentials;
using Microsoft.IdentityModel.S2S.Configuration;

namespace MISEv2MinTests
{
    public class MiseTokenValidator
    {
        static readonly Lazy<MiseHost<MiseHttpContext>> s_miseHost = new Lazy<MiseHost<MiseHttpContext>>(SetupMise);

        public Action<string>? Logger { get; set; }

        static MiseTokenValidator()
        {
            // to avoid Microsoft.Identity.ServiceEssentials.Exceptions.MiseHostException: Direct instantiation of MiseHost or creating a MiseHost via MiseHostBuilder is deprecated.
            // Please use one of the methods described here: https://aka.ms/misev2/breaking-changes.
            CoreAppContextSwitches.EnableLegacyMiseHostCreationSwitch = true;
        }

        private static MiseHost<MiseHttpContext> SetupMise()
        {
            // Initialize SAL
            var aadAuthenticationOptions = new AadAuthenticationOptions
            {
                Instance = "https://login.microsoftonline.com/",
                TenantId = "common",
                ClientId = "abfa0a7c-a6b6-4736-8310-5855508787cd",
            };

            // fill audiences
            Array.ForEach(["abfa0a7c-a6b6-4736-8310-5855508787cd", "https://appservice.azure.com"], aadAuthenticationOptions.Audiences.Add);

            var s2sAuthenticationManager = S2SAuthenticationManagerFactory.Default.BuildS2SAuthenticationManager(aadAuthenticationOptions);
            return MiseBuilder.Create(new ApplicationInformationContainer(clientId: "abfa0a7c-a6b6-4736-8310-5855508787cd"))
                   .WithDefaultAuthentication(s2sAuthenticationManager)
                   .ConfigureDefaultModuleCollection(builder => { })
                   .WithLogger(MiseLogger.Instance)
                   .Build();
        }

        public async Task<ClaimsPrincipal?> AuthenticateTokenAsync(string jwtToken, CancellationToken cancellationToken = default)
        {
            var httpRequestData = new HttpRequestData();
            httpRequestData.Headers.Add("Authorization", $"Bearer {jwtToken}");
            var correlationId = System.Diagnostics.Trace.CorrelationManager.ActivityId;
            var context = new MiseHttpContext(httpRequestData) { CorrelationId = $"{(correlationId != Guid.Empty ? correlationId : Guid.NewGuid())}" };
            var miseResult = await s_miseHost.Value.HandleAsync(context, cancellationToken);
            if (!miseResult.Succeeded)
            {
                throw miseResult.Failure;
            }

            return new ClaimsPrincipal(miseResult.AuthenticationTicket.SubjectIdentity ?? miseResult.AuthenticationTicket.ActorIdentity);
        }
    }
}