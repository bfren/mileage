// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using System.Collections.Generic;
using Jeebs.Auth.Data.Ids;
using Jeebs.Cqrs;

namespace Mileage.Domain.GetExpensesReportMonths;

/// <inheritdoc cref="GetExpensesReportMonthsHandler"/>
/// <param name="UserId"></param>
public sealed record class GetExpensesReportMonthsQuery(
	AuthUserId UserId
) : Query<IEnumerable<MonthModel>>;
