namespace BasicOOP;


/// <summary>
/// Base class for all vehicles
/// </summary>
public class Vehicle
{
    private string paintScheme;
    private string propulsionMethod;
    private string typeDescriptor;
    private string steeringMethod;

    /// <summary>
    /// Vehicle constructor
    /// </summary>
    /// <param name="paintScheme">A string describing the colors/paint scheme of the vehicle</param>
    /// <param name="propulsionMethod">A word or short string describing the propulsion method for the vehicle. i.e 'wheels', 'propeller', etc.</param>
    /// <param name="typeDescriptor">A word describing the type of vehicle. i.e 'car', 'plane', 'boat', 'horse', etc.</param>
    /// <param name="steeringMethod">A string describing how the vehicle is steered. i.e. 'handlebars', 'steering wheel', etc.</param>
    public Vehicle(string paintScheme, string propulsionMethod, string typeDescriptor, string steeringMethod)
    {
        this.paintScheme = paintScheme;
        this.propulsionMethod = propulsionMethod;
        this.typeDescriptor = typeDescriptor;
        this.steeringMethod = steeringMethod;
    }

    /// <summary>
    /// Vehicle's movement speed.
    /// </summary>
    private float speed = 0;

    /// <summary>
    /// Vehicle's steering direction. 
    /// </summary>
    private SteerDirection steering = SteerDirection.None;

    /// <summary>
    /// Degrees of steering direction.
    /// </summary>
    private float steeringDegree = 0;

    /// <summary>
    /// Increases vehicle speed.
    /// </summary>
    /// <param name="byKilometresPerSecond">m/s^2 to accelerate</param>
    public void Accelerate(float byKilometresPerSecond)
    {
        speed += byKilometresPerSecond;
        WriteSpeed("Accelerating");
    }

    /// <summary>
    /// Decreases vehicle speed.
    /// </summary>
    /// <param name="byKilometresPerSecond">m/s^2 to decelerate</param>
    public void Decelerate(float byKilometresPerSecond)
    {
        speed -= byKilometresPerSecond;
        WriteSpeed("Decelerating");
    }

    /// <summary>
    /// Private method to write current speed to console
    /// </summary>
    private void WriteSpeed(string changeSpeed)
    {
        Console.WriteLine($"{changeSpeed} to {speed}km/h");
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
        Console.WriteLine($"Turning {steering} by {steeringDegree}° using the {steeringMethod}.");
    }

    public enum SteerDirection
    {
        Left,
        Right,
        Up,
        Down,
        None
    }

    public void Describe()
    {
        Console.WriteLine($"This is a {typeDescriptor}. It is {paintScheme}. It is propelled using {propulsionMethod} and steered with {steeringMethod}");
    }
}