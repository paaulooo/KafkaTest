

using System;
namespace KafkaTest.Shared.Entities;

public class OrderMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Product { get; set; }
    public required double Price { get; set; }
    public required int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
}