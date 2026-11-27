using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Payments.SimplePay.Domain;
using Nop.Web.Framework.Extensions;

namespace Nop.Plugin.Payments.SimplePay.Data;

[NopMigration("2026-02-02 00:00:00", "Payments.SimplePay payment requests", MigrationProcessType.Update)]
public class PaymentRequestsMigration : Migration
{
    public override void Down()
    {
        this.DeleteTableIfExists<SimplePayPaymentRequests>();
        if (Schema.Table(nameof(SimplePayResponses)).Column(nameof(SimplePayResponses.CreatedOnUtc)).Exists())
            Delete.Column(nameof(SimplePayResponses.CreatedOnUtc)).FromTable(nameof(SimplePayResponses));
        if (Schema.Table(nameof(SimplePayResponses)).Column(nameof(SimplePayResponses.Status)).Exists())
            Delete.Column(nameof(SimplePayResponses.Status)).FromTable(nameof(SimplePayResponses));
    }

    public override void Up()
    {
        this.CreateTableIfNotExists<SimplePayPaymentRequests>();
        if (!Schema.Table(nameof(SimplePayResponses)).Column(nameof(SimplePayResponses.Status)).Exists())
            Alter.Table(nameof(SimplePayResponses)).AddColumn(nameof(SimplePayResponses.Status)).AsString(100).Nullable();
        if (!Schema.Table(nameof(SimplePayResponses)).Column(nameof(SimplePayResponses.CreatedOnUtc)).Exists())
            Alter.Table(nameof(SimplePayResponses)).AddColumn(nameof(SimplePayResponses.CreatedOnUtc)).AsDateTime().Nullable();

        this.AddOrUpdateLocaleResource(new Dictionary<string, string>(Translations.Admin.EnglishTranslation));
    }
}
