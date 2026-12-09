using UnityEngine;

public interface IBowState
{
    void EnterState(BowStrategy strategy);
    void UpdateState(BowStrategy strategy);
}

public class FiringState : IBowState
{
    private float _timer;
    private int _shotsFired;

    public void EnterState(BowStrategy strategy)
    {
        _timer = 0;
        _shotsFired = 0;
    }

    public void UpdateState(BowStrategy strategy)
    {
        _timer += Time.deltaTime;

        if (_timer >= 0.2f && _shotsFired < strategy.CurrentVolleySize)
        {
            strategy.FireArrow();
            _shotsFired++;
            _timer = 0;
        }

        if (_shotsFired >= strategy.CurrentVolleySize)
        {
            strategy.TransitionTo(new ReloadingState());
        }
    }
}

public class ReloadingState : IBowState
{
    private float _timer;

    public void EnterState(BowStrategy context)
    {
        _timer = 0;
        context.ScaleArrows(); 
    }

    public void UpdateState(BowStrategy context)
    {
        _timer += Time.deltaTime;
        if (_timer >= 1.0f)
        {
            context.TransitionTo(new FiringState());
        }
    }
}