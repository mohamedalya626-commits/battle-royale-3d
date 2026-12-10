using UnityEngine;
using UnityEngine.Events;

public class MatchFlow : MonoBehaviour
{
    public enum MatchState { Waiting, InProgress, Finished }
    public MatchState State { get; private set; } = MatchState.Waiting;
    public UnityEvent onMatchStarted;
    public UnityEvent onMatchFinished;

    public void StartMatch()
    {
        if (State != MatchState.Waiting) return;
        State = MatchState.InProgress;
        onMatchStarted?.Invoke();
    }

    public void FinishMatch()
    {
        if (State != MatchState.InProgress) return;
        State = MatchState.Finished;
        onMatchFinished?.Invoke();
    }
}
