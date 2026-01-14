namespace LiftButton;

public class Lift
{
    public LiftDoorState DoorState => LiftDoorState.Closed;
}

public enum LiftDoorState
{
    Error = 0,
    Closed = 1
}