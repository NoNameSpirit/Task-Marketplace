using System.Linq.Expressions;

namespace Task_Marketplace.Infrastructure.Specification.BaseSpecifications;

public abstract class Specification<T>
{
    public abstract Expression<Func<T, bool>> ToExpression();
}
