using Newtonsoft.Json;

namespace App;

public record Order(string Id, decimal Total);

public static class OrderReader
{
    public static Order? Read(string json) => JsonConvert.DeserializeObject<Order>(json);

    public static bool IsLarge(Order order) => order.Total >= 1000;
}
