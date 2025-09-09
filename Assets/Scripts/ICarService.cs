public interface ICarService
{
    Car GetFirstCar();
    bool TryAcceptPassenger(Passenger passenger);
    void Cleanup();
}
