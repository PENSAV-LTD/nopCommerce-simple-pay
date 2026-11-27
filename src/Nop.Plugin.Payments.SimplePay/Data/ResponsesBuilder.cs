using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Payments.SimplePay.Domain;

namespace Nop.Plugin.Payments.SimplePay.Data;
public class ResponsesBuilder : NopEntityBuilder<Domain.SimplePayResponses>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SimplePayResponses.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(SimplePayResponses.Code)).AsInt32().NotNullable()
            .WithColumn(nameof(SimplePayResponses.TransactionId)).AsInt64().NotNullable()
            .WithColumn(nameof(SimplePayResponses.EventId)).AsInt32().NotNullable().ForeignKey<SimplePayResponseEvents>()
            .WithColumn(nameof(SimplePayResponses.MerchantId)).AsString(100).NotNullable()
            .WithColumn(nameof(SimplePayResponses.OrderId)).AsString(100).NotNullable()
            .WithColumn(nameof(SimplePayResponses.Status)).AsString(100).Nullable()
            .WithColumn(nameof(SimplePayResponses.CreatedOnUtc)).AsDateTime().Nullable();
    }
}
