using System;

namespace TableTop.Unity.Core.Diagnostics
{
    public interface IApplicationLogger
    {
        void Info(string message);

        void Warning(string message);

        void Error(string message);

        void Exception(Exception exception);
    }
}