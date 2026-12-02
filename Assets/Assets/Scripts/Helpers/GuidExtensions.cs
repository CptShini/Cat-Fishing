using System;
using UnityEngine;

namespace Assets.Scripts.Helpers
{
    public static class GuidExtensions
    {
        public static Guid TryParseGuid(this string id)
        {
            bool validGuid = Guid.TryParse(id, out Guid guid);
            if (validGuid) return guid;

            Debug.LogError($"Could not parse GUID '{id}'.");
            return Guid.Empty;
        }
    }
}