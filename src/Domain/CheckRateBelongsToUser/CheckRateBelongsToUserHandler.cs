// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using System.Threading.Tasks;
using Jeebs.Cqrs;
using Jeebs.Data.Enums;
using Jeebs.Logging;
using Mileage.Persistence.Entities;
using Mileage.Persistence.Repositories;

namespace Mileage.Domain.CheckRateBelongsToUser;

/// <summary>
/// Check a rate belongs to a user
/// </summary>
internal sealed class CheckRateBelongsToUserHandler : QueryHandler<CheckRateBelongsToUserQuery, bool>
{
	private IRateRepository Rate { get; init; }

	private ILog<CheckRateBelongsToUserHandler> Log { get; init; }

	/// <summary>
	/// Inject dependencies
	/// </summary>
	/// <param name="rate"></param>
	/// <param name="log"></param>
	public CheckRateBelongsToUserHandler(IRateRepository rate, ILog<CheckRateBelongsToUserHandler> log) =>
		(Rate, Log) = (rate, log);

	/// <summary>
	/// Returns true if the rate belongs to the user defined by <paramref name="query"/>
	/// </summary>
	/// <param name="query"></param>
	public override Task<Result<bool>> HandleAsync(CheckRateBelongsToUserQuery query)
	{
		Log.Vrb("Checking Rate {RateId} belongs to User {UserId}.", query.RateId.Value, query.UserId.Value);
		return Rate
			.Fluent()
			.Where(c => c.Id, Compare.Equal, query.RateId)
			.Where(c => c.UserId, Compare.Equal, query.UserId)
			.QuerySingleAsync<RateEntity>()
			.AuditAsync(fFail: Log.Failure)
			.MatchAsync(
				fOk: _ => R.True,
				fFail: _ => R.False
			);
	}
}
