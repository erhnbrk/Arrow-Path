namespace TeamCrackin.Interaction_System
{
    public enum InteractionType
    {
        Input,  // Only with player input
        Auto,   // Automatic when conditions are met
        Both    // Both input and auto (first condition met triggers)
    }
}