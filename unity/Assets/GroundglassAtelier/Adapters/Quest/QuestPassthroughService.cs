using System;
using GroundglassAtelier.Ports.View;
using UnityEngine;

namespace GroundglassAtelier.Adapters.Quest
{
    [DisallowMultipleComponent]
    public sealed class QuestPassthroughService : MonoBehaviour, IPassthroughService
    {
        [SerializeField] private QuestCompositorPassthroughDriver driver;

        public event Action<PassthroughStatus> StatusChanged;

        public PassthroughStatus Status { get; private set; } = new PassthroughStatus(
            PassthroughState.Unavailable,
            "Passthrough has not initialized.");

        private void Reset()
        {
            driver = GetComponent<QuestCompositorPassthroughDriver>();
        }

        private void Awake()
        {
            if (driver == null)
                driver = GetComponent<QuestCompositorPassthroughDriver>();
        }

        private void OnEnable()
        {
            if (driver == null)
            {
                Publish(new PassthroughStatus(PassthroughState.Unavailable, "No compositor passthrough driver is assigned."));
                return;
            }

            driver.StateChanged += OnDriverStateChanged;
            driver.RefreshAvailability();
            OnDriverStateChanged(driver.State, driver.Detail);
        }

        private void OnDisable()
        {
            if (driver != null)
                driver.StateChanged -= OnDriverStateChanged;
        }

        public bool TrySetEnabled(bool enabled, out string failureReason)
        {
            if (driver == null)
            {
                failureReason = "No compositor passthrough driver is assigned.";
                Publish(new PassthroughStatus(PassthroughState.Unavailable, failureReason));
                return false;
            }

            if (enabled)
                Publish(new PassthroughStatus(PassthroughState.Enabling, "Enabling Quest compositor passthrough."));

            var accepted = driver.TrySetEnabled(enabled, out failureReason);
            OnDriverStateChanged(driver.State, driver.Detail);
            return accepted;
        }

        private void OnDriverStateChanged(QuestPassthroughDriverState state, string detail)
        {
            PassthroughState mapped;
            switch (state)
            {
                case QuestPassthroughDriverState.Enabled:
                    mapped = PassthroughState.Enabled;
                    break;
                case QuestPassthroughDriverState.Available:
                    mapped = PassthroughState.Disabled;
                    break;
                case QuestPassthroughDriverState.Enabling:
                    mapped = PassthroughState.Enabling;
                    break;
                case QuestPassthroughDriverState.Faulted:
                    mapped = PassthroughState.Faulted;
                    break;
                default:
                    mapped = PassthroughState.Unavailable;
                    break;
            }

            Publish(new PassthroughStatus(mapped, detail));
        }

        private void Publish(PassthroughStatus status)
        {
            if (Status.State == status.State && string.Equals(Status.Reason, status.Reason, StringComparison.Ordinal))
                return;

            Status = status;
            var handler = StatusChanged;
            if (handler != null)
                handler(Status);
        }
    }
}
