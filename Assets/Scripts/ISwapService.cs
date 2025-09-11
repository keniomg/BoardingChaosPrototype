using System;

public interface ISwapService
{
    event Action OnSwapPerformed;
    bool CanSwap { get; }

    void SwapPassengers(Passenger passenger1, Passenger passenger2);
    void SwapChairs(Chair chair1, Chair chair2);
    void ResetSwap();
}