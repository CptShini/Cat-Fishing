using Sentry.Unity;
using UnityEngine;

namespace Editor
{
    [CreateAssetMenu(fileName = "SentryCliOptionsConfiguration", menuName = "Sentry/SentryCliOptionsConfiguration")]
    public class CustomSentryCliOptions : SentryCliOptionsConfiguration
    {
        public override void Configure(SentryCliOptions cliOptions)
        {
            string token = LocalSecrets.Get("SENTRY_AUTH_TOKEN");
            Debug.Log($"[Sentry CI] Configure() called. BatchMode: {Application.isBatchMode}, Auth token available: {!string.IsNullOrWhiteSpace(token)}");

            if (!string.IsNullOrWhiteSpace(token))
                cliOptions.Auth = token;
            else
                Debug.LogError("[Sentry CI] SENTRY_AUTH_TOKEN was not available inside Unity.");
        }
    }
}