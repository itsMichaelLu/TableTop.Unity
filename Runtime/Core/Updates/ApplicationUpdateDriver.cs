using System;
using System.Collections.Generic;
using UnityEngine;

namespace TableTop.Unity.Core.Updates
{
    public sealed class ApplicationUpdateDriver : MonoBehaviour
    {
        private readonly List<IFrameUpdate> _frameUpdates
            = new List<IFrameUpdate>();

        private readonly List<IUnscaledFrameUpdate> _unscaledUpdates
            = new List<IUnscaledFrameUpdate>();

        private bool _isUpdating;

        public void Register(IFrameUpdate service)
        {
            if (service == null)
                throw new ArgumentNullException(nameof(service));

            EnsureNotUpdating();

            if (!_frameUpdates.Contains(service))
                _frameUpdates.Add(service);
        }

        public void Register(IUnscaledFrameUpdate service)
        {
            if (service == null)
                throw new ArgumentNullException(nameof(service));

            EnsureNotUpdating();

            if (!_unscaledUpdates.Contains(service))
                _unscaledUpdates.Add(service);
        }

        public void Unregister(IFrameUpdate service)
        {
            EnsureNotUpdating();

            _frameUpdates.Remove(service);
        }

        public void Unregister(IUnscaledFrameUpdate service)
        {
            EnsureNotUpdating();

            _unscaledUpdates.Remove(service);
        }

        public void Clear()
        {
            EnsureNotUpdating();

            _frameUpdates.Clear();
            _unscaledUpdates.Clear();
        }

        private void Update()
        {
            _isUpdating = true;

            try
            {
                for (var i = 0; i < _unscaledUpdates.Count; i++)
                {
                    _unscaledUpdates[i].TickUnscaled(
                        Time.unscaledDeltaTime);
                }

                for (var i = 0; i < _frameUpdates.Count; i++)
                {
                    _frameUpdates[i].Tick(Time.deltaTime);
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void EnsureNotUpdating()
        {
            if (_isUpdating)
            {
                throw new InvalidOperationException(
                    "Cannot modify update registrations " +
                    "during a frame update.");
            }
        }

        private void OnDestroy()
        {
            Clear();
        }
    }
}