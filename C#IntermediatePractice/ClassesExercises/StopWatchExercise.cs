namespace C_IntermediatePractice;

public class StopWatchExercise
{
    private DateTime _startTime;
    private DateTime _endTime;
    private bool _isRunning;

    public void Start()
    {
        if (_isRunning)
            throw new InvalidOperationException("Stopwatch is already running.");

        _startTime = DateTime.Now;
        _isRunning = true;
    }

    public void Stop()
    {
        if (!_isRunning)
            throw new InvalidOperationException("Stopwatch is not running.");

        _endTime = DateTime.Now;
        _isRunning = false;
    }

    public TimeSpan GetElapsedTime()
    {
        if (_isRunning)
            throw new InvalidOperationException("Stopwatch is still running. Please stop it to get the elapsed time.");

        return _endTime - _startTime;
    }
}
