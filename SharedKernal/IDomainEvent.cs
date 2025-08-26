using System;

namespace SharedKernel
{
    public interface IDomainEvent
    {
        DateTime OccurredOn { get; }
    }
}