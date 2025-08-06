namespace BasicOOP;

/// <summary>
/// Main Program entrypoint
/// </summary>
public class Program
{
    static int Main(string[] args)
    {
        //implement a default vehicle as a car
        Vehicle defaultVehicle = new Vehicle(
            "red with a black top",
            "wheels",
            "car",
            "a steering wheel");

        //describe the vehicle
        defaultVehicle.Describe();

        //make it do some things
        defaultVehicle.Accelerate(20);
        defaultVehicle.Steer(Vehicle.SteerDirection.Left, 15);
        defaultVehicle.Decelerate(10);
        defaultVehicle.Steer(Vehicle.SteerDirection.Right, 15);
        defaultVehicle.Decelerate(10);

        //------------------------------
        // Implement a plane *in a new file* and uncomment the lines below
        //------------------------------
        //Aeroplane plane = new Aeroplane(); //Aeroplane constructor should take no parameters (set strings inside base constructor)
        //plane.Describe();
        //plane.Accelerate(200);
        //plane.Steer(Vehicle.SteerDirection.Up, 45);
        //plane.Decelerate(100);
        //plane.Steer(Vehicle.SteerDirection.Down, 45);
        //plane.Decelerate(100);

        //------------------------------
        // Implement a car, describe it, then make it move and turn. Override the Steer method to only accept left and right turns.
        //------------------------------


        //------------------------------
        // Implement a boat, describe it, then make it move and turn. Override the Steer method to only accept left and right turns.
        //------------------------------


        //------------------------------
        // Implement a bicycle, describe it, then make it move and turn. Override the Steer method to only accept left and right turns.
        //------------------------------




        //return 0 if no errors running the program
        return 0;
    }
}