namespace Environment.Interfaces
{
    public interface IToggleable
    {
        public bool isOn { get; set; }
        
        public void Toggle();
    }
}