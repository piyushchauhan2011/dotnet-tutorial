using Common;

namespace Tests.Common;

public abstract class TestDataBuilder<T> where T : class
{
    protected T Entity { get; set; } = null!;

    protected TestDataBuilder()
    {
        Entity = CreateEntity();
    }

    protected abstract T CreateEntity();

    public T Build() => Entity;

    public TestDataBuilder<T> With(Action<T> action)
    {
        action(Entity);
        return this;
    }
}
