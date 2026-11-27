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
        this.DeleteTableIfExists<PaymentRequests>();
        if (Schema.Table(nameof(Responses)).Column(nameof(Responses.CreatedOnUtc)).Exists())
            Delete.Column(nameof(Responses.CreatedOnUtc)).FromTable(nameof(Responses));
        if (Schema.Table(nameof(Responses)).Column(nameof(Responses.Status)).Exists())
            Delete.Column(nameof(Responses.Status)).FromTable(nameof(Responses));
    }

    public override void Up()
    {
        this.CreateTableIfNotExists<PaymentRequests>();
        if (!Schema.Table(nameof(Responses)).Column(nameof(Responses.Status)).Exists())
            Alter.Table(nameof(Responses)).AddColumn(nameof(Responses.Status)).AsString(100).Nullable();
        if (!Schema.Table(nameof(Responses)).Column(nameof(Responses.CreatedOnUtc)).Exists())
            Alter.Table(nameof(Responses)).AddColumn(nameof(Responses.CreatedOnUtc)).AsDateTime().Nullable();

        this.AddOrUpdateLocaleResource(new Dictionary<string, string>(Translations.Admin.EnglishTranslation));
    }
}
