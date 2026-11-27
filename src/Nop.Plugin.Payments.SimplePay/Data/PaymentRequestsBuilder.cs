using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Payments.SimplePay.Domain;

namespace Nop.Plugin.Payments.SimplePay.Data;

public class PaymentRequestsBuilder : NopEntityBuilder<PaymentRequests>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(PaymentRequests.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(PaymentRequests.OrderRef)).AsString(100).NotNullable()
            .WithColumn(nameof(PaymentRequests.Currency)).AsString(10).NotNullable()
            .WithColumn(nameof(PaymentRequests.Total)).AsDecimal().NotNullable()
            .WithColumn(nameof(PaymentRequests.CreatedOnUtc)).AsDateTime().NotNullable();
    }
}
