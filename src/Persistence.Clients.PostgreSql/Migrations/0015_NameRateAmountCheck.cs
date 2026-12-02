// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using System;
using Mileage.Persistence.Common;
using Mileage.Persistence.Tables;
using SimpleMigrations;

namespace Mileage.Persistence.Clients.PostgreSql.Migrations;

/// <summary>
/// Migration 0015: Allow zero Rate amount
/// </summary>
[Migration(15, "Allow zero Rate amount")]
public sealed class NameRateAmountCheck : Migration
{
	private string Col(Func<RateTable, string> selector) =>
		selector(new());

	private string GreaterThanZero =>
		$"{RateTable.TableName}_{Col(r => r.AmountPerMileGBP)}_greater_than_zero";

	/// <summary>
	/// 15: Up
	/// </summary>
	protected override void Up() => Execute($@"
		DO $$
		DECLARE
			v_check_name text;
		BEGIN
			SELECT c.conname
			INTO STRICT v_check_name
			FROM pg_constraint c
			JOIN pg_attribute a
				ON a.attrelid = c.conrelid
				AND a.attnum = ANY (c.conkey)
			WHERE c.conrelid = '{Constants.Schema}.{RateTable.TableName}'::regclass
				AND c.contype = 'c'
				AND a.attname = '{Col(r => r.AmountPerMileGBP)}';

			EXECUTE format(
				'ALTER TABLE {Constants.Schema}.{RateTable.TableName} RENAME CONSTRAINT %I TO {GreaterThanZero}',
				v_check_name
			);
		END
		$$;
	");

	/// <summary>
	/// 15: Down - don't do anything, 
	/// </summary>
	protected override void Down() => Execute($@"");
}
