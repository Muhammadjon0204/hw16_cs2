using System;

namespace Domain;

public class Theater
{

 public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Manager { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int Capacity { get; set; }

        public override string ToString()
    {
        return $"Theater: {Name}, Location: {Location}, Manager: {Manager}, Phone: {Phone}, Capacity: {Capacity}";
    }

}
