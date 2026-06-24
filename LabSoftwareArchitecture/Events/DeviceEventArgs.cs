using System;

namespace LabSoftwareArchitecture.Events
{
    // ШАБЛОН: Observer (Аргументи події)
    public class DeviceEventArgs : EventArgs
    {
        public string Message { get; }
        public bool IsSuccess { get; }

        public DeviceEventArgs(string message, bool isSuccess)
        {
            Message = message;
            IsSuccess = isSuccess;
        }
    }
}