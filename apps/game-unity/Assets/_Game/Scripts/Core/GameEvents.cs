using System;
using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>
    /// Event bus for the grey-box slice. Plain C# events; listeners subscribe in OnEnable and
    /// unsubscribe in OnDisable. Each event also latches a "raised since reset" flag for smoke.
    /// </summary>
    [CreateAssetMenu(menuName = "Observatory/Game Events", fileName = "GameEvents")]
    public class GameEvents : ScriptableObject
    {
        public event Action SwitchFlipped;
        public event Action CircuitClosed;
        public event Action StairLightsOn;
        public event Action TonePlayed;
        public event Action SmokeSuccess;
        public event Action SmokeFailure;

        public bool SwitchFlippedRaised { get; private set; }
        public bool CircuitClosedRaised { get; private set; }
        public bool StairLightsOnRaised { get; private set; }
        public bool TonePlayedRaised { get; private set; }
        public bool SmokeSuccessRaised { get; private set; }
        public bool SmokeFailureRaised { get; private set; }

        public void RaiseSwitchFlipped() { SwitchFlippedRaised = true; SwitchFlipped?.Invoke(); }
        public void RaiseCircuitClosed() { CircuitClosedRaised = true; CircuitClosed?.Invoke(); }
        public void RaiseStairLightsOn() { StairLightsOnRaised = true; StairLightsOn?.Invoke(); }
        public void RaiseTonePlayed() { TonePlayedRaised = true; TonePlayed?.Invoke(); }
        public void RaiseSmokeSuccess() { SmokeSuccessRaised = true; SmokeSuccess?.Invoke(); }
        public void RaiseSmokeFailure() { SmokeFailureRaised = true; SmokeFailure?.Invoke(); }

        public void ResetLatches()
        {
            SwitchFlippedRaised = false;
            CircuitClosedRaised = false;
            StairLightsOnRaised = false;
            TonePlayedRaised = false;
            SmokeSuccessRaised = false;
            SmokeFailureRaised = false;
        }

        // Latches are runtime state; a ScriptableObject asset keeps them across Editor play sessions otherwise.
        void OnEnable() => ResetLatches();
    }
}
