namespace BasicOOP;


/// <summary>
/// Base class for all vehicles
/// </summary>
public class Vehicle
{
    private string paintScheme;
    private string propultionMethod;
    private string typeDesciptor;
    private string steeringMethod;

    /// <summary>
    /// Vehicle's movement speed
    /// </summary>
    private float speed = 0;

    /// <summary>
    /// Vehicle's steering direction. 
    /// </summary>
    private SteerDirection steering = SteerDirection.None;

    /// <summary>
    /// Degrees of steering direction
    /// </summary>
    private float steeringDegree = 0;

    /// <summary>
    /// Increase vehicle speed
    /// </summary>
    /// <param name="amount">m/s^2 to accelerate</param>
    public void Accelerate(float amount)
    {
        speed += amount;
        WriteSpeed();
    }

    /// <summary>
    /// Decrease vehicle speed
    /// </summary>
    /// <param name="amount">m/s^2 to decelerate</param>
    public void Decelerate(float amount)
    {
        speed -= amount;
        WriteSpeed();
    }

    /// <summary>
    /// Private method to write current speed to console
    /// </summary>
    private void WriteSpeed()
    {
        Console.WriteLine($"Speed is now {speed}");
    }

    /// <summary>
    /// Turns the vehicle in a <see cref="SteerDirection"/> by number of degrees. Can be overridden to enable direction restrictions
    /// </summary>
    /// <param name="direction"><see cref="SteerDirection"/> to turn into</param>
    /// <param name="degrees">degrees to turn</param>
    public virtual void Steer(SteerDirection direction, float degrees)
    {
        steering = direction;
        steeringDegree = degrees;

        WriteSteeringDirection();
    }

    /// <summary>
    /// Private method to write current
    /// </summary>
    private void WriteSteeringDirection()
    {
        Console.WriteLine($"Turning {steering} by {steeringDegree}°");
    }

    public enum SteerDirection
    {
        Left,
        Right,
        Up,
        Down,
        None
    }
}