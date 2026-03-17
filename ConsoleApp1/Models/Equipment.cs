namespace ConsoleApp1.Models
{
    public abstract class Equipment
    {
        public string Id { get; private set; }
        public string Name { get; set; }
        public bool IsAvailable { get; set; } = true;

        protected Equipment(string id, string name)
        {
            Id = Guid.NewGuid().ToString().Substring(0, 5); 
            Name = name;
        }
    }
    
    public class Laptop : Equipment
    {
        public string Processor { get; set; }
        public int RamGb { get; set; } 

        public Laptop(string id, string name, string cpu, int ram) : base(id, name)
        {
            Processor = cpu;
            RamGb = ram;
        }
    }
    public class Camera : Equipment
    {
        public string Resolution { get; set; }
        public string SensorType { get; set; }

        public Camera(string id, string name, string resolution, string sensor) : base(id, name)
        {
            Resolution = resolution;
            SensorType = sensor;
        }
    }
}