using System;
using UnityEngine;

namespace TableTop.Unity.Core.Diagnostics
{
    public sealed class UnityApplicationLogger
        : IApplicationLogger
    {
        public void Info(string message)
        {
            Debug.Log(message);
        }

        public void Warning(string message)
        {
            Debug.LogWarning(message);
        }

        public void Error(string message)
        {
            Debug.LogError(message);
        }

        public void Exception(Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}