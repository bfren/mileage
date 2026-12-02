// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using System;
using Mileage.Persistence.Common;
using Mileage.Persistence.Tables;
using SimpleMigrations;

namespace Mileage.Persistence.Clients.PostgreSql.Migrations;

/// <summary>
/// Migration 0016: Allow zero Rate amount
/// </summary>
[Migration(16, "Allow zero Rate amount")]
public sealed class AllowZeroRateAmount : Migration
{
	private string Col(Func<RateTable, string> selector) =>
		selector(new());

	private string GreaterThanZero =>
		$"{RateTable.TableName}_{Col(r => r.AmountPerMileGBP)}_greater_than_zero";

	private string NonNegative =>
		$"{RateTable.TableName}_{Col(r => r.AmountPerMileGBP)}_non_negative";

	/// <summary>
	/// 16: Up
	/// </summary>
	protected override void Up() => Execute($@"
		ALTER TABLE {Constants.Schema}.{RateTable.TableName}
		DROP CONSTRAINT {GreaterThanZero}
		;
		ALTER TABLE {Constants.Schema}.{RateTable.TableName}
		ADD CONSTRAINT {NonNegative} CHECK ({Col(r => r.AmountPerMileGBP)} >= 0)
		;
	");

	/// <summary>
	/// 16: Down
	/// </summary>
	protected override void Down() => Execute($@"
		ALTER TABLE {Constants.Schema}.{RateTable.TableName}
		DROP CONSTRAINT {NonNegative}
		;
		ALTER TABLE {Constants.Schema}.{RateTable.TableName}
		ADD CONSTRAINT {GreaterThanZero} CHECK ({Col(r => r.AmountPerMileGBP)} > 0)
		;
	");
}
