using Domain.Entities;
using Shared.Enums;
using System.Linq.Expressions;
using Task_Marketplace.Infrastructure.Specification.BaseSpecifications;

namespace Task_Marketplace.Infrastructure.Specification.Specifications;

public class StatusSpecification(
    ProjectTaskStatus status) : Specification<ProjectTask>
{
    public override Expression<Func<ProjectTask, bool>> ToExpression()
    {
        return (ProjectTask task) => task.Status == status;
    }
}

