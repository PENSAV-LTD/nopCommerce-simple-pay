using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Payments.SimplePay.Domain;

namespace Nop.Plugin.Payments.SimplePay.Data;

public class PaymentRequestsBuilder : NopEntityBuilder<SimplePayPaymentRequests>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SimplePayPaymentRequests.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(SimplePayPaymentRequests.OrderRef)).AsString(100).NotNullable()
            .WithColumn(nameof(SimplePayPaymentRequests.Currency)).AsString(10).NotNullable()
            .WithColumn(nameof(SimplePayPaymentRequests.Total)).AsDecimal().NotNullable()
            .WithColumn(nameof(SimplePayPaymentRequests.CreatedOnUtc)).AsDateTime().NotNullable();
    }
}
