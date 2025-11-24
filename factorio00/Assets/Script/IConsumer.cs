public interface IConsumer
{
    bool CanConsume(ItemStack request);
    ItemStack Consume(ItemStack request);
}
