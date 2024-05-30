namespace BreakoutTests;

public static class Helper {
    public static float HandleSpeedHelper(DynamicShape shape) {
        float positionBefore = shape.Position.X;
        shape.Move();
        float speed = shape.Position.X - positionBefore;
        return speed;
    }
}